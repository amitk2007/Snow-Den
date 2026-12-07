// Snow Layer: draws the ground snow of a district from the snow grid, in the Core Keeper way: each depth is a raised
// layer with rounded edges and a shaded front face, so deeper snow stands taller. Drawn on one quad over the ground
// tilemap. The look lives in two small pictures (edge pieces and surface tiles) and the palette on the material, so the
// art can be redrawn without touching the shader.
//
// Snow Map: one pixel per tile. R = depth (byte = depth * 60), G = ice (255 = frozen), B = salt (255 = salted),
// A = ice block hit points (byte = hp * 36; 0 = no block). Ice blocks are square raised blocks that crack as they
// are hit. Prints: 16 px per tile, R > 0.5 = a footprint pressed into the snow top at that ground pixel.
// Edge Masks: 16 pieces of 16 x 16 px side by side; piece n covers a tile corner, bit 1 = top-left tile has snow,
// 2 = top-right, 4 = bottom-left, 8 = bottom-right. Surface: 4 tileable 16 x 16 tops for depth 1..4.
Shader "Snow-Den/Snow Layer"
{
    Properties
    {
        [MainTexture] _MainTex ("Sprite (unused, keep white)", 2D) = "white" {}
        [NoScaleOffset] _SnowMap ("Snow Map", 2D) = "black" {}
        _SnowMapRect ("Snow Map Rect (x, y world; width, height tiles)", Vector) = (0, 0, 32, 32)
        [NoScaleOffset] _EdgeMasks ("Edge Masks (256 x 16)", 2D) = "white" {}
        [NoScaleOffset] _Surface ("Surface (64 x 16)", 2D) = "white" {}
        [NoScaleOffset] _Prints ("Footprints (set by code)", 2D) = "black" {}
        _PixelsPerUnit ("Pixels Per Unit", Float) = 16

        [Header(Height)]
        _LiftBase ("Lift at depth 0 (px)", Range(0, 4)) = 1
        _LiftPerLevel ("Lift per depth (px)", Range(0, 3)) = 1

        [Header(Palette)]
        _Rim ("Rim (south edge of a top)", Color) = (0.894, 0.925, 0.961, 1)
        _Outline ("Outline", Color) = (0.7529, 0.7961, 0.8627, 1)
        _FaceTop ("Face top", Color) = (0.7529, 0.7961, 0.8627, 1)
        _Face ("Face", Color) = (0.5451, 0.6078, 0.7059, 1)
        _FaceBottom ("Face bottom", Color) = (0.3529, 0.4118, 0.5333, 1)
        _Shadow ("Shadow on ground", Color) = (0.2275, 0.2667, 0.4, 0.3)
        _Frost ("Frost on cleared ground", Color) = (0.7529, 0.7961, 0.8627, 0.12)
        _Ice ("Ice", Color) = (0.6, 0.85, 0.95, 0.55)
        _IceShine ("Ice shine", Color) = (1, 1, 1, 0.8)
        _Salt ("Salt", Color) = (0.95, 0.6, 0.35, 1)
        _Print ("Footprint", Color) = (0.6588, 0.7176, 0.8118, 1)

        [Header(Ice blocks)]
        _BlockLift ("Block height (px)", Range(1, 10)) = 6
        _BlockMax ("Block full hit points", Float) = 6
        _BlockTop ("Block top", Color) = (0.6745, 0.8784, 0.9725, 1)
        _BlockEdge ("Block top edge", Color) = (0.902, 0.9804, 1, 1)
        _BlockShine ("Block shine", Color) = (1, 1, 1, 1)
        _BlockFace ("Block face", Color) = (0.3843, 0.6627, 0.8706, 1)
        _BlockFaceDark ("Block face bottom", Color) = (0.2235, 0.4353, 0.6588, 1)
        _BlockCrack ("Block crack", Color) = (0.1569, 0.3176, 0.5294, 1)

        [HideInInspector] _RendererColor ("RendererColor", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        TEXTURE2D(_SnowMap);
        TEXTURE2D(_EdgeMasks);
        TEXTURE2D(_Surface);
        TEXTURE2D(_Prints);

        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            float4 _SnowMapRect;
            float _PixelsPerUnit;
            float _LiftBase;
            float _LiftPerLevel;
            half4 _Rim;
            half4 _Outline;
            half4 _FaceTop;
            half4 _Face;
            half4 _FaceBottom;
            half4 _Shadow;
            half4 _Frost;
            half4 _Ice;
            half4 _IceShine;
            half4 _Salt;
            half4 _Print;
            float _BlockLift;
            float _BlockMax;
            half4 _BlockTop;
            half4 _BlockEdge;
            half4 _BlockShine;
            half4 _BlockFace;
            half4 _BlockFaceDark;
            half4 _BlockCrack;
            half4 _RendererColor;
        CBUFFER_END

        struct Attributes
        {
            float3 positionOS : POSITION;
            float4 color : COLOR;
            float2 uv : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD1;
        };

        Varyings Vert(Attributes input)
        {
            Varyings output;
            output.positionWS = TransformObjectToWorld(input.positionOS);
            output.positionCS = TransformWorldToHClip(output.positionWS);
            return output;
        }

        float4 MapAt(int2 tile)
        {
            int2 size = int2(_SnowMapRect.zw);
            tile = clamp(tile, int2(0, 0), size - 1);
            return LOAD_TEXTURE2D(_SnowMap, tile);
        }

        int DepthAt(int2 tile)
        {
            return (int)round(MapAt(tile).r * 255.0 / 60.0);
        }

        int BlockAt(int2 tile)
        {
            int2 size = int2(_SnowMapRect.zw);
            if (any(tile < 0) || any(tile >= size)) return 0;
            return (int)round(LOAD_TEXTURE2D(_SnowMap, tile).a * 255.0 / 36.0);
        }

        bool PrintAt(int2 p)
        {
            int2 size = int2(_SnowMapRect.zw) * 16;
            if (any(p < 0) || any(p >= size)) return false;
            return LOAD_TEXTURE2D(_Prints, p).r > 0.5;
        }

        // Ice blocks: square, taller than any snow, merged with neighbouring blocks into one wall. Cracks grow with
        // damage. Returns true and the colour when pixel p shows part of a block.
        bool Block(int2 p, out half4 colour)
        {
            colour = half4(0, 0, 0, 0);
            int s = (int)_BlockLift;
            int2 topP = p - int2(0, s);
            int2 tile = (int2)floor(topP / 16.0);
            int hp = BlockAt(tile);
            if (hp > 0)
            {
                int2 l = topP - tile * 16;
                bool n = BlockAt(tile + int2(0, 1)) > 0, so = BlockAt(tile + int2(0, -1)) > 0;
                bool w = BlockAt(tile + int2(-1, 0)) > 0, e = BlockAt(tile + int2(1, 0)) > 0;
                if ((!n && l.y == 15) || (!w && l.x == 0) || (!e && l.x == 15)) colour = _BlockEdge;
                else if (!so && l.y == 0) colour = _BlockFace;
                else
                {
                    colour = _BlockTop;
                    int shine = l.x + l.y;
                    if (shine == 22 || shine == 24 || (shine == 6 && l.x < 5)) colour = _BlockShine;
                }
                // Cracks: two jagged lines that appear and grow as the block loses hit points.
                float damage = saturate(1.0 - hp / max(_BlockMax, 1.0));
                uint seed = (uint)(tile.x * 73 + tile.y * 151 + 100000);
                int off = (int)(seed % 5u) - 2;
                int a = l.x - (l.y / 2) - 4 - off;
                int b = (15 - l.x) - ((15 - l.y) / 2) - 3 + off;
                if (damage > 0.01 && abs(a) == 0 && l.y < 3 + (int)(damage * 13.0)) colour = _BlockCrack;
                if (damage > 0.45 && abs(b) == 0 && 15 - l.y < 2 + (int)((damage - 0.45) * 24.0)) colour = _BlockCrack;
                return true;
            }
            int2 own = (int2)floor(p / 16.0);
            if (BlockAt(own) > 0 && BlockAt(own + int2(0, -1)) == 0)
            {
                int ly = p.y - own.y * 16;
                if (ly < s)
                {
                    colour = ly == 0 ? _BlockFaceDark : (ly >= s - 1 ? _BlockEdge : _BlockFace);
                    int lx = p.x - own.x * 16;
                    if (ly > 0 && ly < s - 1 && (lx == 3 || lx == 11)) colour = _BlockTop;
                    return true;
                }
            }
            return false;
        }

        // Is pixel p (relative to the map's corner, in pixels) inside the footprint of snow of at least `level`?
        bool Footprint(int level, int2 p)
        {
            int2 q = (int2)floor((p + 8) / 16.0);
            int2 l = p + 8 - q * 16;
            int config = (DepthAt(int2(q.x - 1, q.y)) >= level ? 1 : 0)
                       + (DepthAt(int2(q.x, q.y)) >= level ? 2 : 0)
                       + (DepthAt(int2(q.x - 1, q.y - 1)) >= level ? 4 : 0)
                       + (DepthAt(int2(q.x, q.y - 1)) >= level ? 8 : 0);
            if (config == 0) return false;
            if (config == 15) return true;
            return LOAD_TEXTURE2D(_EdgeMasks, int2(config * 16 + l.x, l.y)).a > 0.5;
        }

        int Lift(int level)
        {
            return (int)(_LiftBase + _LiftPerLevel * level);
        }

        half4 Frag(Varyings input) : SV_Target
        {
            int2 p = (int2)floor((input.positionWS.xy - _SnowMapRect.xy) * _PixelsPerUnit + 0.001);
            half4 result = half4(0, 0, 0, 0);
            bool done = false;
            half4 blockColour;
            if (Block(p, blockColour)) return blockColour;

            [unroll]
            for (int level = 4; level >= 1; level--)
            {
                if (done) continue;
                int s = Lift(level);
                int2 topP = p - int2(0, s);
                if (Footprint(level, topP))
                {
                    // Top surface, drawn s px higher than the tiles it covers.
                    done = true;
                    if (!Footprint(level, topP - int2(0, 1))) result = _Rim;
                    else if (!Footprint(level, topP + int2(0, 1)) || !Footprint(level, topP - int2(1, 0)) ||
                             !Footprint(level, topP + int2(1, 0)))
                        result = _Outline;
                    else
                    {
                        int2 sp = topP & 15;
                        result = LOAD_TEXTURE2D(_Surface, int2((level - 1) * 16 + sp.x, sp.y));
                        int2 tile = (int2)floor(topP / 16.0);
                        uint pattern = (uint)(p.x * 7 + p.y * 13 + 110000) % 11u;
                        if (MapAt(tile).b > 0.5 && pattern == 0u) result = _Salt;
                        else if (PrintAt(topP)) result = _Print;
                    }
                }
                else if (Footprint(level, p))
                {
                    // Front face between the raised top and the ground.
                    done = true;
                    int b = 1;
                    [unroll]
                    for (int k = 1; k <= 8; k++)
                    {
                        if (k == b && Footprint(level, p - int2(0, k))) b = k + 1;
                    }
                    result = b == 1 ? _FaceBottom : (b >= s ? _FaceTop : _Face);
                }
            }
            if (done) return result;

            // Cleared ground: ice, a soft shadow under snow, or a light frost.
            int2 groundTile = (int2)floor(p / 16.0);
            float4 cell = MapAt(groundTile);
            if (cell.g > 0.5)
            {
                uint d = (uint)(p.x - p.y + 90000) % 9u;
                return d == 0u ? _IceShine : _Ice;
            }
            if (Footprint(1, p + int2(0, 1))) return _Shadow;
            return _Frost;
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode" = "Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }
    }

    Fallback Off
}

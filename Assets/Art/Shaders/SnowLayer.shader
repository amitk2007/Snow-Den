// Snow Layer: draws the ground snow of a district from the snow grid, in the Core Keeper way: each depth is a raised
// layer with rounded edges and a shaded front face, so deeper snow stands taller. Drawn on one quad over the ground
// tilemap. The look lives in two small pictures (edge pieces and surface tiles) and the palette on the material, so the
// art can be redrawn without touching the shader.
//
// Snow Map: one pixel per tile. R = depth (byte = depth * 60), G = ice (255 = frozen), B = salt (255 = salted).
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

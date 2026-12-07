// Pixel Snow: lays snow over any sprite or tilemap while keeping it pixel art.
// Works in whole world pixels (Pixels Per Unit), uses only the palette colours on the material, and never blends
// smoothly. Snow comes either from a Snow Map (one pixel per tile, red = depth 0..1; the game writes it from the
// snow grid) or from a flat Amount (for props and buildings). Top Caps put snow on the top edges of sprites that have
// transparent pixels above them (trees, lamps, cars, roofs). Every look value is a material setting.
Shader "Snow-Den/Pixel Snow"
{
    Properties
    {
        [MainTexture] _MainTex ("Sprite", 2D) = "white" {}
        _PixelsPerUnit ("Pixels Per Unit", Float) = 16

        [Header(Where the snow is)]
        [Toggle(_SNOWMAP_ON)] _UseSnowMap ("Use Snow Map", Float) = 0
        [NoScaleOffset] _SnowMap ("Snow Map (R = depth, 1 px per tile)", 2D) = "black" {}
        _SnowMapRect ("Snow Map Rect (x, y in world units; width, height in tiles)", Vector) = (0, 0, 32, 32)
        _TileSize ("Tile Size (world units)", Float) = 1
        _Amount ("Amount (when no Snow Map)", Range(0, 1)) = 0.6

        [Header(Look)]
        _EdgeNoise ("Edge Raggedness", Range(0, 1)) = 0.45
        _Clumps ("Clump Size (pixels)", Range(2, 16)) = 6
        _SurfaceCover ("Cover Surface (0 = top caps only, for props)", Range(0, 1)) = 1
        _CapPixels ("Top Caps (pixels)", Range(0, 4)) = 2
        _EdgeShadow ("Edge Shadow (1 px under snow)", Range(0, 1)) = 1
        _Frost ("Frost Tint on uncovered pixels", Range(0, 1)) = 0.2
        _Sparkle ("Sparkle", Range(0, 0.05)) = 0

        [Header(Palette)]
        _SnowLight ("Snow Light", Color) = (1, 1, 1, 1)
        _SnowMid ("Snow Mid", Color) = (0.7529, 0.7961, 0.8627, 1)
        _SnowShadow ("Snow Shadow", Color) = (0.5451, 0.6078, 0.7059, 1)
        _FrostColour ("Frost Colour", Color) = (0.3529, 0.4118, 0.5333, 1)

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
            "CanUseSpriteAtlas" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        #pragma shader_feature_local _SNOWMAP_ON

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        TEXTURE2D(_SnowMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;
            float4 _SnowMap_TexelSize;
            float _PixelsPerUnit;
            float4 _SnowMapRect;
            float _TileSize;
            float _Amount;
            float _EdgeNoise;
            float _Clumps;
            float _SurfaceCover;
            float _CapPixels;
            float _EdgeShadow;
            float _Frost;
            float _Sparkle;
            half4 _SnowLight;
            half4 _SnowMid;
            half4 _SnowShadow;
            half4 _FrostColour;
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
            half4 color : COLOR;
            float2 uv : TEXCOORD0;
            float3 positionWS : TEXCOORD1;
        };

        Varyings Vert(Attributes input)
        {
            Varyings output;
            output.positionWS = TransformObjectToWorld(input.positionOS);
            output.positionCS = TransformWorldToHClip(output.positionWS);
            output.uv = TRANSFORM_TEX(input.uv, _MainTex);
            output.color = input.color * _RendererColor;
            return output;
        }

        // ---- noise on whole pixels, so every edge lands on the pixel grid
        float Hash(float2 p)
        {
            p = frac(p * float2(123.34, 456.21));
            p += dot(p, p + 45.32);
            return frac(p.x * p.y);
        }

        float ValueNoise(float2 p)
        {
            float2 i = floor(p);
            float2 f = frac(p);
            f = f * f * (3.0 - 2.0 * f);
            float a = Hash(i);
            float b = Hash(i + float2(1, 0));
            float c = Hash(i + float2(0, 1));
            float d = Hash(i + float2(1, 1));
            return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
        }

        float MapDepth(int2 tile)
        {
            int2 size = int2(_SnowMapRect.zw);
            tile = clamp(tile, int2(0, 0), size - 1);
            return LOAD_TEXTURE2D(_SnowMap, tile).r;
        }

        // Snow depth (0..1) at a world pixel, blended between tile centres so neighbouring depths meet in a slope.
        float DepthAt(float2 pixel)
        {
        #if defined(_SNOWMAP_ON)
            float2 worldPos = (pixel + 0.5) / _PixelsPerUnit;
            float2 t = (worldPos - _SnowMapRect.xy) / _TileSize - 0.5;
            int2 i = int2(floor(t));
            float2 w = smoothstep(0.0, 1.0, t - floor(t));
            float a = MapDepth(i);
            float b = MapDepth(i + int2(1, 0));
            float c = MapDepth(i + int2(0, 1));
            float d = MapDepth(i + int2(1, 1));
            return lerp(lerp(a, b, w.x), lerp(c, d, w.x), w.y);
        #else
            return _Amount;
        #endif
        }

        // Organic blobs: two octaves of value noise on the pixel grid, spread to 0..1.
        float Blobs(float2 pixel)
        {
            float n = ValueNoise(pixel / (_Clumps * 2.0)) * 0.65 + ValueNoise(pixel / _Clumps + 57.0) * 0.35;
            return smoothstep(0.22, 0.78, n);
        }

        // Share of the ground snow covers at a depth: deeper snow covers more (0.25 -> ~30%, 0.5 -> ~65%, 0.75+ -> all).
        bool IsCovered(float2 pixel)
        {
            if (_SurfaceCover < 0.5) return false;

            float depth = DepthAt(pixel);
            if (depth <= 0.001) return false;

            float cover = saturate(depth * 1.3 - 0.02);
            float jitter = (Hash(pixel + 17.0) - 0.5) * 0.12 * _EdgeNoise;
            return Blobs(pixel) + jitter > 1.0 - cover;
        }

        // Distance (1..5) from this pixel up to the first transparent pixel of the sprite; 0 when none within 5.
        // Beyond the top of the texture counts as transparent. `topIsOutline` says whether the topmost opaque pixel
        // is dark (Kenney's outline), so caps can sit under the outline instead of replacing it.
        int DistanceToTop(float2 uv, out bool topIsOutline)
        {
            int distance = 0;
            half3 top = half3(1, 1, 1);
            half3 previous = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv, 0).rgb;

            [unroll]
            for (int k = 1; k <= 5; k++)
            {
                float2 above = uv + float2(0, _MainTex_TexelSize.y * k);
                half4 texel = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, above, 0);
                bool clear = above.y > 1.0 || texel.a < 0.5;
                if (distance == 0 && clear)
                {
                    distance = k;
                    top = previous;
                }
                previous = texel.rgb;
            }

            topIsOutline = dot(top, half3(0.299, 0.587, 0.114)) < 0.12;
            return distance;
        }

        // 0 = no cap, 1 = cap (light), 2 = bottom row of the cap (mid).
        int CapAt(float2 uv, float capLength)
        {
            bool topIsOutline;
            int distance = DistanceToTop(uv, topIsOutline);
            if (distance == 0) return 0;

            int first = topIsOutline ? 2 : 1;
            int last = first + (int)capLength - 1;
            if (distance < first || distance > last) return 0;

            return (distance == last && capLength > 1) ? 2 : 1;
        }
        half3 CoveredColour(float2 pixel, float depth)
        {
            // A snow edge reads like Kenney's ledges: light top, a mid row, a shadow row at the bottom edge.
            if (!IsCovered(pixel + float2(0, -1)))
            {
                return _EdgeShadow > 0.5 ? _SnowShadow.rgb : _SnowMid.rgb;
            }

            if (!IsCovered(pixel + float2(0, -2)))
            {
                return _SnowMid.rgb;
            }

            // Deep snow: soft drift lines so a full cover still shows depth.
            if (depth > 0.85)
            {
                float wave = pixel.y + floor(ValueNoise(pixel / 9.0 + 11.0) * 6.0);
                if (fmod(wave, 9.0) < 1.0 && Blobs(pixel + 101.0) > 0.45) return _SnowMid.rgb;
            }

            if (Hash(pixel + 7.0) < 0.012) return _SnowMid.rgb;
            if (Hash(pixel + floor(_Time.y * 2.0)) < _Sparkle) return _SnowLight.rgb;

            return depth < 0.4 ? lerp(_SnowMid.rgb, _SnowLight.rgb, 0.5) : _SnowLight.rgb;
        }

        half4 Frag(Varyings input) : SV_Target
        {
            half4 baseColour = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
            if (baseColour.a < 0.01) discard;

            float2 pixel = floor(input.positionWS.xy * _PixelsPerUnit + 0.001);
            float depth = DepthAt(pixel);

            if (IsCovered(pixel))
            {
                return half4(CoveredColour(pixel, depth), baseColour.a);
            }

            float capLength = round(_CapPixels * (0.5 + Hash(float2(pixel.x, 3.0))) * saturate(depth * 2.0));
            int cap = capLength > 0 ? CapAt(input.uv, capLength) : 0;
            if (cap > 0)
            {
                return half4(cap == 2 ? _SnowMid.rgb : _SnowLight.rgb, baseColour.a);
            }

            // Bare pixel: cool it a little towards the frost colour where snow is near.
            float frost = _Frost * saturate(depth * 2.0);
            half3 bare = lerp(baseColour.rgb, baseColour.rgb * _FrostColour.rgb * 1.8, frost);
            return half4(bare, baseColour.a);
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

    Fallback "Sprites/Default"
}

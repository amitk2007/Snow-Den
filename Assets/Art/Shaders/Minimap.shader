// The minimap: reads the snow map (R = depth x 60, G = ice, B = salt, A = ice block) and draws it in readable colours.
Shader "Snow-Den/Minimap"
{
    Properties
    {
        [PerRendererData] _MainTex ("Snow map", 2D) = "black" {}
        _Cleared ("Cleared ground", Color) = (0.24, 0.27, 0.4, 1)
        _Shallow ("Depth 1", Color) = (0.55, 0.61, 0.71, 1)
        _Deep ("Depth 4", Color) = (1, 1, 1, 1)
        _Ice ("Ice", Color) = (0.17, 0.91, 0.96, 1)
        _Salt ("Salt", Color) = (0.89, 0.65, 0.45, 1)
        _Block ("Ice block", Color) = (0.38, 0.66, 0.87, 1)
        _Color ("Tint", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "CanUseSpriteAtlas" = "True" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            fixed4 _Cleared, _Shallow, _Deep, _Ice, _Salt, _Block, _Color;
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            v2f vert (appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; o.color = v.color * _Color; return o; }
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 m = tex2D(_MainTex, i.uv);
                float depth = round(m.r * 255.0 / 60.0);
                fixed4 c = depth < 0.5 ? _Cleared : lerp(_Shallow, _Deep, saturate((depth - 1.0) / 3.0));
                if (m.a > 0.05) c = _Block;
                else if (m.g > 0.5) c = _Ice;
                else if (m.b > 0.5 && depth > 0.5) c = lerp(c, _Salt, 0.5);
                c.a = 1;
                return c * i.color;
            }
            ENDCG
        }
    }
}

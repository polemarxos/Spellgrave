Shader "Spellgrave/Fx"
{
    Properties { _X ("X", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" }
        Blend One OneMinusSrcAlpha ZWrite Off Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            // uv.xy = corner (-1..1), uv.z = 0 glow / 1 smoke / 2 plain ribbon; uv1 = colour
            struct a2v { float4 vertex : POSITION; float4 uv : TEXCOORD0; float4 col : TEXCOORD1; };
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; float4 col : TEXCOORD1; };
            v2f vert(a2v v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; o.col = v.col; return o; }
            float4 frag(v2f i) : SV_Target
            {
                if (i.uv.z > 1.5) { float e = 1 - abs(i.uv.x); return float4(i.col.rgb * i.col.a * e * e, 0); }
                float s = smoothstep(1, 0, length(i.uv.xy)); s *= s; return float4(i.col.rgb * i.col.a * s * (1 - i.uv.z * .4), i.col.a * s * i.uv.z);
            }
            ENDCG
        }
    }
}

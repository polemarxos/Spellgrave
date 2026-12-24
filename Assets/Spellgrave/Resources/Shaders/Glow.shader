Shader "Spellgrave/Glow"
{
    Properties { _X ("X", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma target 3.5
            #include "UnityCG.cginc"
            UNITY_INSTANCING_BUFFER_START(P)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Tint)
            UNITY_INSTANCING_BUFFER_END(P)
            struct v2f { float4 pos : SV_POSITION; float3 n : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            v2f vert(appdata_base v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); o.pos = UnityObjectToClipPos(v.vertex); o.n = UnityObjectToWorldNormal(v.normal); return o; }
            float4 frag(v2f i) : SV_Target { UNITY_SETUP_INSTANCE_ID(i); float4 t = UNITY_ACCESS_INSTANCED_PROP(P, _Tint); float3 n = normalize(i.n); return float4(t.rgb * lerp(1, .45 + .75 * saturate(n.y * .7 + n.x * -.3 + .3), t.a), 1); }
            ENDCG
        }
    }
}

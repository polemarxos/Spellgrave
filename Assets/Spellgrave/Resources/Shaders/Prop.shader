Shader "Spellgrave/Prop"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} _Lamp ("Lamp", Float) = 0 _Snow ("Snow", Float) = 0 _Dark ("Dark", Float) = 1 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert finalcolor:fin addshadow noforwardadd nolightmap nodynlightmap nodirlightmap nometa nofog
        #pragma target 3.5
        #include "SgCommon.cginc"
        sampler2D _MainTex; float _Lamp, _Snow, _Dark;
        UNITY_INSTANCING_BUFFER_START(P)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Tint)
        UNITY_INSTANCING_BUFFER_END(P)
        struct Input { float2 uv_MainTex; float3 worldPos; float3 worldNormal; };
        void surf(Input IN, inout SurfaceOutput o)
        {
            float4 t = UNITY_ACCESS_INSTANCED_PROP(P, _Tint); float3 c = tex2D(_MainTex, IN.uv_MainTex).rgb; c = lerp(c, t.rgb, t.a) * _Dark; c = lerp(c, float3(.72, .82, .98), smoothstep(.28, .62, normalize(IN.worldNormal).y + (sgN(IN.worldPos.xz * 3) - .5) * .25) * _Snow); o.Albedo = c;
            float3 g = pow(saturate(c), .4545); float w = smoothstep(.3, .6, g.r - g.b) * smoothstep(.5, .8, g.g) * _Lamp;
            o.Emission = c * w * 4 + c * SgLights(IN.worldPos, normalize(IN.worldNormal));
        }
        void fin(Input IN, SurfaceOutput o, inout fixed4 color) { color.rgb = SgFog(color.rgb, IN.worldPos); }
        ENDCG
    }
}

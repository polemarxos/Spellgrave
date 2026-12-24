Shader "Spellgrave/Prop"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} _Lamp ("Lamp", Float) = 0 _Snow ("Snow", Float) = 0 _Dark ("Dark", Float) = 1 _Fade ("See-through", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert finalcolor:fin addshadow noforwardadd nolightmap nodynlightmap nodirlightmap nometa nofog
        #pragma target 3.5
        #include "SgCommon.cginc"
        sampler2D _MainTex; float _Lamp, _Snow, _Dark, _Fade; float4 _HeroPos, _BossPos;
        // scenery between the camera and the hero (or the boss) turns see-through
        float hides(float3 p, float3 who) { float3 d = who + float3(0, 1, 0) - _WorldSpaceCameraPos; float l = length(d); d /= l; float3 v = p - _WorldSpaceCameraPos; float t = dot(v, d); return smoothstep(3.6, 2.2, length(v - d * t)) * smoothstep(-.6, -2, t - l); }
        UNITY_INSTANCING_BUFFER_START(P)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Tint)
        UNITY_INSTANCING_BUFFER_END(P)
        struct Input { float2 uv_MainTex; float3 worldPos; float3 worldNormal; float4 screenPos; };
        void surf(Input IN, inout SurfaceOutput o)
        {
            float2 sp = floor(IN.screenPos.xy / max(IN.screenPos.w, .001) * _ScreenParams.xy); if (_Fade > .5 && IN.worldPos.y > .5) clip(1 - .82 * max(hides(IN.worldPos, _HeroPos.xyz), hides(IN.worldPos, _BossPos.xyz) * _BossPos.w) - frac(52.9829 * frac(dot(sp, float2(.06711, .00584)))) * .98);
            float4 t = UNITY_ACCESS_INSTANCED_PROP(P, _Tint); float3 c = tex2D(_MainTex, IN.uv_MainTex).rgb; c = lerp(c, t.rgb, t.a) * _Dark; c = lerp(c, float3(.42, .52, .74), smoothstep(.28, .62, normalize(IN.worldNormal).y + (sgN(IN.worldPos.xz * 3) - .5) * .25) * _Snow); o.Albedo = c;
            float3 g = pow(saturate(c), .4545); float w = smoothstep(.3, .6, g.r - g.b) * smoothstep(.5, .8, g.g) * _Lamp;
            o.Emission = c * w * 4 + c * SgLights(IN.worldPos, normalize(IN.worldNormal));
        }
        void fin(Input IN, SurfaceOutput o, inout fixed4 color) { color.rgb = SgFog(color.rgb, IN.worldPos); }
        ENDCG
    }
}

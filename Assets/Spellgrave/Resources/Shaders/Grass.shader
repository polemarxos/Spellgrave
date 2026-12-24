Shader "Spellgrave/Grass"
{
    Properties { _X ("X", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        CGPROGRAM
        #pragma surface surf Lambert vertex:vert finalcolor:fin noforwardadd nolightmap nodynlightmap nodirlightmap nometa nofog
        #pragma target 3.5
        #include "SgCommon.cginc"
        float4 _HeroPos; float _SgTime;
        struct Input { float3 worldPos; float4 col; };
        // color = tint, texcoord.x = 1 at the tip, texcoord1.xy = foot of the tuft. Bends in the wind and away from the hero.
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o); float tip = v.texcoord.x; float2 w = v.texcoord1.xy;
            v.vertex.xz += tip * .13 * float2(sin(_SgTime * 1.7 + w.x * .35 + w.y * .2), cos(_SgTime * 1.3 + w.y * .3));
            float2 d = w - _HeroPos.xz; float l = length(d); v.vertex.xz += tip * d / max(l, .01) * .55 * (1 - smoothstep(.3, 1.5, l));
            o.col = v.color; o.col.rgb *= v.color.a < .5 ? 1 : .55 + .85 * tip;
        }
        void surf(Input IN, inout SurfaceOutput o) { o.Albedo = IN.col.rgb; o.Emission = IN.col.rgb * SgLights(IN.worldPos, float3(0, 1, 0)); }
        void fin(Input IN, SurfaceOutput o, inout fixed4 color) { color.rgb = SgFog(color.rgb, IN.worldPos); }
        ENDCG
    }
}

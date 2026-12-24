Shader "Spellgrave/Ground"
{
    Properties { _X ("X", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert finalcolor:fin noforwardadd nolightmap nodynlightmap nodirlightmap nometa nofog
        #pragma target 3.5
        #include "SgCommon.cginc"
        float4 _Shrines[3];
        struct Input { float3 worldPos; };
        float seg(float2 p, float2 b) { return length(p - b * saturate(dot(p, b) / dot(b, b))); }
        void surf(Input IN, inout SurfaceOutput o)
        {
            float2 w = IN.worldPos.xz; float n = sgF(w * .13), d = sgF(w * 1.1 + 20), f = sgN(w * 7);
            float3 c = lerp(float3(.105, .135, .075), float3(.21, .205, .085), smoothstep(.3, .7, n)); c = lerp(c, float3(.27, .15, .07), smoothstep(.5, .72, sgF(w * .4 + 50)) * .7); c *= .72 + .5 * d + .16 * f;
            float p = length(w) - 4; for (int i = 0; i < 3; i++) { float2 s = _Shrines[i].xz; p = min(p, min(seg(w, s) - 1.5, length(w - s) - 5)); }
            float e = p + (d - .5) * 2.6 + (f - .5) * .5; float3 dirt = float3(.2, .155, .105) * (.7 + .55 * sgF(w * 2.3) + .2 * f); dirt = lerp(dirt, float3(.25, .24, .215), smoothstep(.72, .78, sgN(w * 2.6 + 9)) * .6);
            c = lerp(dirt, c, smoothstep(-.35, .25, e)); c *= 1 - .35 * smoothstep(-.1, .5, e) * (1 - smoothstep(.5, 1.3, e));
            o.Albedo = c; o.Emission = c * SgLights(IN.worldPos, float3(0, 1, 0));
        }
        void fin(Input IN, SurfaceOutput o, inout fixed4 color) { color.rgb = SgFog(color.rgb, IN.worldPos); }
        ENDCG
    }
}

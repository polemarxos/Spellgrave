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
        float4 _Shrines[3]; float _X, _SgTime;
        struct Input { float3 worldPos; };
        float seg(float2 p, float2 b) { return length(p - b * saturate(dot(p, b) / dot(b, b))); }
        void surf(Input IN, inout SurfaceOutput o)
        {
            float2 w = IN.worldPos.xz; float n = sgF(w * .13), d = sgF(w * 1.1 + 20), f = sgN(w * 7);
            float3 c = lerp(float3(.105, .135, .075), float3(.21, .205, .085), smoothstep(.3, .7, n)); c = lerp(c, float3(.27, .15, .07), smoothstep(.5, .72, sgF(w * .4 + 50)) * .7); c *= .72 + .5 * d + .16 * f;
            float p = length(w) - 4; for (int i = 0; i < 3; i++) { float2 s = _Shrines[i].xz; p = min(p, min(seg(w, s) - 1.5, length(w - s) - 5)); }
            float e = p + (d - .5) * 2.6 + (f - .5) * .5; float3 dirt = float3(.2, .155, .105) * (.7 + .55 * sgF(w * 2.3) + .2 * f), glow = 0;
            if (_X > 1.5)
            {   // the forge: black rock with glowing cracks, worn flagstones on the paths
                c = lerp(float3(.1, .085, .095), float3(.2, .165, .165), smoothstep(.25, .75, d)) * (.75 + .4 * f); float r1 = abs(sgF(w * .13 + 30) - .5), r2 = abs(sgF(w * .5 + 90) - .5), patch = smoothstep(.46, .62, sgN(w * .09 + 5)), away = smoothstep(.8, 2.6, e); float k = (smoothstep(.013, .002, r1) + .4 * smoothstep(.012, .001, r2) * smoothstep(.09, .02, r1)) * away * patch; float heat = .7 + .3 * sgN(w * .5 + _SgTime * .35);
                glow = float3(.95, .15, .02) * k * heat + float3(.35, .045, .01) * smoothstep(.09, 0, r1) * away * patch * .3; c *= 1 - k * .5; float2 t = w * .55 + float2(floor(w.y * .55) * .5, 0), q = abs(frac(t) - .5); dirt = float3(.17, .14, .135) * (.7 + .5 * sgH(floor(t)) + .25 * f) * (1 - .55 * smoothstep(.42, .49, max(q.x, q.y)));
            }
            else if (_X > .5)
            {   // the village: snow with blue hollows, trodden paths
                c = lerp(float3(.17, .25, .42), float3(.36, .45, .64), smoothstep(.25, .7, d * .6 + n * .4)) * (.92 + .1 * f); c += smoothstep(.93, 1, sgN(w * 23)) * .25; dirt = lerp(float3(.13, .15, .22), float3(.24, .28, .38), sgF(w * 1.7)) * (.8 + .3 * f); dirt = lerp(dirt, float3(.2, .17, .16), smoothstep(.6, .7, sgF(w * .8 + 9)) * .5);
            }
            else dirt = lerp(dirt, float3(.25, .24, .215), smoothstep(.72, .78, sgN(w * 2.6 + 9)) * .6);
            c = lerp(dirt, c, smoothstep(-.35, .25, e)); c *= 1 - (_X > .5 ? .15 : .35) * smoothstep(-.1, .5, e) * (1 - smoothstep(.5, 1.3, e));
            o.Albedo = c; o.Emission = c * SgLights(IN.worldPos, float3(0, 1, 0)) + glow;
        }
        void fin(Input IN, SurfaceOutput o, inout fixed4 color) { color.rgb = SgFog(color.rgb, IN.worldPos); }
        ENDCG
    }
}

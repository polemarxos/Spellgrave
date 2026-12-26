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
            if (_X > 2.5)
            {   // the tower: six-sided stones, purple carpets with a golden edge and a star in every round place
                const float2 s = float2(1, 1.7320508); float2 u = w * .42; float4 hc = floor(float4(u, u - float2(.5, 1)) / s.xyxy) + .5; float4 h = float4(u - hc.xy * s, u - (hc.zw + .5) * s); bool k0 = dot(h.xy, h.xy) < dot(h.zw, h.zw); float2 q = abs(k0 ? h.xy : h.zw), id = k0 ? hc.xy : hc.zw + 7.3; float he = max(dot(q, s * .5), q.x);
                c = lerp(float3(.062, .068, .15), float3(.115, .115, .235), sgH(id)) * (.75 + .35 * d + .18 * f); c *= 1 - .6 * smoothstep(.455, .49, he); c += float3(.02, .025, .05) * smoothstep(.40, .44, he) * (1 - smoothstep(.44, .46, he));
                float weave = .85 + .15 * sin(w.x * 21) * sin(w.y * 21); float3 rug = float3(.125, .035, .235) * weave * (.85 + .3 * n); float gold = smoothstep(-.42, -.36, p) * (1 - smoothstep(-.12, -.06, p)); rug = lerp(rug, float3(.5, .32, .085) * weave, gold);
                float3 sc = c; c = lerp(rug, c, smoothstep(-.03, .03, p)); c *= 1 - .4 * smoothstep(.45, 0, p) * step(0, p);
                for (int j = -1; j < 3; j++) { float2 v = j < 0 ? w : w - _Shrines[max(j, 0)].xz; float R = j < 0 ? 4 : 5, l = length(v) / R; if (l < 1) { float an = atan2(v.x, v.y), t = 1.2566371, m = an - t * floor(an / t + .5), wd = .016; float am = abs(m); float star = (smoothstep(wd, wd * .4, abs(l * cos(am) - .247)) + smoothstep(wd, wd * .4, abs(l * cos(t - am) - .247)) + smoothstep(wd, wd * .4, abs(l * cos(t + am) - .247))) * step(l, .8); float ring = smoothstep(.014, .006, abs(l - .8)) + smoothstep(.014, .006, abs(l - .9)); ring += step(.8, l) * step(l, .9) * smoothstep(.93, .97, cos(an * 24)) * .8; float ln = saturate(star + ring) * step(l, .93); c = lerp(lerp(c, float3(.05, .03, .12) * weave, step(l, .93)), float3(.6, .42, .14), ln); glow += float3(.5, .3, .09) * ln * (.45 + .15 * sin(_SgTime * 1.3 + j)); } }
                o.Albedo = c; o.Emission = c * SgLights(IN.worldPos, float3(0, 1, 0)) + glow; return;
            }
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

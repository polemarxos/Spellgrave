Shader "Spellgrave/Decal"
{
    Properties { _X ("X", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent-10" "RenderType"="Transparent" }
        Blend One OneMinusSrcAlpha ZWrite Off Cull Off Offset -2, -2
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            #include "SgCommon.cginc"
            float _SgTime;
            // uv = corner; uv1 = colour; uv2 = kind, progress, radius, yaw. Kinds: 0 ring, 1 warning, 2 scorch, 3 pool, 4 shrine, 5 sword cut, 6 contact shadow
            struct a2v { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 col : TEXCOORD1; float4 k : TEXCOORD2; };
            struct v2f { float4 pos : SV_POSITION; float2 u : TEXCOORD0; float4 c : TEXCOORD1; float4 k : TEXCOORD2; float2 w : TEXCOORD3; };
            v2f vert(a2v v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.u = v.uv; o.c = v.col; o.k = v.k; o.w = v.vertex.xz; return o; }
            float4 frag(v2f i) : SV_Target
            {
                float2 u = i.u; float r = length(u), a = 0, so = 0; if (r > 1) discard; float an = atan2(u.y, u.x); float m = i.k.x, p = i.k.y;
                if (m < .5) { float wd = clamp(.75 / max(i.k.z, .1), .05, .3), e = 1 - wd * .35; a = smoothstep(e - wd, e, r) * smoothstep(1, e, r) * (.5 + .6 * sgN(float2(an * 5, _SgTime * 6))); }
                else if (m < 1.5) { float f = step(r, p); a = .2 + .3 * f * (.6 + .4 * r) + smoothstep(.94, .97, r) * .9; so = .25; }
                else if (m < 2.5) { a = smoothstep(1, .35, r + sgF(i.w * 1.6) * .45); so = 1; }
                else if (m < 3.5) a = (1 - r) * (1 - r);
                else if (m < 4.5)
                {
                    float q = smoothstep(.02, 0, abs(r - .95)) + smoothstep(.015, 0, abs(r - .8)); q += smoothstep(.93, 1, cos((an + _SgTime * .25) * 12)) * step(.8, r) * step(r, .95);
                    float s = an - _SgTime * .3; s -= 2.0944 * floor(s / 2.0944); q += smoothstep(.04, 0, abs(r * cos(s - 1.0472) - .38)) * step(r, .79);
                    a = q + .13 * step(r, p) + .35 * smoothstep(.03, 0, abs(r - p)) * step(.01, p);
                }
                else if (m < 5.5)
                {
                    float d = atan2(u.x, u.y) - i.k.w; d -= 6.28318 * floor(d / 6.28318 + .5); float h = i.k.z; float front = lerp(-h, h, saturate(p * 2.2)); float tail = smoothstep(front - 1.6, front, d) * step(d, front) * step(abs(d), h);
                    a = tail * smoothstep(lerp(.92, .42, tail), .95, r) * smoothstep(1, .96, r) * smoothstep(h, h - .3, abs(d)) * saturate((1 - p) * 1.8);
                }
                else { a = (1 - r) * (1 - r * r); so = 1; }
                return float4(i.c.rgb * i.c.a * a, saturate(i.c.a * a * so));
            }
            ENDCG
        }
    }
}

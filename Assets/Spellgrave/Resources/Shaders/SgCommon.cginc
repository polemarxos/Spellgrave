#ifndef SG_COMMON
#define SG_COMMON
// Point lights and fog are done here, the same way in every shader: cheap, and no extra passes for the crowd.
float4 _PLP[4]; float4 _PLC[4]; float4 _FogC; float4 _FogR;
float3 SgLights(float3 wp, float3 n)
{
    float3 s = 0;
    for (int i = 0; i < 4; i++) { float3 d = _PLP[i].xyz - wp; float l = max(length(d), .001); float a = saturate(1 - l / max(_PLP[i].w, .01)); s += _PLC[i].rgb * (a * a * saturate(dot(n, d / l) * .6 + .4)); }
    return s;
}
float3 SgFog(float3 c, float3 wp) { float d = distance(wp, _WorldSpaceCameraPos); return lerp(c, _FogC.rgb, saturate((d - _FogR.x) / (_FogR.y - _FogR.x)) * _FogR.z); }
float sgH(float2 p) { p = frac(p * float2(127.31, 311.7)); p += dot(p, p + 34.23); return frac(p.x * p.y); }
float sgN(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(sgH(i), sgH(i + float2(1, 0)), f.x), lerp(sgH(i + float2(0, 1)), sgH(i + 1), f.x), f.y); }
float sgF(float2 p) { return sgN(p) * .55 + sgN(p * 2.1 + 7) * .3 + sgN(p * 4.3 + 3) * .15; }
#endif

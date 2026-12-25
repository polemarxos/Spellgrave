Shader "Hidden/Spellgrave/Post"
{
    Properties { _MainTex ("", 2D) = "black" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    #pragma target 3.0
    sampler2D_half _MainTex, _BloomTex; float4 _MainTex_TexelSize; float _Amount, _Hurt;
    struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
    v2f vert(appdata_img v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
    float3 S(float2 uv) { return min(tex2D(_MainTex, uv).rgb, 40); }
    float4 pre(v2f i) : SV_Target { float2 t = _MainTex_TexelSize.xy; float3 c = (S(i.uv + t * float2(-1, -1)) + S(i.uv + t * float2(1, -1)) + S(i.uv + t * float2(-1, 1)) + S(i.uv + t)) * .25; float b = max(c.r, max(c.g, c.b)); return float4(c * smoothstep(.75, 1.5, b), 1); }
    float4 down(v2f i) : SV_Target { float2 t = _MainTex_TexelSize.xy; float3 c = S(i.uv) * 4 + S(i.uv + t * float2(-1, -1)) + S(i.uv + t * float2(1, -1)) + S(i.uv + t * float2(-1, 1)) + S(i.uv + t); return float4(c / 8, 1); }
    float4 up(v2f i) : SV_Target { float2 t = _MainTex_TexelSize.xy; float3 c = S(i.uv + float2(-2 * t.x, 0)) + S(i.uv + float2(2 * t.x, 0)) + S(i.uv + float2(0, 2 * t.y)) + S(i.uv + float2(0, -2 * t.y)) + 2 * (S(i.uv + t * float2(-1, 1)) + S(i.uv + t) + S(i.uv + t * float2(1, -1)) + S(i.uv + t * float2(-1, -1))); return float4(c / 12 * .85, 1); }
    // ACES fit by Stephen Hill (the same curve the browser test used)
    float3 aces(float3 v) { v = mul(float3x3(.59719, .35458, .04823, .07600, .90834, .01566, .02840, .13383, .83777), v); float3 a = v * (v + .0245786) - .000090537, b = v * (.983729 * v + .4329510) + .238081; return saturate(mul(float3x3(1.60475, -.53108, -.07367, -.10208, 1.10813, -.00605, -.00327, -.07276, 1.07602), a / b)); }
    float4 fin(v2f i) : SV_Target
    {
        float3 c = tex2D(_MainTex, i.uv).rgb + tex2D(_BloomTex, i.uv).rgb * _Amount; c = aces(c * 1.12 / .6); float2 q = (i.uv - float2(.5, .52)) * float2(1.05, 1); float v = smoothstep(.42, .85, length(q));
        c = lerp(c, float3(.006, .002, .011), v * .62); c = lerp(c, float3(.5, .01, .015), saturate(_Hurt * smoothstep(.25, .75, length(q)))); return float4(c, 1);
    }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment pre
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment down
            ENDCG }
        Pass { Blend One One CGPROGRAM
            #pragma vertex vert
            #pragma fragment up
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fin
            ENDCG }
    }
}

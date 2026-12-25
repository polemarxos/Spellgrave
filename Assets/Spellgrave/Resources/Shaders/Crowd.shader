Shader "Spellgrave/Crowd"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} _BoneTex ("Bones", 2D) = "black" {} _BoneSize ("Size", Vector) = (1,1,0,0) _Glow ("Glow", Color) = (1,1,1,1) _Rim ("Rim", Color) = (0,0,0,1) _Skin ("Hero colours", Vector) = (0,1,1,0) _Dye ("Weapon colour", Vector) = (0,0,0,0) _DyeGlow ("Weapon glow", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf Lambert vertex:vert finalcolor:fin addshadow noforwardadd nolightmap nodynlightmap nodirlightmap nometa nofog
        #pragma target 3.5
        #include "SgCommon.cginc"
        sampler2D _MainTex; sampler2D_float _BoneTex; float4 _BoneSize; float4 _Glow, _Rim, _Skin, _Dye; float _DyeGlow;
        UNITY_INSTANCING_BUFFER_START(P)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Anim)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Tint)
        UNITY_INSTANCING_BUFFER_END(P)
        struct Input { float2 uv_MainTex; float3 worldPos; float3 worldNormal; float3 viewDir; float2 gf; float4 tint; };
        float4 fetch(float x, float row) { return tex2Dlod(_BoneTex, float4((x + .5) / _BoneSize.x, (row + .5) / _BoneSize.y, 0, 0)); }
        void addBone(float slot, float w, float row, inout float4 a, inout float4 b, inout float4 c) { float x = slot * 3; a += fetch(x, row) * w; b += fetch(x + 1, row) * w; c += fetch(x + 2, row) * w; }
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float4 an = UNITY_ACCESS_INSTANCED_PROP(P, _Anim); float4 bi = v.texcoord1, bw = v.texcoord2; float4 a = 0, b = 0, c = 0;
            addBone(bi.x, bw.x * an.z, an.x, a, b, c); addBone(bi.y, bw.y * an.z, an.x, a, b, c); addBone(bi.z, bw.z * an.z, an.x, a, b, c); addBone(bi.w, bw.w * an.z, an.x, a, b, c);
            if (an.z < .999) { float k = 1 - an.z; addBone(bi.x, bw.x * k, an.y, a, b, c); addBone(bi.y, bw.y * k, an.y, a, b, c); addBone(bi.z, bw.z * k, an.y, a, b, c); addBone(bi.w, bw.w * k, an.y, a, b, c); }
            float4 p = float4(v.vertex.xyz, 1); v.vertex.xyz = float3(dot(a, p), dot(b, p), dot(c, p));
            float3 n = v.normal; v.normal = normalize(float3(dot(a.xyz, n), dot(b.xyz, n), dot(c.xyz, n)));
            o.gf = float2(v.texcoord.z, an.w); o.tint = UNITY_ACCESS_INSTANCED_PROP(P, _Tint);
        }
        // hero colours: turns the hue of cloth and metal, leaves skin and leather alone
        float3 recolor(float3 c)
        {
            float mx = max(c.r, max(c.g, c.b)), mn = min(c.r, min(c.g, c.b)), sat = (mx - mn) / max(mx, .001); float warm = step(c.b, c.g) * step(c.g, c.r) * smoothstep(.1, .3, c.g / max(c.r, .001)) * (1 - smoothstep(.93, .99, sat)); float k = _Skin.x * 6.28318, cs = cos(k), sn = sin(k); float3 a = float3(.57735, .57735, .57735);
            float3 q = c * cs + cross(a, c) * sn + a * dot(a, c) * (1 - cs); float l = dot(q, float3(.3, .55, .15)); q = max(0, lerp(l.xxx, q, _Skin.y)) * _Skin.z; return lerp(q, c, warm);
        }
        void surf(Input IN, inout SurfaceOutput o)
        {
            float3 c = tex2D(_MainTex, IN.uv_MainTex).rgb; if (_Skin.w > .5) c = recolor(c); float lum = dot(c, float3(.35, .5, .15)); c = lerp(c, _Dye.rgb * (lum * 2.2 + .05), _Dye.w); c = lerp(c, IN.tint.rgb, IN.tint.a); float3 n = normalize(IN.worldNormal);
            o.Albedo = c; float rf = pow(1 - saturate(dot(n, normalize(IN.viewDir))), 2.5);
            o.Emission = _Glow.rgb * IN.gf.x * 4 + float3(1, .86, .7) * IN.gf.y + IN.tint.rgb * IN.tint.a * .3 + _Rim.rgb * rf * (.4 + .6 * saturate(n.y)) + _Dye.rgb * _DyeGlow * (.12 + lum * .9 + rf * 1.4) + c * SgLights(IN.worldPos, n);
        }
        void fin(Input IN, SurfaceOutput o, inout fixed4 color) { color.rgb = SgFog(color.rgb, IN.worldPos); }
        ENDCG
    }
}

Shader "Cande/Cielo"
{
    // Cielo completo en una pasada: degradado, estrellas, luna, sol, nubes, resplandor de ciudad y cordillera. Los colores llegan en lineal (SetVector).
    Properties
    {
        [NoScaleOffset] _NubesTex ("Nubes", 2D) = "gray" {}
        [NoScaleOffset] _CerrosTex ("Cerros", 2D) = "black" {}
        _Cenit ("Cenit", Vector) = (0.001, 0.001, 0.005, 1)
        _Medio ("Medio", Vector) = (0.002, 0.0025, 0.009, 1)
        _Horizonte ("Horizonte", Vector) = (0.006, 0.0065, 0.014, 1)
        _LadoSol ("Lado del sol", Vector) = (0.006, 0.0065, 0.014, 1)
        _Bruma ("Bruma", Vector) = (0.004, 0.004, 0.0075, 1)
        _NubeLuz ("Nube clara", Vector) = (0.01, 0.011, 0.024, 1)
        _NubeSombra ("Nube oscura", Vector) = (0.0024, 0.0024, 0.005, 1)
        _CerroLejos ("Cordillera", Vector) = (0.0033, 0.0037, 0.009, 1)
        _CerroCerca ("Cerros", Vector) = (0.0015, 0.0018, 0.0037, 1)
        _SolDir ("Hacia el sol", Vector) = (1, 0, 0, 0)
        _LunaDir ("Hacia la luna", Vector) = (0, 1, 0, 1)
        _SolColor ("Sol", Vector) = (1, 0.85, 0.6, 0)
        _Ajuste ("Estrellas, resplandor, nubes, nieve", Vector) = (1, 1, 0.42, 0.1)
        _Extra ("Tiempo, relampago, luces de cerro, tapado", Vector) = (0, 0, 1, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off
        Pass
        {
            Name "Cielo"
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_NubesTex); SAMPLER(sampler_NubesTex); TEXTURE2D(_CerrosTex); SAMPLER(sampler_CerrosTex);
            CBUFFER_START(UnityPerMaterial)
            float4 _Cenit, _Medio, _Horizonte, _LadoSol, _Bruma, _NubeLuz, _NubeSombra, _CerroLejos, _CerroCerca, _SolDir, _LunaDir, _SolColor, _Ajuste, _Extra;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz); o.dir = v.positionOS.xyz; return o;
            }

            //@puro
            float3 Azar3(float3 p) { p = frac(p * float3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yxz + 33.33); return frac((p.xxy + p.yxx) * p.zyx); }

            float3 Estrellas(float3 d, float pix, float t)
            {
                float3 c = floor(d * 90.0), h = Azar3(c + 217.0); if (h.x > 0.06) return float3(0.0, 0.0, 0.0);
                float3 g = Azar3(c + 411.0), s = normalize(c + 0.25 + 0.5 * g); float tam = lerp(0.0010, 0.0024, h.y * h.y * h.y), w = max(tam, pix * 0.8), k = saturate(1.25 - length(d - s) / w);
                float3 q = s * 90.0 - c; float m = min(w * 112.5, 0.45); if (any(q < m) || any(q > 1.0 - m)) return float3(0.0, 0.0, 0.0);       // al llevarla a la esfera se puede salir de su celda: se vería cortada, como una rayita
                float brillo = lerp(0.12, 1.5, h.y * h.y * h.y) * (tam * tam) / (w * w) * (0.78 + 0.22 * sin(t * (1.0 + g.x * 3.0) + g.y * 40.0));
                return lerp(float3(0.70, 0.82, 1.0), float3(1.0, 0.88, 0.70), h.z) * (k * brillo);
            }

            float3 Cielo(float3 d, float3 pixd)
            {
                float t = _Extra.x, alto = saturate(d.y), plano = max(length(d.xz), 0.0001), e = d.y / plano, pix = max(length(pixd), 0.0005); float2 rumbo = d.xz / plano;
                float3 col = lerp(_Horizonte.rgb, _Medio.rgb, smoothstep(0.0, 0.26, alto)); col = lerp(col, _Cenit.rgb, smoothstep(0.14, 0.80, alto));
                // lado por donde sale el sol
                float lado = saturate(dot(rumbo, normalize(_SolDir.xz + float2(0.0001, 0.0)))); col = lerp(col, _LadoSol.rgb, lado * lado * lado * exp(-alto * 5.0) * 0.9);
                // resplandor de la ciudad, al surponiente
                float ciudad = 0.5 + 0.5 * dot(rumbo, float2(-0.74, -0.67)); float3 naranjo = float3(0.075, 0.036, 0.016) * _Ajuste.y; float resp = exp(-alto * 6.5) * (0.22 + 0.78 * ciudad * ciudad); col += naranjo * resp;
                col += Estrellas(d, pix, t) * (_Ajuste.x * smoothstep(0.03, 0.30, alto) * (1.0 - 0.8 * resp));
                // luna
                float3 L = _LunaDir.xyz; float ld = dot(d, L); float3 lx = normalize(cross(float3(0.0, 1.0, 0.0), L)), ly = cross(L, lx); float2 lp = float2(dot(d, lx), dot(d, ly)) / 0.034; float lr = length(lp), luna = _LunaDir.w;
                if (ld > 0.0 && luna > 0.001)
                {
                    float borde = saturate((1.0 - lr) / (pix / 0.034 * 1.2 + 0.01)); float3 n = float3(lp, sqrt(saturate(1.0 - lr * lr))); float fase = smoothstep(-0.05, 0.30, dot(n, normalize(float3(-0.62, 0.30, 0.55))));
                    float m = SAMPLE_TEXTURE2D_LOD(_NubesTex, sampler_NubesTex, lp * 0.10 + 0.31, 0).r; float3 cara = float3(0.93, 0.90, 0.78) * lerp(0.62, 1.05, smoothstep(0.38, 0.62, m)); col = lerp(col, cara * (0.04 + 1.25 * fase), borde * luna);
                    float ang = max(lr - 1.0, 0.0); col += float3(0.16, 0.20, 0.33) * (luna * (exp(-ang * 0.9) * 0.55 + exp(-ang * 0.16) * 0.10) * (1.0 - borde));
                }
                // sol
                float sd = dot(d, _SolDir.xyz), sang = sqrt(max(2.0 - 2.0 * sd, 0.0)); col += _SolColor.rgb * _SolColor.a * (smoothstep(0.040, 0.030, sang) * 7.0 + exp(-sang * 16.0) * 0.9 + exp(-sang * 3.6) * 0.22);
                // nubes
                if (d.y > 0.0)
                {
                    float2 uv = d.xz / (d.y + 0.20) * 0.16 + float2(0.0021, 0.0008) * t; float3 a = SAMPLE_TEXTURE2D_LOD(_NubesTex, sampler_NubesTex, uv, 0).rgb, b = SAMPLE_TEXTURE2D_LOD(_NubesTex, sampler_NubesTex, uv * 2.3 + float2(0.0, 0.0013) * t, 0).rgb;
                    float n = a.r * 0.70 + b.g * 0.34 + (b.b - 0.5) * 0.18, corte = 0.86 - 0.62 * _Ajuste.z, dens = smoothstep(corte, corte + 0.26, n); float3 fuente = _SolColor.a > 0.5 ? _SolDir.xyz : _LunaDir.xyz;
                    float a2 = SAMPLE_TEXTURE2D_LOD(_NubesTex, sampler_NubesTex, uv + fuente.xz * 0.022, 0).r, luz = saturate(0.55 + (a.r - a2) * 4.0 - dens * 0.22); float3 cn = lerp(_NubeSombra.rgb, _NubeLuz.rgb, luz); cn += naranjo * (resp * 1.3 + 0.10 * ciudad) + _NubeLuz.rgb * (pow(saturate(dot(d, fuente)), 24.0) * 0.9); cn += float3(0.55, 0.62, 0.95) * (_Extra.y * (0.35 + 0.65 * a.g));
                    col = lerp(col, cn, dens * smoothstep(0.015, 0.20, d.y) * 0.90);
                }
                col += float3(0.10, 0.12, 0.20) * _Extra.y;
                // cordillera y cerros: panorama generado (R luz de la cara, G nieve, B lejania, A borde)
                float u = frac(atan2(d.x, d.z) / 6.2831853 + 1.0); float4 p = SAMPLE_TEXTURE2D_LOD(_CerrosTex, sampler_CerrosTex, float2(u, clamp(e / 0.20, 0.004, 0.996)), 0); float cubre = saturate((p.a - 0.5) * (16.0 * 0.20 / 128.0) / max(pix, 0.0004) + 0.5) * step(e, 0.198);
                float3 cerro = lerp(_CerroCerca.rgb, _CerroLejos.rgb, smoothstep(0.10, 0.45, p.b)) * lerp(0.62, 1.45, p.r); cerro = lerp(cerro, _NubeLuz.rgb * lerp(0.42, 1.0, p.r), p.g * _Ajuste.w * 0.9); float aire = saturate(0.10 + 0.42 * p.b + 0.40 * exp(-max(e, 0.0) * 26.0)); cerro = lerp(cerro, _Horizonte.rgb, aire);
                float2 lote = float2(u * 1700.0, e * 330.0), li = floor(lote), lf = frac(lote) - 0.5; float3 lh = Azar3(float3(li, 7.0)); float barrio = smoothstep(0.45, 0.62, SAMPLE_TEXTURE2D_LOD(_NubesTex, sampler_NubesTex, float2(u * 5.0, 0.37), 0).g); float casa = step(1.0 - 0.09 * barrio, lh.x) * saturate(1.0 - length(lf) * 2.4) * step(e, 0.045) * step(0.004, e) * step(p.b, 0.30); cerro += float3(1.0, 0.62, 0.26) * (casa * (0.15 + 0.6 * lh.y) * _Extra.z * 0.55);
                col = lerp(col, cerro, cubre); col = lerp(col, _Bruma.rgb, smoothstep(0.030, 0.0, e) * 0.8); return lerp(col, _Bruma.rgb, _Extra.w * (1.0 - 0.55 * smoothstep(0.1, 0.9, alto)));
            }
            //@fin

            half4 Frag(Varyings i) : SV_Target { UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); float3 d = normalize(i.dir); return half4(Cielo(d, fwidth(d)), 1.0); }
            ENDHLSL
        }
    }
    Fallback Off
}

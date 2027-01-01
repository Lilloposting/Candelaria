Shader "Cande/Cielo"
{
    // Cielo completo en una pasada: degradado, via lactea, estrellas, fugaz, luna, sol, nubes, resplandor de ciudad y cordillera. Los colores llegan en lineal (SetVector).
    // Las estrellas son cuentas por pixel sobre la direccion (no hay mallas ni texturas de estrellas): miles por el precio de unas pocas operaciones.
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
        _Via ("Polo de la via lactea, fuerza", Vector) = (0.22, 0.766, 0.604, 0)
        _ViaCentro ("Centro de la via lactea", Vector) = (0.6, 0.24, -0.76, 0)
        _Fugaz ("Fugaz: desde, avance", Vector) = (0, 1, 0, 0)
        _FugazFin ("Fugaz: hasta, brillo", Vector) = (0, 1, 0, 0)
        _Croma ("Aberracion de la curadera (la de URP por 0.05)", Vector) = (0, 0, 0, 0)
        _Lente1 ("Lente de la curadera: centro, ejes", Vector) = (0, 0, 1, 1)
        _Lente2 ("Lente de la curadera: theta, sigma, escala, intensidad", Vector) = (1, 1, 1, 0)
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
            float4 _Cenit, _Medio, _Horizonte, _LadoSol, _Bruma, _NubeLuz, _NubeSombra, _CerroLejos, _CerroCerca, _SolDir, _LunaDir, _SolColor, _Ajuste, _Extra, _Via, _ViaCentro, _Fugaz, _FugazFin, _Croma, _Lente1, _Lente2;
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

            // la cara del cubo donde cae d. w va de -1 a 1, estirado con la tangente para que las celdas midan parecido en todo el cielo (nada de domo con UV que se deforme)
            float2 Cara(float3 d, out float3 e0, out float3 e1, out float3 e2, out float id)
            {
                float3 a = abs(d); float2 w;
                if (a.x >= a.y && a.x >= a.z) { e0 = float3(sign(d.x), 0.0, 0.0); e1 = float3(0.0, 1.0, 0.0); e2 = float3(0.0, 0.0, 1.0); id = 1.5 + sign(d.x) * 0.5; w = d.yz / a.x; }
                else if (a.y >= a.z) { e0 = float3(0.0, sign(d.y), 0.0); e1 = float3(1.0, 0.0, 0.0); e2 = float3(0.0, 0.0, 1.0); id = 3.5 + sign(d.y) * 0.5; w = d.xz / a.y; }
                else { e0 = float3(0.0, 0.0, sign(d.z)); e1 = float3(1.0, 0.0, 0.0); e2 = float3(0.0, 1.0, 0.0); id = 5.5 + sign(d.z) * 0.5; w = d.xy / a.z; }
                return atan(w) * 1.2732395;
            }

            // una capa de estrellas: n celdas por lado de cara y p de ellas con estrella (mas la sube en la via lactea). b brillo de la mas debil a la mas fuerte, q su lugar entre todas (para el amanecer).
            // la distancia se mide en pixeles de pantalla (M pasa de la cara a la pantalla), asi salen redondas aunque la camara sea angular. Cada estrella cabe entera en su celda,
            // asi nunca sale cortada, y nunca mide menos de 1.6 pixeles, asi no parpadea al girar la camara ni el antialiasing la borra. pix: x radianes por pixel, y lo que mide un pixel en la cara
            float3 Capa(float2 w, float id, float n, float p, float2 b, float2 q, float4 M, float2 pix, float t, float apaga, float mas, float halo)
            {
                float2 c = floor((w * 0.5 + 0.5) * n); float3 h = Azar3(float3(c, id * 7.31 + n)); if (h.x > p * mas) return float3(0.0, 0.0, 0.0);
                float3 k = Azar3(float3(c.yx + 19.7, id + n * 0.37)); float2 dw = w - ((c + 0.25 + 0.5 * k.xy) / n * 2.0 - 1.0), dp = float2(dot(M.xy, dw), dot(M.zw, dw)); float x2 = dot(dp, dp);
                float fuerza = h.y * h.y, quiere = max(1.6, (0.0012 + 0.0011 * fuerza * halo) / pix.x), tope = 0.5 / (n * pix.y), R = min(quiere, tope), Rh = min(R * (1.0 + 2.2 * halo), tope);
                if (x2 >= Rh * Rh) return float3(0.0, 0.0, 0.0);
                float centro = saturate(1.0 - x2 / (R * R)), afuera = 1.0 - x2 / (Rh * Rh); afuera *= afuera; float perfil = centro * centro + afuera * afuera * 0.16 * halo;
                // al aclarar se van primero las debiles: cada una se apaga en su momento
                float nivel = lerp(q.x, q.y, fuerza), umbral = 0.62 * (1.0 - nivel), ve = smoothstep(umbral - 0.12, umbral + 0.12, apaga) * sqrt(saturate(apaga) + max(apaga - 1.0, 0.0));
                float titila = 1.0 + (0.12 + 0.20 * k.z) * sin(t * (1.3 + 3.4 * h.z) + k.x * 40.0) * sin(t * (0.5 + 1.1 * k.y) + h.y * 30.0);
                float brillo = lerp(b.x, b.y, fuerza) * min(quiere * quiere / (R * R), 2.0);
                float3 col = lerp(float3(0.66, 0.78, 1.0), float3(1.0, 0.86, 0.66), k.z); col = lerp(col, float3(1.0, 0.62, 0.44), step(0.92, h.z) * halo);
                return col * min(brillo * ve * titila * perfil, 0.9);   // tope bajo el umbral del bloom de URP: el bloom lee la imagen antes de la aberracion y les pondria un halo de colores
            }

            // tres capas: miles de chicas (en finas, si conFinas), unas medianas y pocas grandes con un brillito. via = cuanto cae en la via lactea (ahi hay mas). dx y dy: cuanto cambia d de un pixel al otro
            float3 Estrellas(float3 d, float3 dx, float3 dy, float t, float apaga, float via, float conFinas, out float3 finas)
            {
                float3 e0, e1, e2; float id; float2 w = Cara(d, e0, e1, e2, id);
                // cuanto se mueve w por pixel (jx, jy) y su inversa M, para medir en pantalla
                float de = dot(d, e0); float2 u = float2(dot(d, e1), dot(d, e2)) / de, f = 1.2732395 / ((1.0 + u * u) * de);
                float2 jx = f * (float2(dot(dx, e1), dot(dx, e2)) - u * dot(dx, e0)), jy = f * (float2(dot(dy, e1), dot(dy, e2)) - u * dot(dy, e0));
                float det = jx.x * jy.y - jy.x * jx.y; det = abs(det) < 1e-14 ? 1e-14 : det; float4 M = float4(jy.y, -jy.x, -jx.y, jx.x) / det;
                float T = dot(jx, jx) + dot(jy, jy); float2 pix = float2(sqrt(sqrt(dot(dx, dx) * dot(dy, dy))), sqrt(0.5 * (T + sqrt(max(T * T - 4.0 * det * det, 0.0)))));
                finas = conFinas > 0.5 ? Capa(w, id, 172.0, 0.08, float2(0.05, 0.20), float2(0.0, 0.35), M, pix, t, apaga, 1.0 + 2.8 * via, 0.0) : float3(0.0, 0.0, 0.0);
                return Capa(w, id, 118.0, 0.045, float2(0.16, 0.62), float2(0.3, 0.75), M, pix, t, apaga, 1.0 + 1.3 * via, 0.0) + Capa(w, id, 41.0, 0.085, float2(0.6, 2.4), float2(0.7, 1.0), M, pix, t, apaga, 1.0, 1.0);
            }

            // via lactea: banda tenue con grumos y una grieta de polvo, mas gorda y tibia hacia el centro. Devuelve cuanto cae en la banda
            float Via(float3 d, out float3 col)
            {
                float3 polo = _Via.xyz, cen = _ViaCentro.xyz, lado = cross(polo, cen); float lat = dot(d, polo), lon = atan2(dot(d, lado), dot(d, cen));
                float2 uv = float2(lon * 0.4774648, lat * 1.7);   // 3 / 2pi: la textura da justo tres vueltas, sin costura
                float4 a = SAMPLE_TEXTURE2D_LOD(_NubesTex, sampler_NubesTex, uv + float2(0.13, 0.41), 0), g = SAMPLE_TEXTURE2D_LOD(_NubesTex, sampler_NubesTex, uv * 2.0 + float2(0.71, 0.06), 0);
                float nucleo = exp(-lon * lon * 1.6), ancho = 0.09 + 0.05 * a.r + 0.07 * nucleo, cu = lat - 0.05 * (a.g - 0.5), banda = exp(-cu * cu / (ancho * ancho)), grumo = 0.25 + 1.2 * a.r * (0.6 + 0.6 * g.g);
                float gr = (lat - 0.015 - 0.06 * (a.g - 0.5)) / (0.026 + 0.03 * nucleo), grieta = exp(-gr * gr) * smoothstep(0.35, 0.70, g.r), bulbo = nucleo * exp(-lat * lat / 0.012) * (1.0 + 0.6 * a.g);
                float k = (banda * grumo + bulbo * 1.3) * (1.0 - 0.75 * grieta);
                col = lerp(float3(0.50, 0.58, 0.86), float3(1.0, 0.80, 0.56), nucleo * 0.85) * k; return banda;
            }

            // estrella fugaz: cabeza y cola sobre el arco de _Fugaz a _FugazFin; _Fugaz.w avance 0..1, _FugazFin.w brillo
            float3 Fugaz(float3 d, float pix)
            {
                float3 s = _Fugaz.xyz, e = _FugazFin.xyz, n = normalize(cross(s, e)), ta = cross(n, s); float arco = acos(clamp(dot(s, e), -1.0, 1.0)), a = _Fugaz.w;
                float x = atan2(dot(d, ta), dot(d, s)) / max(arco, 0.001), y = dot(d, n), u = (a - x) / 0.42, w = max(1.3 * pix, 0.0011) * (1.0 - 0.55 * saturate(u));
                float cola = step(0.0, u) * step(u, 1.0) * (1.0 - u) * (1.0 - u) * exp(-y * y / (w * w)), dc = (x - a) * arco, cabeza = exp(-(dc * dc + y * y) / (w * w * 1.6));
                float vive = smoothstep(0.0, 0.10, a) * (1.0 - smoothstep(0.72, 1.0, a));
                return float3(1.0, 0.94, 0.84) * ((cola * 0.9 + cabeza * 1.8) * vive * _FugazFin.w * step(0.0, dot(d, s + e)));
            }

            // la lente de la curadera, igual que DistortUV del posproceso de URP
            float2 Lente(float2 uv)
            {
                if (_Lente2.w == 0.0) return uv;
                uv = (uv - 0.5) * _Lente2.z + 0.5; float2 r = _Lente1.zw * (uv - 0.5 - _Lente1.xy); float ru = max(length(r), 0.00001);
                float k = _Lente2.w > 0.0 ? tan(ru * _Lente2.x) / (ru * _Lente2.y + 0.0001) : _Lente2.x * atan(ru * _Lente2.y) / ru; return uv + r * (k - 1.0);
            }
            // la aberracion de URP: el verde de la salida p sale de Lente(p + Aberra(p)) y el azul de Lente(p + 2 Aberra(p)); el rojo, de Lente(p)
            float2 Aberra(float2 p) { float2 co = 2.0 * p - 1.0; return -co * dot(co, co) * (_Croma.x / 3.0); }
            // para el pixel px de esta imagen: cuanto hay que correr el verde (xy) y el azul (zw), en pixeles, para que caigan donde cae el rojo. Tres vueltas de punto fijo: queda a centesimas de pixel
            float4 Corrimiento(float2 px)
            {
                float2 y = px / _ScreenParams.xy, q = y; for (int i = 0; i < 3; i++) q += y - Lente(q);
                float2 g = q, b = q; for (int j = 0; j < 3; j++) { g = q - Aberra(g); b = q - 2.0 * Aberra(b); }
                return float4(y - Lente(g), y - Lente(b)) * _ScreenParams.xyxy;
            }

            // d direccion, dx y dy cuanto cambia d de un pixel al siguiente, px el pixel en pantalla, adelante hacia donde mira la camara
            float3 Cielo(float3 d, float3 dx, float3 dy, float2 px, float3 adelante)
            {
                float t = _Extra.x, alto = saturate(d.y), plano = max(length(d.xz), 0.0001), e = d.y / plano, pix = max(length(abs(dx) + abs(dy)), 0.0005), pixel = max(max(length(dx), length(dy)), 0.0002); float2 rumbo = d.xz / plano;
                float3 col = lerp(_Horizonte.rgb, _Medio.rgb, smoothstep(0.0, 0.26, alto)); col = lerp(col, _Cenit.rgb, smoothstep(0.14, 0.80, alto));
                // lado por donde sale el sol
                float lado = saturate(dot(rumbo, normalize(_SolDir.xz + float2(0.0001, 0.0)))); col = lerp(col, _LadoSol.rgb, lado * lado * lado * exp(-alto * 5.0) * 0.9);
                // resplandor de la ciudad, al surponiente
                float ciudad = 0.5 + 0.5 * dot(rumbo, float2(-0.74, -0.67)); float3 naranjo = float3(0.075, 0.036, 0.016) * _Ajuste.y; float resp = exp(-alto * 6.5) * (0.22 + 0.78 * ciudad * ciudad); col += naranjo * resp;
                // via lactea y estrellas: se tapan cerca del horizonte, con el resplandor del pueblo y cerca de la luna
                float3 L = _LunaDir.xyz; float ld = dot(d, L), luna = _LunaDir.w, apaga = _Ajuste.x, via = 0.0;
                float claro = smoothstep(0.0, 0.24, alto) * (1.0 - 0.75 * resp) * (1.0 - 0.8 * luna * exp(-(1.0 - ld) * 40.0));
                UNITY_BRANCH if (_Via.w > 0.001) { float3 vc; via = Via(d, vc); col += vc * (_Via.w * claro * 0.016); }
                UNITY_BRANCH if (apaga > 0.001)
                {
                    float3 finas, est = Estrellas(d, dx, dy, t, apaga, via, 1.0, finas); est += finas;
                    // la aberracion de la curadera separa el verde y el azul: aca se corren al reves, asi la estrella llega entera y no en tres puntitos (las rayitas).
                    // _Croma.y por calidad: 0 no se corrige, 1 solo las medianas y grandes, 2 todas
                    UNITY_BRANCH if (_Croma.x > 0.00002 && _Croma.y > 0.5)
                    {
                        // el rayo sobre el plano a distancia 1 de la camara (v) es lineal en pixeles: correrlo ahi es exacto aunque sean 20 pixeles
                        float4 de = Corrimiento(px); float todas = step(1.5, _Croma.y), k = 1.0 / max(dot(d, adelante), 0.05); float3 v = d * k, vx = (dx - d * (dot(dx, adelante) * k)) * k, vy = (dy - d * (dot(dy, adelante) * k)) * k;
                        if (dot(de.zw, de.zw) > 0.09) { float3 fg, fb, g = Estrellas(normalize(v - vx * de.x - vy * de.y), dx, dy, t, apaga, via, todas, fg), b = Estrellas(normalize(v - vx * de.z - vy * de.w), dx, dy, t, apaga, via, todas, fb); fg = lerp(finas, fg, todas); fb = lerp(finas, fb, todas); est = float3(est.r, g.g + fg.g, b.b + fb.b); }
                    }
                    col += est * claro;
                }
                UNITY_BRANCH if (_FugazFin.w > 0.001) col += Fugaz(d, pixel) * claro;
                // luna
                float3 lx = normalize(cross(float3(0.0, 1.0, 0.0), L)), ly = cross(L, lx); float2 lp = float2(dot(d, lx), dot(d, ly)) / 0.034; float lr = length(lp);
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

            half4 Frag(Varyings i) : SV_Target { UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); float3 d = normalize(i.dir); return half4(Cielo(d, ddx(d), ddy(d), i.positionCS.xy, GetViewForwardDir()), 1.0); }
            ENDHLSL
        }
    }
    Fallback Off
}

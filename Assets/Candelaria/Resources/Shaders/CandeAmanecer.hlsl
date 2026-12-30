// Luz y materiales de las maquetas del amanecer. Todo se calcula aqui: no usa las luces de la escena ni mapas de sombra.
// Escrito en el pedazo de HLSL que tambien se deja traducir a GLSL (ver Herramientas/net/VerAmaneceres): sin arreglos de structs ni semanticas.
// p = posicion en metros de la maqueta; X a la derecha, Z al fondo. El sol entra por la ventana: su dibujo en el piso se saca por pixel.

float4 _AmaSolDir;    // xyz hacia el sol, w = fuerza
float4 _AmaSolCol;    // rgb, w = polvo en el aire
float4 _AmaVen;       // ventana: a0, y0, a1, y1 (a = z si esta en el muro izquierdo, x si esta en el del fondo)
float4 _AmaVenB;      // x = 0 al aire libre, 1 muro izquierdo, 2 muro del fondo; y, z = panos a lo ancho y alto; w = medio palillo
float4 _AmaVenC;      // x = plano del muro; y = barrotes redondos (1 si), z = luz de cielo que entra
float4 _AmaCielo;     // luz ambiente de arriba
float4 _AmaPiso;      // luz ambiente que rebota de abajo
float4 _AmaLuz0; float4 _AmaLuzC0;   // focos chicos: xyz + alcance, color
float4 _AmaLuz1; float4 _AmaLuzC1;
float4 _AmaLuz2; float4 _AmaLuzC2;
float4 _AmaReloj;     // x = segundos, y = 0..1 de la escena, z = alba (0 recien aclara, 1 sol arriba)

float AmaAzar(float3 p) { p = frac(p * float3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yxz + 33.33); return frac((p.x + p.y) * p.z); }
float AmaRuido(float3 p)
{
    float3 i = floor(p); float3 f = frac(p); f = f * f * (3.0 - 2.0 * f);
    float a = lerp(lerp(AmaAzar(i), AmaAzar(i + float3(1, 0, 0)), f.x), lerp(AmaAzar(i + float3(0, 1, 0)), AmaAzar(i + float3(1, 1, 0)), f.x), f.y);
    float b = lerp(lerp(AmaAzar(i + float3(0, 0, 1)), AmaAzar(i + float3(1, 0, 1)), f.x), lerp(AmaAzar(i + float3(0, 1, 1)), AmaAzar(i + float3(1, 1, 1)), f.x), f.y);
    return lerp(a, b, f.z);
}

// Cuanto sol pasa por la ventana hasta p (0..1), con la sombra de los palillos. Lejos de la ventana el borde es mas blando.
float AmaVentana(float3 p)
{
    if (_AmaVenB.x < 0.5) return 1.0;
    float3 l = _AmaSolDir.xyz; float t; float a;
    if (_AmaVenB.x < 1.5) { t = (_AmaVenC.x - p.x) / min(l.x, -0.001); a = p.z + l.z * t; }
    else { t = (_AmaVenC.x - p.z) / max(l.z, 0.001); a = p.x + l.x * t; }
    if (t < 0.0) return 1.0;
    float y = p.y + l.y * t; float suave = 0.007 + 0.013 * t;
    float2 q = float2(a - _AmaVen.x, y - _AmaVen.y); float2 lado = float2(_AmaVen.z - _AmaVen.x, _AmaVen.w - _AmaVen.y); float2 pano = lado / _AmaVenB.yz;
    float2 borde = min(q, lado - q); float dentro = smoothstep(-suave, suave, borde.x) * smoothstep(-suave, suave, borde.y);
    float2 c = q / pano; float2 d = (0.5 - abs(frac(c) - 0.5)) * pano; float g = _AmaVenB.w;
    return dentro * smoothstep(g - suave, g + suave, d.x) * smoothstep(g - suave, g + suave, d.y);
}

float3 AmaFoco(float4 luz, float4 col, float3 p, float3 n)
{
    float3 d = luz.xyz - p; float r2 = dot(d, d); float r = sqrt(r2) + 0.0001; float cae = saturate(1.0 - r / max(luz.w, 0.001)); return col.rgb * (saturate(dot(n, d / r) * 0.75 + 0.25) * cae * cae / (0.35 + r2));
}

// Dibujo del material. Devuelve el color ya tocado; gloss sale por brillo.
float3 AmaMaterial(float3 c, float m, float3 p, float3 n, out float brillo)
{
    brillo = 0.0; float3 w = abs(n); float2 u = w.y > 0.6 ? p.xz : (w.x > w.z ? p.zy : p.xy);
    if (m < 0.5) { c *= 0.985 + 0.03 * AmaRuido(p * 7.0); return c; }
    if (m < 1.5) { c *= 0.90 + 0.20 * AmaRuido(p * float3(60, 60, 60)); return c; }                                        // peluche
    if (m < 2.5) { brillo = 0.55; return c; }                                                                               // brillo
    if (m < 3.5) { float v = AmaRuido(float3(u.x * 3.0, u.y * 34.0, 1.7)); c *= 0.86 + 0.26 * v; brillo = 0.10; return c; }  // madera
    if (m < 4.5) { float2 g = abs(frac(u / 0.22) - 0.5); float j = smoothstep(0.462, 0.482, max(g.x, g.y)); c *= 0.96 + 0.07 * AmaAzar(float3(floor(u / 0.22), 3.0)); c = lerp(c, c * 0.62, j); brillo = 0.38 * (1.0 - j); return c; } // baldosa
    if (m < 5.5) { c *= 0.92 + 0.15 * AmaRuido(float3(u.x * 120.0, u.y * 26.0, 0.0)) * AmaRuido(float3(u.x * 26.0, u.y * 120.0, 5.0)) * 1.6; return c; } // tela
    if (m < 6.5) { float s = smoothstep(0.46, 0.5, abs(frac(u.x / 0.26) - 0.5) * 2.0); c *= lerp(0.90, 1.04, s); return c; }   // papel a rayas
    if (m < 7.5) { float2 k = u / 0.21; k.x += 0.5 * frac(floor(k.y) * 0.5) * 2.0; float2 g = frac(k) - 0.5; c *= lerp(0.80, 1.02, smoothstep(0.10, 0.13, length(g))); return c; } // puntitos
    if (m < 8.5) { float2 k = u / float2(0.24, 0.085); k.x += frac(floor(k.y) * 0.5); float2 g = abs(frac(k) - 0.5); float j = max(smoothstep(0.455, 0.48, g.x), smoothstep(0.38, 0.44, g.y)); c *= 0.80 + 0.34 * AmaAzar(float3(floor(k), 1.0)); c = lerp(c, float3(0.42, 0.39, 0.35), j * 0.75); return c; } // ladrillo
    if (m < 9.5) { float v = AmaRuido(p * float3(5, 5, 5)) * 0.6 + AmaRuido(p * float3(42, 42, 42)) * 0.4; c *= 0.70 + 0.55 * v; return c; }  // pasto
    if (m < 10.5) { float v = AmaRuido(float3(u * 6.0 + _AmaReloj.x * float2(0.5, 0.12), _AmaReloj.x * 0.35)); c *= 0.75 + 0.5 * v; brillo = 0.9; return c + smoothstep(0.72, 0.80, v) * 0.16; } // agua
    if (m < 11.5) { c *= 0.94 + 0.10 * AmaRuido(float3(u.x * 4.0, u.y * 90.0, 2.0)); brillo = 0.75; return c; }             // metal
    if (m < 12.5) { brillo = 1.0; return c; }                                                                               // vidrio
    if (m < 13.5) { c *= 0.80 + 0.22 * AmaRuido(p * 9.0) + 0.12 * AmaRuido(p * 60.0); return c; }                           // concreto
    if (m < 14.5) { float f = floor(u.y / 0.135); float x = u.x + AmaAzar(float3(f, 2.0, 0.0)) * 1.3; float t = floor(x / 1.1); c *= 0.84 + 0.24 * AmaAzar(float3(f, t, 7.0)); c *= 0.90 + 0.17 * AmaRuido(float3(u.x * 3.5, u.y * 46.0, f)); float j = max(smoothstep(0.468, 0.488, abs(frac(u.y / 0.135) - 0.5)), smoothstep(0.4945, 0.4975, abs(frac(x / 1.1) - 0.5))); c *= 1.0 - 0.5 * j; brillo = 0.22; return c; } // tablas del piso
    if (m < 15.5) return c;                                                                                                 // cielo
    if (m < 16.5) { c *= 0.93 + 0.10 * AmaRuido(float3(u.x * 5.0, u.y * 70.0, 4.0)); return c; }                           // carton
    if (m < 17.5) { float2 k = floor(u / 0.11); float a = frac((k.x + k.y) * 0.5) * 2.0; c *= lerp(0.72, 1.06, a); return c; } // cuadros
    c *= 0.68 + 0.5 * AmaRuido(p * 6.0) * (0.6 + 0.4 * AmaRuido(p * 50.0)); return c;                                       // tierra
}

// Curva suave para que el sol no se queme.
float3 AmaTono(float3 c) { c = max(c, 0.0) * 1.05; float3 a = c * (c * 0.22 + 1.0); return saturate(a / (c * 0.55 + 0.62) * 0.72); }

// col: rgb lineal + emision. ao: sombra de contacto. sol: sombra del sol horneada. capa: 0 piel, hasta 1 la punta del pelo.
float3 AmaColor(float3 p, float3 n, float3 v, float4 col, float ao, float sol, float m, float capa)
{
    if (m > 14.5 && m < 15.5) return col.rgb;
    float brillo; float3 a = AmaMaterial(col.rgb, m, p, n, brillo); float3 l = _AmaSolDir.xyz; float pel = (m > 0.5 && m < 1.5) ? 1.0 : 0.0;
    float nl = dot(n, l); nl = lerp(saturate(nl), saturate(nl * 0.75 + 0.25), pel); float paso = AmaVentana(p) * smoothstep(0.05, 0.85, sol);
    float ao2 = ao * lerp(1.0, 0.55 + 0.45 * capa, pel);
    float3 luz = lerp(_AmaPiso.rgb, _AmaCielo.rgb, n.y * 0.5 + 0.5) * ao2;
    luz += float3(0.46, 0.42, 0.41) * (saturate(dot(n, normalize(float3(0.55, 0.45, -0.70)))) * ao2 * (1.0 + 0.55 * pel));                       // relleno desde la camara; los monitos un poco mas, para que se les vea la cara
    if (_AmaVenB.x > 0.5)
    {
        float3 cen = _AmaVenB.x < 1.5 ? float3(_AmaVenC.x, (_AmaVen.y + _AmaVen.w) * 0.5, (_AmaVen.x + _AmaVen.z) * 0.5) : float3((_AmaVen.x + _AmaVen.z) * 0.5, (_AmaVen.y + _AmaVen.w) * 0.5, _AmaVenC.x);
        float3 d = cen - p; float r2 = dot(d, d); luz += _AmaCielo.rgb * (_AmaVenC.z * saturate(dot(n, d / sqrt(r2 + 0.0001)) * 0.7 + 0.3) * ao2 / (0.7 + 0.45 * r2));
    }
    luz += (AmaFoco(_AmaLuz0, _AmaLuzC0, p, n) + AmaFoco(_AmaLuz1, _AmaLuzC1, p, n) + AmaFoco(_AmaLuz2, _AmaLuzC2, p, n)) * ao2;
    luz += _AmaSolCol.rgb * (nl * paso * _AmaSolDir.w);
    float3 c = a * luz; float nv = saturate(dot(n, v)); float roce = 1.0 - nv; roce = roce * roce * roce;
    if (pel > 0.5) c += a * roce * (0.35 * ao2 * _AmaCielo.rgb + 0.9 * paso * _AmaSolCol.rgb);
    if (brillo > 0.0) { float3 h = normalize(l + v); float e = pow(saturate(dot(n, h)), lerp(18.0, 90.0, brillo)); c += _AmaSolCol.rgb * (e * paso * brillo * 1.1); c += _AmaCielo.rgb * (brillo * ao * (0.05 + 0.55 * roce)); }
    if (m > 11.5 && m < 12.5) c += _AmaCielo.rgb * 0.10;
    return c + col.rgb * (col.a * 1.9);
}

// Pelo: descarta lo que queda entre pelo y pelo. Devuelve menos que 0 si no hay pelo aqui.
float AmaPelo(float3 p, float capa) { if (capa < 0.004) return 1.0; float3 g = p * 150.0; float h = AmaAzar(floor(g)) * 0.75 + 0.25 * AmaRuido(p * 26.0); return h - capa * 0.92 - 0.04; }

// Luz que se suma: el haz de la ventana (m = 0, laminas cada 18 cm, revueltas por pixel para que no se noten) y el polvo que brilla adentro (m = 1).
float3 AmaHaz(float3 p, float3 v, float4 col, float m, float azar)
{
    if (m < 0.5) p += v * ((azar - 0.5) * 0.18);
    float fuera = _AmaVenB.x < 1.5 ? p.x - _AmaVenC.x : _AmaVenC.x - p.z; if (fuera < 0.0 || p.y < 0.0) return float3(0, 0, 0);
    float w = AmaVentana(p); if (w < 0.004) return float3(0, 0, 0);
    if (m > 0.5) return col.rgb * _AmaSolCol.rgb * (col.a * w * (0.5 + 0.5 * sin(_AmaReloj.x * 1.3 + p.x * 31.0 + p.z * 17.0)));
    float n = AmaRuido(p * 2.2 + float3(0.10, 0.05, 0.07) * _AmaReloj.x) * 0.6 + AmaRuido(p * 6.0 - float3(0.05, 0.12, 0.02) * _AmaReloj.x) * 0.4;
    return col.rgb * _AmaSolCol.rgb * (col.a * 0.18 * w * (0.35 + 1.2 * n) * saturate(1.25 - fuera * 0.24));
}

#ifndef CANDE_HUB_COMUN_INCLUIDO
#define CANDE_HUB_COMUN_INCLUIDO

// La luz de la disco se calcula aqui entera: no usa las luces de URP, asi se ve igual en cualquier calidad y version.
// Todo en metros locales de la disco (piso en y = 0). Lo que va entre las marcas lo lee tambien Herramientas/net/VerHub/visor.html, que lo pasa a GLSL:
// por eso no hay conversiones implicitas ni funciones raras.
#define HUB_LUCES 18
#define HUB_GENTE 24
float4 _HubLuzP[HUB_LUCES];      // xyz donde, w alcance
float4 _HubLuzC[HUB_LUCES];      // rgb lineal con la fuerza
float4 _HubLuzD[HUB_LUCES];      // xyz hacia donde apunta, w coseno del medio angulo (-1 = para todos lados)
float4 _HubGente[HUB_GENTE];     // xyz pies, w radio: sombrita en el piso
float4 _HubBola;                 // xyz centro, w giro en radianes
float _HubTiempo, _HubGolpe, _HubAnimo, _HubPuerta;
float4 _HubOrigen;               // centro del piso de la disco en el mundo
float4 _HubTele;                 // x = cuanto se corre la V de lo que brilla en el atlas (la pelicula del VIP)
CBUFFER_START(UnityPerMaterial)
    float4 _HubCabezal;          // rgb lineal de este cabezal (lente y haz)
CBUFFER_END

struct EntradaHub
{
    float3 pos : POSITION;
    float4 nor : NORMAL;         // w = sombra de contacto
    float4 col : COLOR;          // a = cuanto brilla
    float4 uvx : TEXCOORD0;      // u, v, capa, efecto + fase
    UNITY_VERTEX_INPUT_INSTANCE_ID
};
float3 HubLineal(float3 c) { return c * (c * (c * 0.305306011 + 0.682171111) + 0.012522878); }

float3 HubTono(float h) { return saturate(abs(frac(float3(h, h + 0.6667, h + 0.3333)) * 6.0 - 3.0) - 1.0); }
float HubAzar(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

// >>>
// Baldosas de luz: tres dibujos que se turnan cada ocho segundos.
float3 HubPista(float3 p)
{
    float2 g = (p.xz + float2(4.0, 3.4)) / 0.8; float2 id = floor(g); float2 f = abs(frac(g) - 0.5) * 2.0;
    float t = _HubTiempo; float turno = floor(t / 8.0); float cual = turno - 3.0 * floor(turno / 3.0); float v;
    if (cual < 0.5) { float par = id.x + id.y + floor(t * 1.633); v = frac(par * 0.5) > 0.25 ? 1.0 : 0.12; }
    else if (cual < 1.5) { float r = length(id - float2(4.5, 4.5)); v = pow(0.5 + 0.5 * sin(r * 1.5 - t * 5.0), 2.0); }
    else { v = pow(HubAzar(id + floor(t * 1.633 + HubAzar(id) * 2.0) * 7.0), 2.0); }
    float3 c = HubTono(frac(HubAzar(id + 3.0) * 0.30 + (id.x + id.y) * 0.03 + t * 0.045)); c = c * c + 0.03;
    float orilla = smoothstep(1.0, 0.90, max(f.x, f.y)); float centro = 1.0 - 0.35 * dot(f, f) * 0.5;
    return c * (0.05 + v * (0.35 + 0.55 * _HubAnimo + 0.35 * _HubGolpe)) * orilla * centro + float3(0.004, 0.004, 0.007);
}
// Pantalla del DJ: barras que siguen el ritmo, en puntos gordos.
float3 HubPantalla(float2 uv)
{
    float2 q = uv * float2(60.0, 24.0); float2 id = floor(q); float2 f = frac(q) - 0.5; float t = _HubTiempo;
    float b = floor(id.x / 3.0); float h = 0.18 + 0.55 * HubAzar(float2(b, floor(t * 6.0))) * (0.55 + 0.45 * _HubGolpe) + 0.22 * (0.5 + 0.5 * sin(b * 0.7 + t * 2.0));
    float y = id.y / 24.0; float on = (y < h && id.x - b * 3.0 < 1.5) ? 1.0 : 0.0; float punta = abs(y - h) < 0.045 ? 1.0 : 0.0;
    float3 c = lerp(float3(1.0, 0.10, 0.42), float3(0.12, 0.65, 1.0), y * 1.3) * on + float3(1.0, 0.85, 0.5) * punta * 0.9;
    float onda = exp(-abs(uv.y - 0.72 - 0.10 * sin(uv.x * 9.0 + t * 2.2) - 0.05 * sin(uv.x * 23.0 - t * 3.0)) * 42.0); c += float3(0.45, 0.20, 1.0) * onda * 0.9 + float3(0.030, 0.010, 0.060);
    return c * smoothstep(0.52, 0.26, length(f)) * 1.7;
}
// Lo que brilla solo, segun EfectoHub.
float3 HubEmision(float3 p, float3 n, float3 v, float3 base, float luz, float2 uv, float ef, float fase)
{
    float t = _HubTiempo; float frente = saturate(dot(n, v));
    if (ef < 0.5) return base * luz * 1.7;
    if (ef < 1.5) return HubPista(p);
    if (ef < 2.5) return HubPantalla(uv);
    if (ef < 3.5) { float pega = HubAzar(float2(floor(t * 14.0), floor(fase * 60.0))) > 0.985 ? 0.35 : 1.0; return (base * 2.4 + float3(1.0, 0.95, 0.9) * frente * frente * 0.55) * luz * pega; }
    if (ef < 4.5) return base * luz * (frac(t * 0.8 + fase * 3.0) < 0.5 ? 2.4 : 0.5);
    if (ef < 5.5) { float3 c = HubTono(frac((p.x + p.y + p.z) * 0.045 + t * 0.10 + fase)); return lerp(base, c * c, 0.7) * luz * 1.9; }
    if (ef < 6.5) return base * luz * (0.9 + _HubPuerta * (1.6 + 1.4 * sin(t * 7.0)));
    if (ef < 7.5) { float k = HubAzar(float2(floor(t * 5.0 + fase * 31.0), floor(fase * 997.0))); return float3(0.10, 0.09, 0.13) + HubTono(frac(fase * 7.0 + t * 0.1)) * pow(k, 7.0) * 3.0 + pow(k, 18.0) * 4.0; }
    if (ef > 9.5) return _HubCabezal.xyz * (1.2 + 2.2 * pow(frente, 6.0));
    if (ef > 8.5 && ef < 9.5) return base * _HubGolpe * 0.9 + float3(0.10, 0.01, 0.05) * _HubGolpe;
    return float3(0.0, 0.0, 0.0);
}
// Manchitas de la bola disco, dando vueltas por toda la sala.
float3 HubManchas(float3 p, float3 n)
{
    float3 d = p - _HubBola.xyz; float l = length(d); d = d / max(l, 0.01); float al = acos(clamp(d.y, -1.0, 1.0)) / 3.14159265; float fi = (atan2(d.x, d.z) - _HubBola.w) / 6.2831853;
    float filas = 17.0; float fila = floor(al * filas); float cols = max(4.0, floor(30.0 * sin((fila + 0.5) / filas * 3.14159265))); float q = (fi + HubAzar(float2(fila, 5.0))) * cols; float col = floor(q); col = col - cols * floor(col / cols);
    float2 f = float2(frac(q) - 0.5, frac(al * filas) - 0.5); float a = HubAzar(float2(fila, col)); f.x += (a - 0.5) * 0.4; f = abs(f) * float2(1.15, 1.0); float m = smoothstep(0.30, 0.15, max(f.x, f.y)) * (a > 0.42 ? 1.0 : 0.0);
    float3 c = lerp(float3(1.0, 0.92, 0.85), HubTono(frac(a * 5.0 + _HubTiempo * 0.05)), 0.45); return c * m * saturate(dot(n, -d) * 1.4) * (0.42 + 0.35 * _HubAnimo) / (0.6 + l * l * 0.035);
}
// Reflejo barato en el piso pulido: mira hacia donde rebota la vista y pregunta que hay en esa pared.
float3 HubReflejo(float3 p, float3 r)
{
    float3 lado = float3(r.x > 0.0 ? 13.9 : -13.9, r.y > 0.0 ? 5.1 : 0.0, r.z > 0.0 ? 8.8 : -8.8); float3 k = (lado - p) / (abs(r) + 0.0001) * sign(lado - p) ; k = abs(k); float s = min(k.x, min(k.y, k.z)); float3 q = p + r * s; float3 c = float3(0.015, 0.010, 0.022);
    float franja = exp(-abs(q.y - 4.96) * 5.0); c += franja * lerp(float3(0.75, 0.12, 0.42), float3(0.15, 0.55, 0.75), saturate(-q.x * 0.08 + 0.5)) * 0.8;
    if (q.z > 8.6) { float pan = smoothstep(2.3, 2.0, abs(q.x)) * smoothstep(0.9, 1.1, q.y) * smoothstep(2.95, 2.7, q.y); c += pan * lerp(float3(0.95, 0.12, 0.45), float3(0.15, 0.55, 0.9), q.y - 1.4); c += smoothstep(3.7, 3.0, abs(q.x)) * exp(-abs(q.y - 4.05) * 3.0) * float3(1.0, 0.10, 0.40) * 0.8; c += smoothstep(1.4, 1.0, abs(q.x - 9.4)) * exp(-abs(q.y - 3.0) * 4.0) * float3(0.05, 0.6, 0.9); }
    if (q.x < -13.3) c += smoothstep(-2.9, -2.3, q.z) * smoothstep(5.4, 4.8, q.z) * smoothstep(0.9, 1.3, q.y) * smoothstep(3.4, 2.9, q.y) * float3(0.95, 0.48, 0.12) * 0.7;
    if (q.x > 13.3) c += smoothstep(-4.2, -3.5, q.z) * smoothstep(6.2, 5.4, q.z) * exp(-abs(q.y - 2.6) * 1.1) * float3(0.6, 0.38, 0.2) * 0.5;
    if (q.z < -8.3) c += smoothstep(1.6, 1.2, abs(q.x)) * exp(-abs(q.y - 2.9) * 2.5) * float3(0.1, 0.9, 0.5) * 0.7;
    return c;
}
float3 CandeDisco(float3 p, float3 n, float3 v, float3 alb, float brillo, float ao, float luz, float4 uv, float ef, float fase)
{
    float3 suma = lerp(float3(0.040, 0.027, 0.056), float3(0.090, 0.066, 0.125), n.y * 0.5 + 0.5) * ao * ao; float3 lustre = float3(0.0, 0.0, 0.0); float ac = lerp(1.0, ao, 0.7);
    [loop] for (int i = 0; i < 18; i++)
    {
        float3 d = _HubLuzP[i].xyz - p; float d2 = dot(d, d); float r = _HubLuzP[i].w; float w = saturate(1.0 - d2 * d2 / (r * r * r * r)); if (w <= 0.0) continue; d = d / sqrt(d2 + 0.0001); w = w * w / (1.0 + d2 * 0.42);
        float ab = _HubLuzD[i].w; if (ab > -0.5) { float co = dot(-d, _HubLuzD[i].xyz); float s = saturate((co - ab) / ((1.0 - ab) * 0.45)); w *= s * s; }
        float nd = saturate((dot(n, d) + 0.18) / 1.18); suma += _HubLuzC[i].xyz * (w * nd * ac); float3 h = normalize(d + v); lustre += _HubLuzC[i].xyz * (w * pow(saturate(dot(n, h)), 12.0 + 150.0 * brillo * brillo) * brillo * 0.55 * nd);
    }
    suma += HubManchas(p, n) * ac;
    // la pista alumbra lo que tiene cerca
    float2 cp = max(abs(p.xz - float2(0.0, 0.6)) - 4.0, float2(0.0, 0.0)); float cerca = exp(-length(cp) * 0.75) * exp(-p.y * 0.55); suma += HubTono(frac(_HubTiempo * 0.045 + 0.1)) * cerca * saturate(0.55 - n.y * 0.45) * (0.10 + 0.14 * _HubAnimo) * ao;
    float sombra = 1.0; if (n.y > 0.6) { [loop] for (int j = 0; j < 24; j++) { float4 g = _HubGente[j]; float alto = g.y - p.y; if (alto > -0.25 && alto < 1.6) { float2 e = (p.xz - g.xz) / (g.w * (1.0 + 0.5 * saturate(alto))); sombra *= 1.0 - 0.78 * exp(-dot(e, e) * 1.5) * (1.0 - saturate(alto * 0.6)); } } }
    float3 c = alb * suma * sombra + lustre * sombra; float fr = pow(1.0 - saturate(dot(n, v)), 4.0);
    if (n.y > 0.9 && p.y < 0.62) { bool esPista = ef > 0.5 && ef < 1.5; float pulido = esPista ? 0.8 : brillo * brillo; c += HubReflejo(p, reflect(-v, normalize(n + float3(0.0, 0.6, 0.0)))) * (0.05 + 0.60 * fr) * pulido * sombra; }
    else c += suma * fr * 0.10 * brillo;
    if (luz > 0.003 || ef > 6.5) c += HubEmision(p, n, v, alb, luz, uv.xy, ef, fase) * lerp(1.0, sombra, 0.7);
    return c;
}
// <<<
#endif

#ifndef CANDE_INTERIOR_COMUN
#define CANDE_INTERIOR_COMUN

// Lo que comparten los pases de Cande/Interior y Cande/InteriorAire. SistemaInteriores escribe todo esto.
CBUFFER_START(UnityPerMaterial)
    float4 _Origen;      // xyz = centro del piso del local en el mundo, w = alto del cielo
    float4 _Tinte;       // rgb lineal por exposicion
    float4 _ColorB;      // rgb lineal del segundo circuito
    float4 _Mojado;      // rectangulo recien trapeado en metros del local (x0, z0, x1, z1)
    float4 _Brillos;     // x = fuerza de lo que emite, y = fuerza de los reflejos
CBUFFER_END

float4 _InteriorLuces;       // x = luz general (0 = corte), y = segundo circuito, z = neones, w = cuanto se tambalea todo (0..1)
float4 _InteriorTiempo;      // x = segundos
float4 _InteriorCuerpos[16]; // en el mundo: xyz = pies, w = radio (0 = nadie)
float4 _InteriorRotas[4];    // botellas quebradas, en el mundo: xyz = centro, w = radio

struct Entrada
{
    float3 pos : POSITION;
    float4 nor : NORMAL;
    float4 col : COLOR;       // a = emision
    float4 uvx : TEXCOORD0;   // u, v, capa, efecto + fase
    float2 uvl : TEXCOORD1;   // mapa de luz
    float4 luz : TEXCOORD2;   // luz por vertice: raiz(luz / 4)
    float4 eje : TEXCOORD3;   // eje del movimiento y su dato
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

float3 InteriorGira(float3 v, float3 e, float a)
{
    float c = cos(a), s = sin(a);
    return v * c + cross(e, v) * s + e * (dot(e, v) * (1.0 - c));
}

// Mueve lo que se mueve: rodillos, botellas, lamparas colgantes, aspas. pos y nor en metros del objeto.
void InteriorMover(inout float3 p, inout float3 n, float efecto, float4 eje)
{
    float ef = floor(efecto + 0.0001), t = _InteriorTiempo.x;
    if (ef < 4.5) return;
    if (ef > 4.5 && ef < 5.5)
    {
        float a = t * eje.w * 6.2831853;
        p = eje.xyz + InteriorGira(p - eje.xyz, float3(1, 0, 0), a);
        n = InteriorGira(n, float3(1, 0, 0), a);
    }
    else if (ef > 5.5 && ef < 6.5)
    {
        float3 base = TransformObjectToWorld(eje.xyz);
        float cerca = 0.0;
        for (int i = 0; i < 16; i++)
        {
            float3 d = _InteriorCuerpos[i].xyz - base;
            if (_InteriorCuerpos[i].w > 0.0 && abs(d.y) < 2.2) cerca = max(cerca, 1.0 - smoothstep(0.5, 1.5, length(d.xz)));
        }
        float amp = 0.012 + _InteriorLuces.w * 0.05 + cerca * 0.16;
        float w = t * (2.6 + eje.w * 1.7) + eje.w * 40.0;
        float3 e = normalize(float3(cos(eje.w * 19.0), 0.0, sin(eje.w * 19.0)));
        float a = sin(w) * amp;
        p = eje.xyz + InteriorGira(p - eje.xyz, e, a);
        n = InteriorGira(n, e, a);
        for (int k = 0; k < 4; k++)
        {
            float3 r = _InteriorRotas[k].xyz - base;
            if (_InteriorRotas[k].w > 0.0 && dot(r, r) < _InteriorRotas[k].w * _InteriorRotas[k].w) p = eje.xyz;
        }
    }
    else if (ef > 6.5 && ef < 7.5)
    {
        float a = sin(t * (0.9 + frac(eje.w * 7.3) * 0.5) + eje.w * 6.2831853) * 0.018;
        float3 e = normalize(float3(cos(eje.w * 5.0), 0.0, sin(eje.w * 5.0)));
        p = eje.xyz + InteriorGira(p - eje.xyz, e, a);
    }
    else if (ef > 9.5 && ef < 10.5)
    {
        float a = t * eje.w * 6.2831853;
        p = eje.xyz + InteriorGira(p - eje.xyz, float3(0, 1, 0), a);
        n = InteriorGira(n, float3(0, 1, 0), a);
    }
}

float3 InteriorLineal(float3 c)
{
#ifdef UNITY_COLORSPACE_GAMMA
    return c;
#else
    return c * (c * (c * 0.305306011 + 0.682171111) + 0.012522878);
#endif
}

#endif

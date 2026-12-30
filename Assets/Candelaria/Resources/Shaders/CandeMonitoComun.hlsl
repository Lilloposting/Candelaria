#ifndef CANDE_MONITO_COMUN_INCLUIDO
#define CANDE_MONITO_COMUN_INCLUIDO

// Comun a CandeMonitoLiso, CandeMonitoPelo y CandeMonitoHaz. Escrito contra URP 17.7 (Unity 6000.7).
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

// Los tres shaders comparten este bloque para que el SRP Batcher los agrupe.
CBUFFER_START(UnityPerMaterial)
    float4 _AtlasMonitos_ST;
    float4 _Tinte;      // rgb multiplica, a = cuanto se ve (bajo 1 se cala en puntitos)
    float4 _Inercia;    // xyz metros que se atrasa la punta del pelo, w = viento
    float _Capa;        // 0 = piel, 1 = punta del pelo
    float _LargoPelo;   // metros cuando el largo del vertice es 1
    float _Inflar;      // sin capas: engorda la piel para que la silueta sea la misma
    float _Mojado;
    float _Fresnel;
    float _Brillo;
CBUFFER_END

TEXTURE2D(_AtlasMonitos); SAMPLER(sampler_AtlasMonitos);
TEXTURE2D(_Mechones);     SAMPLER(sampler_Mechones);

struct Entrada
{
    float4 positionOS : POSITION;
    float3 normalOS   : NORMAL;
    float4 tangentOS  : TANGENT;     // en el pelo: hacia donde se peina
    float4 color      : COLOR;       // rgb en sRGB; a = brillo propio (liso) o largo del pelo (pelo)
    float4 uv         : TEXCOORD0;   // liso: xy atlas, z lustre. pelo: xy mechones, z peinado, w sombra
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

float3 CandeLineal(float3 c)
{
#ifdef UNITY_COLORSPACE_GAMMA
    return c;
#else
    return c * (c * (c * 0.305306011 + 0.682171111) + 0.012522878);
#endif
}

// Transparencia de puntitos: sirve en pasadas opacas y no necesita ordenar.
void CandeCalar(float4 positionCS, float visible)
{
    if (visible < 0.995)
    {
        uint2 p = uint2(positionCS.xy) & 3u;
        const float4x4 bayer = float4x4(0.5, 8.5, 2.5, 10.5, 12.5, 4.5, 14.5, 6.5, 3.5, 11.5, 1.5, 9.5, 15.5, 7.5, 13.5, 5.5);
        clip(visible - bayer[p.x][p.y] / 16.0);
    }
}

// Corre el vertice hacia afuera segun la capa, lo peina, lo deja caer y lo atrasa con el movimiento.
float3 CandePelo(float3 posWS, float3 nWS, float3 tWS, float largo, float peine)
{
    float l = largo * _LargoPelo, k = _Capa;
    float3 p = posWS + nWS * (l * (_Inflar + k * (1.0 - 0.35 * peine * k)));
    p += tWS * (l * k * k * peine * 1.1);
    p.y -= l * k * k * 0.22;
    float v = sin(_Time.y * 2.3 + posWS.x * 3.1 + posWS.z * 2.7) * 0.5 + sin(_Time.y * 5.1 + posWS.x * 7.0 - posWS.y * 5.0) * 0.25;
    p += (_Inercia.xyz + float3(0.45, 0.0, 0.3) * (v * _Inercia.w)) * (largo * k * k);
    return p;
}

#endif

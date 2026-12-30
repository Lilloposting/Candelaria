#ifndef CANDE_LUZ_INCLUIDO
#define CANDE_LUZ_INCLUIDO

// Luz de la calle de noche. SistemaCiudad deja estas variables globales; cualquier shader del juego puede leerlas para que
// monitos, autos y objetos reciban los mismos pozos de luz que el pueblo, sin luces de verdad.
// Uso: #include "CandeLuz.hlsl" despues de Core.hlsl y sumar CandeLuzCalle(posicion, normal) a la luz (lineal) antes de multiplicar por el color.

TEXTURE2D(_CandeLuzMapa);        // visto desde arriba, rgb = raiz(luz / 6)
SAMPLER(sampler_CandeLuzMapa);
float4 _CandeLuzRect;            // xy = esquina suroeste (x, z), zw = 1 / tamano
float4 _CandeCiudad;             // x = noche 0..1, y = fuerza de la luz de calle, z = segundos, w = libre

half3 CandeLuzCalle(float3 posicion, float3 normal)
{
    // corrido hacia donde mira la cara: un muro recibe la luz que tiene al frente
    float2 uv = (posicion.xz + normal.xz * 0.9 - _CandeLuzRect.xy) * _CandeLuzRect.zw;
    half3 l = SAMPLE_TEXTURE2D_LOD(_CandeLuzMapa, sampler_CandeLuzMapa, uv, 0).rgb;
    // los faroles cuelgan a unos seis metros: mas arriba se acaba la luz. Bajo tierra (la disco y los interiores van en -50 y -60) no llega nada
    half alto = (1.0 - smoothstep(2.5, 9.0, posicion.y)) * smoothstep(-12.0, -8.0, posicion.y);
    half cara = 0.30 + 0.70 * max(normal.y, 0.25);
    return l * l * (6.0 * _CandeCiudad.y * alto * cara);
}

#endif

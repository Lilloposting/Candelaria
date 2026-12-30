#ifndef CANDE_MONITO_LUZ_INCLUIDO
#define CANDE_MONITO_LUZ_INCLUIDO

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
// CandeLuz.hlsl es del modulo ciudad (va en esta misma carpeta): los pozos de luz de los faroles. Sin pueblo armado _CandeCiudad.y vale 0 y no suma nada.
#include "CandeLuz.hlsl"

// Luz simple y suave: difusa envolvente, un lustre barato y nada mas. envuelve: 0 = duro, 0.4 = peluche.
float3 CandeAporte(Light luz, float3 albedo, float3 n, float3 v, float envuelve, float lustre)
{
    float at = luz.distanceAttenuation * luz.shadowAttenuation;
    float d = saturate((dot(n, luz.direction) + envuelve) / (1.0 + envuelve));
    float3 c = albedo * d;
    if (lustre > 0.01)
    {
        float3 h = normalize(luz.direction + v);
        c += pow(saturate(dot(n, h)), lerp(12.0, 90.0, lustre)) * lustre * 0.35;
    }
    return c * luz.color * at;
}

float3 CandeIluminar(float3 albedo, float3 n, float3 posWS, float4 positionCS, float envuelve, float lustre, float borde)
{
    InputData inputData = (InputData)0;      // el nombre lo exige LIGHT_LOOP_BEGIN
    inputData.positionWS = posWS;
    inputData.positionCS = positionCS;
    inputData.normalWS = n;
    inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(posWS);
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(positionCS);
    inputData.shadowCoord = TransformWorldToShadowCoord(posWS, false);
    half4 mascara = half4(1, 1, 1, 1);
    AmbientOcclusionFactor ao = CreateAmbientOcclusionFactor(inputData.normalizedScreenSpaceUV, half(1.0), false);
    float3 v = inputData.viewDirectionWS;

    float3 ambiente = max(0.0, SampleSH(half3(n))) * ao.indirectAmbientOcclusion;
    // de noche en la calle los monitos se recortan un poco mas claros que el pueblo: si no, lejos de un farol quedan negros. Bajo tierra (disco, interiores, estudio de fotos) no
    ambiente *= 1.0 + 0.75 * _CandeCiudad.x * smoothstep(-12.0, -8.0, posWS.y);
    // el farol cuelga arriba: la guata, el menton y las suelas quedan un poco en sombra
    float3 calle = CandeLuzCalle(posWS, n) * (ao.indirectAmbientOcclusion * lerp(0.55, 1.0, saturate(n.y * 0.7 + 0.75)));
    float3 suma = albedo * (ambiente + calle);
    Light sol = GetMainLight(inputData, mascara, ao, true, false);
    suma += CandeAporte(sol, albedo, n, v, envuelve, lustre);

#if defined(_ADDITIONAL_LIGHTS)
    uint cuantas = GetAdditionalLightsCount();
    #if USE_CLUSTER_LIGHT_LOOP
    [loop] for (uint dirIndex = 0; dirIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); dirIndex++)
    {
        Light dirLuz = GetAdditionalLight(dirIndex, inputData, mascara, ao, true, false);
        suma += CandeAporte(dirLuz, albedo, n, v, envuelve, lustre);
    }
    #endif
    LIGHT_LOOP_BEGIN(cuantas)
        Light luz = GetAdditionalLight(lightIndex, inputData, mascara, ao, true, false);
        suma += CandeAporte(luz, albedo, n, v, envuelve, lustre);
    LIGHT_LOOP_END
#endif

    // contraluz de peluche: solo en las puntas
    float f = 1.0 - saturate(dot(n, v)); f = f * f * f;
    suma += albedo * f * borde * (ambiente + calle * 0.6 + sol.color * (0.25 * sol.shadowAttenuation));
    return suma;
}

half4 CandeSalida(float3 c, float4 positionCS)
{
    c = GetPreExposureMultiplier() * BlendDistanceFog(c, positionCS);
    return half4(ClampExposed(c), 1.0);
}

#endif

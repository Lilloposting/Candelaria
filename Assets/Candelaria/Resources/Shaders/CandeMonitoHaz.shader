// Conos de linterna, burbujas de escudo, vidrios y brillos: sin luz, color por vertice premultiplicado (A = cuanto tapa).
Shader "Candelaria/MonitoHaz"
{
    Properties
    {
        [NoScaleOffset] _AtlasMonitos ("Letreros", 2D) = "white" {}
        [NoScaleOffset] _Mechones ("Mechones", 2D) = "gray" {}
        _Tinte ("Tinte y visibilidad", Color) = (1, 1, 1, 1)
        _Inercia ("Inercia y viento", Vector) = (0, 0, 0, 0.01)
        _Capa ("Capa", Float) = 0
        _LargoPelo ("Largo del pelo", Float) = 0.07
        _Inflar ("Inflar", Float) = 0
        _Mojado ("Mojado", Float) = 0
        _Fresnel ("Solo bordes", Float) = 0
        _Brillo ("Brillo", Float) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Haz"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile_instancing
            #include "CandeMonitoComun.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareExposureTexture.hlsl"
            struct Paso { float4 positionCS : SV_POSITION; float4 color : TEXCOORD0; float3 normalWS : TEXCOORD1; float3 positionWS : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
            Paso Vert(Entrada e)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(e); UNITY_TRANSFER_INSTANCE_ID(e, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionWS = TransformObjectToWorld(e.positionOS.xyz); o.positionCS = TransformWorldToHClip(o.positionWS); o.normalWS = TransformObjectToWorldNormal(e.normalOS); o.color = float4(CandeLineal(e.color.rgb), e.color.a);
                return o;
            }
            half4 Frag(Paso i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 v = GetWorldSpaceNormalizeViewDir(i.positionWS);
                float de_lado = abs(dot(normalize(i.normalWS), v));
                // _Fresnel 1: se ven los bordes (burbuja). -1: se ve el centro (cono de luz). 0: parejo.
                float k = _Fresnel > 0.5 ? 0.12 + (1.0 - saturate(de_lado)) * (1.0 - saturate(de_lado)) : _Fresnel < -0.5 ? de_lado * de_lado : 1.0;
                float3 c = i.color.rgb * _Tinte.rgb * (k * _Brillo * _Tinte.a);
                c = BlendDistanceFogColor(c, i.positionCS, float3(0.0, 0.0, 0.0));
                return half4(ClampExposed(c * GetPreExposureMultiplier()), saturate(i.color.a * _Tinte.a * k));
            }
            ENDHLSL
        }
    }
    Fallback Off
}

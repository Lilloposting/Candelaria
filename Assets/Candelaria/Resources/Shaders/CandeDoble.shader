Shader "Cande/Doble"
{
    // Doble visión: vuelve a pintar lo opaco de la pantalla corrido hacia los lados y medio transparente. Va antes de los halos y partículas.
    Properties { _Corre ("Corrimiento xy, fuerza, onda", Vector) = (0, 0, 0, 0) }
    SubShader
    {
        Tags { "Queue" = "Transparent-20" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Doble"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
            float4 _Corre;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; UNITY_VERTEX_OUTPUT_STEREO };

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = float4(v.positionOS.xy, UNITY_NEAR_CLIP_VALUE, 1.0); return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); float2 uv = GetNormalizedScreenSpaceUV(i.positionCS); float2 o = _Corre.xy + float2(sin(uv.y * 9.0 + _Corre.w) * 0.0025, 0.0) * _Corre.z;
                float3 a = SampleSceneColor(uv + o), b = SampleSceneColor(uv - o); return half4((a + b) * 0.5, _Corre.z);
            }
            ENDHLSL
        }
    }
    Fallback Off
}

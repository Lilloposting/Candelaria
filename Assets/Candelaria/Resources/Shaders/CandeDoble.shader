Shader "Cande/Doble"
{
    // Doble visión: vuelve a pintar lo opaco de la pantalla corrido hacia los lados y medio transparente. Va antes de los halos y partículas.
    // El cielo no se dobla (se mira en la profundidad): las estrellas salían de a tres, como rayitas.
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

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
            // 1 si en ese punto hay algo, 0 si es cielo (el cielo no escribe profundidad: queda el fondo)
            float Solido(float2 uv)
            {
                float z = SampleSceneDepth(uv);
            #if UNITY_REVERSED_Z
                return z > 0.0000001 ? 1.0 : 0.0;
            #else
                return z < 0.9999999 ? 1.0 : 0.0;
            #endif
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); float2 uv = GetNormalizedScreenSpaceUV(i.positionCS); float2 o = _Corre.xy + float2(sin(uv.y * 9.0 + _Corre.w) * 0.0025, 0.0) * _Corre.z;
                float3 a = SampleSceneColor(uv + o), b = SampleSceneColor(uv - o); float wa = Solido(uv + o), wb = Solido(uv - o), w = wa + wb; if (w < 0.01) return half4(0.0, 0.0, 0.0, 0.0);
                return half4((a * wa + b * wb) / w, _Corre.z * w * 0.5);
            }
            ENDHLSL
        }
    }
    Fallback Off
}

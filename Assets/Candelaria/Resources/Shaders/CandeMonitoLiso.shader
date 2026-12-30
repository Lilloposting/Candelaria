// Ojos, bocas, ropa, items y autos: color por vertice, letreros en un atlas, brillo propio y lustre por vertice.
Shader "Candelaria/MonitoLiso"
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
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Cull Off

        Pass
        {
            Name "Monito"
            Tags { "LightMode" = "UniversalForwardOnly" }
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #pragma multi_compile_instancing
            #include "CandeMonitoComun.hlsl"
            #include "CandeMonitoLuz.hlsl"
            struct Paso { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; float4 uv : TEXCOORD2; float4 color : TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
            Paso Vert(Entrada e)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(e); UNITY_TRANSFER_INSTANCE_ID(e, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 n = normalize(TransformObjectToWorldNormal(e.normalOS));
                float3 p = TransformObjectToWorld(e.positionOS.xyz);
                o.positionWS = p; o.normalWS = n; o.positionCS = TransformWorldToHClip(p); o.uv = e.uv; o.color = float4(CandeLineal(e.color.rgb), e.color.a);
                return o;
            }
            half4 Frag(Paso i, FRONT_FACE_TYPE cara : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                CandeCalar(i.positionCS, _Tinte.a);
                float3 n = normalize(i.normalWS);
                n *= IS_FRONT_VFACE(cara, 1.0, -1.0);
                float3 a = i.color.rgb * SAMPLE_TEXTURE2D(_AtlasMonitos, sampler_AtlasMonitos, i.uv.xy).rgb * _Tinte.rgb;
                float3 c = CandeIluminar(a, n, i.positionWS, i.positionCS, 0.18, max(i.uv.z, 0.4 * _Mojado), 0.0);
                float b = i.color.a * _Brillo;
                c += a * b * (b > 0.5 ? 2.2 : 1.0);
                return CandeSalida(c, i.positionCS);
            }
            ENDHLSL
        }

        // Solo la piel bota sombra: las capas del pelo apagan esta pasada por codigo (Material.SetShaderPassEnabled).
        Pass
        {
            Name "Sombra"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "CandeMonitoComun.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float3 _LightPosition;
            struct Paso { float4 positionCS : SV_POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            Paso Vert(Entrada e)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(e); UNITY_TRANSFER_INSTANCE_ID(e, o);
                float3 n = normalize(TransformObjectToWorldNormal(e.normalOS));
                float3 p = TransformObjectToWorld(e.positionOS.xyz);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 l = normalize(_LightPosition - p);
                #else
                float3 l = _LightDirection;
                #endif
                o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, l)));
                return o;
            }
            half4 Frag(Paso i) : SV_Target { CandeCalar(i.positionCS, _Tinte.a); return half4(0.0, 0.0, 0.0, 0.0); }
            ENDHLSL
        }

        Pass
        {
            Name "Profundidad"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "CandeMonitoComun.hlsl"
            struct Paso { float4 positionCS : SV_POSITION; float4 uv : TEXCOORD0; float4 color : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
            Paso Vert(Entrada e)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(e); UNITY_TRANSFER_INSTANCE_ID(e, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 n = normalize(TransformObjectToWorldNormal(e.normalOS));
                float3 p = TransformObjectToWorld(e.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(p); o.uv = e.uv; o.color = e.color;
                return o;
            }
            half Frag(Paso i) : SV_Target
            {
                CandeCalar(i.positionCS, _Tinte.a);
                return i.positionCS.z;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ProfundidadNormales"
            Tags { "LightMode" = "DepthNormalsOnly" }
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "CandeMonitoComun.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
            struct Paso { float4 positionCS : SV_POSITION; float4 uv : TEXCOORD0; float4 color : TEXCOORD1; float3 normalWS : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
            Paso Vert(Entrada e)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(e); UNITY_TRANSFER_INSTANCE_ID(e, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 n = normalize(TransformObjectToWorldNormal(e.normalOS));
                float3 p = TransformObjectToWorld(e.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(p); o.uv = e.uv; o.color = e.color; o.normalWS = n;
                return o;
            }
            half4 Frag(Paso i, FRONT_FACE_TYPE cara : FRONT_FACE_SEMANTIC) : SV_Target
            {
                CandeCalar(i.positionCS, _Tinte.a);
                float3 n = normalize(i.normalWS);
                n *= IS_FRONT_VFACE(cara, 1.0, -1.0);
                return half4(PackNormalWSToTexture(half3(n)), 0.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}

// La disco por dentro (URP). Toda su luz se calcula en CandeHubComun.hlsl con lo que escribe SistemaHub: no usa las luces de URP ni la luna.
Shader "Cande/Hub"
{
    Properties
    {
        [NoScaleOffset] _Capas("Detalle", 2DArray) = "" {}
        [NoScaleOffset] _Atlas("Fotos y afiches", 2D) = "gray" {}
        _HubCabezal("Color del cabezal", Vector) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "CandeHubComun.hlsl"
        ENDHLSL

        Pass
        {
            Name "Disco"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            TEXTURE2D_ARRAY(_Capas);
            SAMPLER(sampler_Capas);
            TEXTURE2D(_Atlas);
            SAMPLER(sampler_Atlas);

            struct Paso
            {
                float4 positionCS : SV_POSITION;
                float3 pos : TEXCOORD0;
                float4 nor : TEXCOORD1;
                float4 col : TEXCOORD2;
                float4 uvx : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Paso Vert(EntradaHub v)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = TransformObjectToWorld(v.pos);
                o.positionCS = TransformWorldToHClip(o.pos);
                o.nor = float4(TransformObjectToWorldNormal(v.nor.xyz), v.nor.w);
                o.col = float4(HubLineal(v.col.rgb), v.col.a);
                o.uvx = v.uvx;
                return o;
            }

            half4 Frag(Paso i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 N = normalize(i.nor.xyz);
                float3 V = GetWorldSpaceNormalizeViewDir(i.pos);
                float3 p = i.pos - _HubOrigen.xyz;
                float capa = floor(i.uvx.z + 0.5);
                float ef = floor(i.uvx.w + 0.001);
                float fase = i.uvx.w - ef;
                float3 alb = i.col.rgb;
                float brillo;

                float2 uv = i.uvx.xy;
                bool foto = capa > 7.5;
                float2 uvf = uv;
                if (ef < 0.5 && i.col.a > 0.7) uvf.y += _HubTele.x;
                float4 det = SAMPLE_TEXTURE2D_ARRAY(_Capas, sampler_Capas, uv, min(capa, 7.0));
                float3 dib = SAMPLE_TEXTURE2D(_Atlas, sampler_Atlas, uvf).rgb;
                float2 g = float2(ddx(det.b), ddy(det.b));
                float3 px = ddx(i.pos);
                float3 py = ddy(i.pos);
                if (foto)
                {
                    if (ef > 7.5 && ef < 8.5)
                    {
                        float gris = dot(dib, float3(0.30, 0.55, 0.15));
                        dib = float3(gris, gris, gris) * 0.55 + 0.015;
                    }
                    alb *= dib;
                    brillo = 0.3;
                }
                else
                {
                    alb *= det.r * 2.0;
                    brillo = det.g;
                    N = normalize(N - (px * (g.x / max(length(px), 1e-6)) + py * (g.y / max(length(py), 1e-6))) * 0.35);
                }
                float3 c = CandeDisco(p, N, V, alb, brillo, i.nor.w, i.col.a, i.uvx, ef, fase);
                c = c * (1.0 + c * 0.10) / (1.0 + c * 0.42);
                return half4(c, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            Cull Back
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            struct Paso { float4 positionCS : SV_POSITION; UNITY_VERTEX_OUTPUT_STEREO };
            Paso Vert(EntradaHub v)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(v.pos);
                return o;
            }
            half Frag(Paso i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormalsOnly"
            Tags { "LightMode" = "DepthNormalsOnly" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"

            struct Paso { float4 positionCS : SV_POSITION; float3 nor : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            Paso Vert(EntradaHub v)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(v.pos);
                o.nor = TransformObjectToWorldNormal(v.nor.xyz);
                return o;
            }
            void Frag(Paso i, out half4 normal : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out uint capas : SV_Target1
            #endif
            )
            {
                normal = half4(PackNormalWSToTexture((half3)normalize(i.nor)), 0.0);
            #ifdef _WRITE_RENDERING_LAYERS
                capas = EncodeMeshRenderingLayer();
            #endif
            }
            ENDHLSL
        }
    }
    Fallback Off
}

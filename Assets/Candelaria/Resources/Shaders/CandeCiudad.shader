// Shader unico del pueblo (URP 17): color por vertice, detalle por capa de un arreglo de texturas, ventanas y letreros que se prenden de noche
// y pozos de luz leidos de un mapa visto desde arriba. Una sola muestra de detalle y una de luz por pixel.
// Vertice: POSITION float3, NORMAL snorm8x4, COLOR rgba8 (a = emision), TEXCOORD0 snorm16x4 (u, v, capa, zona + umbral o vaiven) dividido por 32.
Shader "Cande/Ciudad"
{
    Properties
    {
        [NoScaleOffset] _Detalle("Detalle", 2DArray) = "" {}
        _Color("Tinte", Color) = (1, 1, 1, 1)
        _NieblaMax("Niebla maxima", Range(0, 1)) = 1
        _Brillo("Fuerza de letreros y ventanas", Float) = 2.6
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "CandeLuz.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            float _NieblaMax;
            float _Brillo;
        CBUFFER_END

        // luz de cada zona electrica (0-15) y canal animado (16-31), de a cuatro por vector
        float4 _CandeZona[8];

        struct Entrada
        {
            float4 pos : POSITION;
            float3 nor : NORMAL;
            float4 col : COLOR;
            float4 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        // Lleva el vertice al mundo; las hojas (capa 15) se mecen un poco.
        float3 CandeMundo(Entrada v, float capa, float extra)
        {
            float3 p = TransformObjectToWorld(v.pos.xyz);
            if (capa > 14.5 && capa < 15.5)
            {
                float t = _CandeCiudad.z;
                p.x += sin(t * 1.3 + p.x * 0.35 + p.z * 0.22) * extra * 0.16;
                p.z += cos(t * 1.1 + p.z * 0.31 + p.x * 0.18) * extra * 0.13;
            }
            return p;
        }
        ENDHLSL

        Pass
        {
            Name "Ciudad"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Cull Back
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
            #pragma multi_compile_fragment _ _LIGHT_LAYERS
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D_ARRAY(_Detalle);
            SAMPLER(sampler_Detalle);
            float _CandeMojado;          // lo deja SistemaAtmosfera; 0 si no esta

            struct Paso
            {
                float4 positionCS : SV_POSITION;
                float3 pos : TEXCOORD0;
                float3 nor : TEXCOORD1;
                float4 col : TEXCOORD2;  // rgb lineal, a = emision ya multiplicada por la noche y la zona
                float3 uv : TEXCOORD3;   // xy + capa
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float3 ALineal(float3 c)
            {
            #ifdef UNITY_COLORSPACE_GAMMA
                return c;
            #else
                return c * (c * (c * 0.305306011 + 0.682171111) + 0.012522878);
            #endif
            }

            Paso Vert(Entrada v)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float4 uv = v.uv * 32.0;
                float capa = floor(uv.z + 0.5);
                o.pos = CandeMundo(v, capa, uv.w);
                o.positionCS = TransformWorldToHClip(o.pos);
                o.nor = TransformObjectToWorldNormal(v.nor);
                float luz = 0.0;
                if (v.col.a > 0.002)
                {
                    // parte entera de w = zona, decimal = desde que tan noche se prende
                    int zona = (int)clamp(floor(uv.w), 0.0, 31.0);
                    float umbral = frac(uv.w);
                    float prende = umbral < 0.97 ? smoothstep(umbral - 0.06, umbral + 0.06, _CandeCiudad.x) : 0.0;
                    luz = v.col.a * prende * _CandeZona[(uint)zona / 4u][(uint)zona % 4u];
                }
                o.col = float4(ALineal(v.col.rgb), luz);
                o.uv = float3(uv.xy, capa);
                if (capa > 12.5 && capa < 13.5) o.uv.xy += _CandeCiudad.z * float2(0.02, 0.05); // el agua corre
                return o;
            }

            half4 Frag(Paso i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float capa = floor(i.uv.z + 0.5);
                float4 d = SAMPLE_TEXTURE2D_ARRAY(_Detalle, sampler_Detalle, i.uv.xy, capa);
                bool vidrio = capa > 16.5 && capa < 17.5, agua = capa > 12.5 && capa < 13.5, hoja = capa > 14.5 && capa < 15.5;

                float3 N = normalize(i.nor);
                float3 V = GetWorldSpaceNormalizeViewDir(i.pos);
                float3 alb = lerp(float3(0.40, 0.375, 0.33), i.col.rgb, d.a) * d.rgb * 2.0 * _Color.rgb;
                if (vidrio) alb = float3(0.010, 0.016, 0.030) * (d.r * 2.2); // de dia los vidrios son azul noche aunque la luz sea calida

                // lluvia: el piso se oscurece y refleja
                float mojado = _CandeMojado * smoothstep(0.6, 0.9, N.y) * step(i.pos.y, 1.5) * (hoja ? 0.0 : 1.0);
                alb *= 1.0 - 0.42 * mojado;

                float2 pantalla = GetNormalizedScreenSpaceUV(i.positionCS);
                AmbientOcclusionFactor ao = GetScreenSpaceAmbientOcclusion(pantalla, false);

                Light sol = GetMainLight(TransformWorldToShadowCoord(i.pos, false, N), i.pos, half4(1, 1, 1, 1), true, false);
                float ndl = dot(N, sol.direction);
                ndl = hoja ? saturate(ndl) * 0.75 + 0.12 : saturate(ndl);
                float3 luz = SampleSH(N) * ao.indirectAmbientOcclusion;
                luz += sol.color * (ndl * sol.shadowAttenuation * sol.distanceAttenuation * ao.directAmbientOcclusion);
                float3 calle = CandeLuzCalle(i.pos, N) * ao.indirectAmbientOcclusion;
                luz += calle;

            #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0; // LIGHT_LOOP_BEGIN lee estos dos campos
                inputData.positionWS = i.pos;
                inputData.normalizedScreenSpaceUV = pantalla;
                uint mias = GetMeshRenderingLayer();
                uint cuantas = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cuantas)
                    Light l = GetAdditionalLight(lightIndex, i.pos, half4(1, 1, 1, 1), true);
                    if (IsMatchingLightLayer(l, mias))
                        luz += l.color * (saturate(dot(N, l.direction)) * l.distanceAttenuation * l.shadowAttenuation);
                LIGHT_LOOP_END
            #endif

                float3 c = alb * luz;
                float roce = 1.0 - saturate(dot(N, V));
                roce = roce * roce * roce;
                float3 cielo = unity_FogColor.rgb;
                if (vidrio) c = lerp(c, cielo, 0.05 + 0.55 * roce);
                if (agua) c = lerp(c, cielo, 0.15 + 0.60 * roce) + calle * 0.05;
                c = lerp(c, cielo * 0.8 + calle * 0.35, mojado * (0.10 + 0.55 * roce));
                c += i.col.rgb * (i.col.a * _Brillo * lerp(1.0, d.r * 2.0, 0.5));

                float3 conNiebla = BlendDistanceFog(c, i.positionCS);
                return half4(lerp(c, conNiebla, _NieblaMax), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            Cull Back
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            float4 Vert(Entrada v) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(v);
                float3 p = CandeMundo(v, floor(v.uv.z * 32.0 + 0.5), v.uv.w * 32.0);
                float3 n = TransformObjectToWorldNormal(v.nor);
            #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 l = normalize(_LightPosition - p);
            #else
                float3 l = _LightDirection;
            #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, l)));
            }
            half4 Frag() : SV_Target { return half4(0, 0, 0, 0); }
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
            Paso Vert(Entrada v)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformWorldToHClip(CandeMundo(v, floor(v.uv.z * 32.0 + 0.5), v.uv.w * 32.0));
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
            Paso Vert(Entrada v)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformWorldToHClip(CandeMundo(v, floor(v.uv.z * 32.0 + 0.5), v.uv.w * 32.0));
                o.nor = TransformObjectToWorldNormal(v.nor);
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

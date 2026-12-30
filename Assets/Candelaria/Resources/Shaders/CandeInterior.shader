// Interiores de las paradas (URP 17). La luz viene cocinada (mapa de luz para los paños, por vertice para lo demas) en dos circuitos,
// y encima se suman las linternas y fogonazos de verdad, la sombra redonda de cada cuerpo, el reflejo de las lamparas en el piso y lo que emite.
// No usa la luz direccional ni el ambiente: aqui adentro no hay luna.
Shader "Cande/Interior"
{
    Properties
    {
        [NoScaleOffset] _Detalle("Detalle", 2DArray) = "" {}
        [NoScaleOffset] _Laminas("Laminas", 2DArray) = "" {}
        [NoScaleOffset] _MapaLuz("Mapa de luz", 2D) = "black" {}
        _Origen("Origen", Vector) = (0, 0, 0, 3)
        _Tinte("Tinte", Vector) = (1, 1, 1, 1)
        _ColorB("Segundo circuito", Vector) = (1, 1, 1, 1)
        _Mojado("Trapeado", Vector) = (1, 1, -1, -1)
        _Brillos("Brillos", Vector) = (2.4, 1.5, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "IgnoreProjector" = "True" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "CandeInteriorComun.hlsl"
        ENDHLSL

        Pass
        {
            Name "Interior"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D_ARRAY(_Detalle);
            SAMPLER(sampler_Detalle);
            TEXTURE2D_ARRAY(_Laminas);
            SAMPLER(sampler_Laminas);
            TEXTURE2D(_MapaLuz);
            SAMPLER(sampler_MapaLuz);
            float4 _Paneles[16];      // lamparas del cielo que se reflejan: centro x, z y medio ancho, medio fondo (metros del local)
            float4 _PanelesColor[16];

            struct Paso
            {
                float4 positionCS : SV_POSITION;
                float3 pos : TEXCOORD0;
                float3 nor : TEXCOORD1;
                float4 col : TEXCOORD2;
                float3 uv : TEXCOORD3;
                float4 luz : TEXCOORD4;
                float4 ex : TEXCOORD5;    // xy = mapa de luz, z = efecto, w = fase
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Paso Vert(Entrada v)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 p = v.pos, n = v.nor.xyz;
                InteriorMover(p, n, v.uvx.w, v.eje);
                o.pos = TransformObjectToWorld(p);
                o.positionCS = TransformWorldToHClip(o.pos);
                o.nor = TransformObjectToWorldNormal(n);
                o.col = float4(InteriorLineal(v.col.rgb), v.col.a);
                o.uv = v.uvx.xyz;
                o.luz = v.luz;
                o.ex = float4(v.uvl, floor(v.uvx.w + 0.0001), frac(v.uvx.w + 0.0001));
                return o;
            }

            half4 Frag(Paso i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float capa = floor(i.uv.z + 0.5), t = _InteriorTiempo.x;
                float3 N = normalize(i.nor);
                float3 V = GetWorldSpaceNormalizeViewDir(i.pos);
                float3 pl = i.pos - _Origen.xyz;

                float4 det = SAMPLE_TEXTURE2D_ARRAY(_Detalle, sampler_Detalle, i.uv.xy, min(capa, 31.0));
                float4 lam = SAMPLE_TEXTURE2D_ARRAY(_Laminas, sampler_Laminas, i.uv.xy, max(capa - 32.0, 0.0));
                bool dibujo = capa > 31.5;
                float3 alb = i.col.rgb * (dibujo ? lam.rgb : det.rgb * 2.0);
                float brillo = dibujo ? 0.08 : det.a;

                float4 l = SAMPLE_TEXTURE2D(_MapaLuz, sampler_MapaLuz, i.ex.xy);
                l = l * l * 4.0 + i.luz * i.luz * 4.0;
                float3 luz = l.rgb * _InteriorLuces.x + _ColorB.rgb * (l.a * _InteriorLuces.y);

                // cada cuerpo deja su mancha en el piso y en las mesas
                float som = 1.0;
                if (N.y > 0.35)
                {
                    for (int k = 0; k < 16; k++)
                    {
                        float3 d = _InteriorCuerpos[k].xyz - i.pos;
                        float r = _InteriorCuerpos[k].w, a = d.y + 0.08;
                        if (r <= 0.0 || a < -0.3 || a > 1.6) continue;
                        float rr = r * (1.0 + max(a, 0.0) * 0.9), q = dot(d.xz, d.xz) / (rr * rr);
                        som *= 1.0 - 0.62 * exp(-q * 1.6) * (1.0 - smoothstep(0.0, 1.6, a));
                    }
                }
                luz *= som;

                // piso recien trapeado
                float moj = 0.0;
                if (N.y > 0.9 && pl.y < 0.02 && _Mojado.z > _Mojado.x)
                {
                    float2 b = smoothstep(float2(0, 0), float2(0.6, 0.6), pl.xz - _Mojado.xy) * smoothstep(float2(0, 0), float2(0.6, 0.6), _Mojado.zw - pl.xz);
                    float w = sin(pl.x * 2.1 + sin(pl.z * 1.7) * 1.3) * sin(pl.z * 1.9 + sin(pl.x * 1.3)) + 0.55;
                    moj = b.x * b.y * smoothstep(-0.1, 0.35, w);
                }
                alb *= 1.0 - 0.22 * moj;
                brillo = lerp(brillo, 1.0, moj);

                float2 pantalla = GetNormalizedScreenSpaceUV(i.positionCS);
                AmbientOcclusionFactor ao = GetScreenSpaceAmbientOcclusion(pantalla, false);
                float3 suma = luz * _Tinte.rgb * ao.indirectAmbientOcclusion;

            #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0; // LIGHT_LOOP_BEGIN lee estos dos campos
                inputData.positionWS = i.pos;
                inputData.normalizedScreenSpaceUV = pantalla;
                uint cuantas = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(cuantas)
                    Light x = GetAdditionalLight(lightIndex, i.pos, half4(1, 1, 1, 1), true);
                    suma += x.color * (saturate(dot(N, x.direction)) * x.distanceAttenuation * x.shadowAttenuation);
                LIGHT_LOOP_END
            #endif
                float3 c = alb * suma;

                // lamparas reflejadas en lo brillante
                float roce = 1.0 - saturate(dot(N, V));
                roce *= roce;
                roce *= roce;
                if (brillo > 0.25)
                {
                    float3 R = reflect(-V, N);
                    if (R.y > 0.05)
                    {
                        float dist = (_Origen.w - pl.y) / R.y;
                        float2 q = pl.xz + R.xz * dist;
                        float borde = lerp(0.55, 0.12, brillo) + 0.06 * dist * (1.0 - moj * 0.5);
                        float3 re = float3(0, 0, 0);
                        for (int m = 0; m < 16; m++)
                        {
                            float2 e = abs(q - _Paneles[m].xy) - _Paneles[m].zw;
                            float2 s = float2(1, 1) - smoothstep(float2(-borde, -borde), float2(borde, borde), e);
                            re += _PanelesColor[m].rgb * (s.x * s.y);
                        }
                        c += re * (som * _InteriorLuces.x * (0.05 + 0.95 * roce) * brillo * brillo * _Brillos.y);
                    }
                    c += luz * (brillo * roce * 0.10);
                }

                if (i.col.a > 0.01)
                {
                    float ef = i.ex.z, fa = i.ex.w, k2 = 1.0, prende = _InteriorLuces.x;
                    float3 tono = float3(1, 1, 1);
                    if (ef > 0.5 && ef < 1.5) k2 = step(0.10, frac(sin(floor(t * 14.0 + fa * 50.0)) * 43758.5)) * (0.75 + 0.25 * step(0.3, frac(t * 0.21 + fa)));
                    else if (ef < 2.5 && ef > 1.5) k2 = 0.95 + 0.05 * sin(t * 2.1 + fa * 20.0) + 0.05 * sin(i.uv.y * 900.0 + t * 9.0);
                    else if (ef < 3.5 && ef > 2.5) { k2 = 0.9 + 0.1 * sin(t * 2.4 + fa * 6.2831853); prende = _InteriorLuces.z; }
                    else if (ef < 4.5 && ef > 3.5) { k2 = 0.35 + 0.65 * step(0.5, frac(t * 0.8 + fa)); prende = _InteriorLuces.z; }
                    else if (ef < 8.5 && ef > 7.5) { tono = _ColorB.rgb; prende = _InteriorLuces.y; }
                    c += alb * tono * (i.col.a * k2 * prende * _Brillos.x);
                }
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
            Paso Vert(Entrada v)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 p = v.pos, n = v.nor.xyz;
                InteriorMover(p, n, v.uvx.w, v.eje);
                o.positionCS = TransformObjectToHClip(p);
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
                float3 p = v.pos, n = v.nor.xyz;
                InteriorMover(p, n, v.uvx.w, v.eje);
                o.positionCS = TransformObjectToHClip(p);
                o.nor = TransformObjectToWorldNormal(n);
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

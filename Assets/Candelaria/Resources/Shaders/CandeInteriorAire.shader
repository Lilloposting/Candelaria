// Lo transparente de los interiores y de las fachadas de las paradas: vidrios, haces de lampara, resplandores y vapor. Sin texturas.
// La forma viaja en TEXCOORD0.z: 0 vidrio, 1 haz, 2 resplandor (mira a la camara), 3 humo (bocanadas que suben).
Shader "Cande/InteriorAire"
{
    Properties
    {
        _Origen("Origen", Vector) = (0, 0, 0, 3)
        _Tinte("Tinte", Vector) = (1, 1, 1, 1)
        _ColorB("Segundo circuito", Vector) = (1, 1, 1, 1)
        _Mojado("Trapeado", Vector) = (1, 1, -1, -1)
        _Brillos("Brillos", Vector) = (2.4, 1.5, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Aire"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Cull Off
            ZWrite Off
            Blend One OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "CandeInteriorComun.hlsl"

            struct Paso
            {
                float4 positionCS : SV_POSITION;
                float3 pos : TEXCOORD0;
                float3 nor : TEXCOORD1;
                float4 col : TEXCOORD2;
                float3 uv : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Paso Vert(Entrada v)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float t = _InteriorTiempo.x, vida = 1.0;
                float3 w = TransformObjectToWorld(v.pos);
                if (v.uvx.z > 1.5)
                {
                    float3 c = TransformObjectToWorld(v.eje.xyz);
                    float2 s = v.pos.xy;
                    if (v.uvx.z > 2.5)
                    {
                        float f = frac(t * 0.28 + v.eje.w);
                        c.y += f * abs(s.y);
                        c += float3(sin(v.eje.w * 31.0 + t * 0.7), 0.0, cos(v.eje.w * 17.0 + t * 0.5)) * (abs(s.x) * 0.35 * f);
                        vida = smoothstep(0.0, 0.18, f) * (1.0 - smoothstep(0.45, 1.0, f));
                        s = float2(s.x, sign(s.y) * abs(s.x)) * lerp(0.35, 1.15, f);
                    }
                    float3 a = normalize(GetCameraPositionWS() - c);
                    float3 d = normalize(cross(float3(0, 1, 0), a) + float3(1e-5, 0, 0)), u = cross(a, d);
                    w = c + d * s.x + u * s.y;
                }
                o.pos = w;
                o.positionCS = TransformWorldToHClip(w);
                o.nor = TransformObjectToWorldNormal(v.nor.xyz);
                float ef = floor(v.uvx.w + 0.0001);
                float3 rgb = InteriorLineal(v.col.rgb) * (ef > 7.5 && ef < 8.5 ? _ColorB.rgb * _InteriorLuces.y : float3(1, 1, 1));
                o.col = float4(rgb, v.col.a * vida);
                o.uv = v.uvx.xyz;
                return o;
            }

            half4 Frag(Paso i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float forma = floor(i.uv.z + 0.5);
                float3 V = GetWorldSpaceNormalizeViewDir(i.pos);
                if (forma < 0.5)
                {
                    float f = 1.0 - abs(dot(normalize(i.nor), V));
                    f = f * f * f;
                    float raya = smoothstep(0.0, 0.02, sin((i.pos.x + i.pos.z) * 1.7 + i.pos.y * 1.4) - 0.86) * 0.6;
                    float al = i.col.a * (0.35 + raya) + f * 0.35;
                    return half4(i.col.rgb * (al * _InteriorLuces.x * 0.8), al * 0.5);
                }
                if (forma < 1.5)
                {
                    float f = abs(dot(normalize(i.nor), normalize(float3(V.x, 0.0001, V.z))));
                    return half4(i.col.rgb * (i.col.a * i.uv.y * i.uv.y * f * f * _InteriorLuces.x), 0.0);
                }
                float d = saturate(1.0 - length(i.uv.xy * 2.0 - 1.0));
                if (forma < 2.5) return half4(i.col.rgb * (i.col.a * d * d * _InteriorLuces.z), 0.0);
                float al = i.col.a * pow(d, 1.3);
                return half4(i.col.rgb * (al * (0.35 + 0.65 * _InteriorLuces.x)), al);
            }
            ENDHLSL
        }
    }
    Fallback Off
}

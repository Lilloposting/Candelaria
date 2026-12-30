// Los conos de luz de los cabezales: suman, no tapan. uv: u alrededor, v a lo largo.
Shader "Cande/HubHaz"
{
    Properties
    {
        _HubCabezal("Color del cabezal", Vector) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Haz"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Cull Off
            ZWrite Off
            Blend One One

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "CandeHubComun.hlsl"

            struct Paso
            {
                float4 positionCS : SV_POSITION;
                float3 pos : TEXCOORD0;
                float3 nor : TEXCOORD1;
                float2 uv : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Paso Vert(EntradaHub v)
            {
                Paso o = (Paso)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = TransformObjectToWorld(v.pos);
                o.positionCS = TransformWorldToHClip(o.pos);
                o.nor = TransformObjectToWorldNormal(v.nor.xyz);
                o.uv = v.uvx.xy;
                return o;
            }

            half4 Frag(Paso i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 V = GetWorldSpaceNormalizeViewDir(i.pos);
                float f = pow(abs(dot(normalize(i.nor), V)), 1.6);
                float k = saturate(i.uv.y);
                float cerca = saturate((length(GetCameraPositionWS() - i.pos) - 0.4) * 0.7);
                float a = f * pow(1.0 - k, 1.5) * 0.22 * (0.75 + 0.25 * sin(i.uv.x * 25.132741 + _HubTiempo * 0.7 + k * 6.0)) * cerca;
                return half4(_HubCabezal.rgb * a, 0.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}

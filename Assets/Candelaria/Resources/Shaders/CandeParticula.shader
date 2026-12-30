Shader "Cande/Particula"
{
    // Partículas, lluvia y halos: un solo material. uv.xy = casilla del atlas, uv.z = brillo, uv.w = cuánto suma (0 tapa, 1 solo agrega luz; con 2 de más no se difumina contra el suelo).
    Properties { [NoScaleOffset] _Atlas ("Atlas", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue" = "Transparent+20" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Particula"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off ZTest LEqual Cull Off Offset -1, -1
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE2D(_Atlas); SAMPLER(sampler_Atlas);
            float4 _CandeNeblina;   // rgb lineal, a = densidad
            float _CandeSuave;      // 1 si la cámara entrega profundidad

            struct Attributes { float4 positionOS : POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; float niebla : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };

            //@puro
            float3 ALineal(float3 c) { return c * (c * (c * 0.305306011 + 0.682171111) + 0.012522878); }
            float Claridad(float w, float densidad) { float x = w * densidad; return exp(-x * x); }
            float4 Pintar(float4 tex, float4 color, float brillo, float suma, float claro)
            {
                float a = tex.a * color.a; float3 c = lerp(_CandeNeblina.rgb, color.rgb * tex.rgb * brillo, claro); c = lerp(c, color.rgb * tex.rgb * (brillo * claro), suma); return float4(c * a, a * (1.0 - suma));
            }
            //@fin

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz); o.color = float4(ALineal(v.color.rgb), v.color.a); o.uv = v.uv; o.niebla = Claridad(o.positionCS.w, _CandeNeblina.a); return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); float duro = step(1.5, i.uv.w), suave = 1.0; float4 color = i.color;
                if (_CandeSuave > 0.5) { float fondo = LinearEyeDepth(SampleSceneDepth(GetNormalizedScreenSpaceUV(i.positionCS)), _ZBufferParams); suave = max(duro, saturate((fondo - i.positionCS.w) * lerp(3.2, 0.9, saturate(i.uv.w)))); }
                color.a *= suave; return half4(Pintar(SAMPLE_TEXTURE2D(_Atlas, sampler_Atlas, i.uv.xy), color, i.uv.z, i.uv.w - 2.0 * duro, i.niebla));
            }
            ENDHLSL
        }
    }
    Fallback Off
}

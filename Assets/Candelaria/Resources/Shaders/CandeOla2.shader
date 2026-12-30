Shader "Cande/Ola2"
{
    // Columnas de luz de los puntos del mapa, luz que sale por la puerta de la disco, hojas de la puerta y charco. Sin textura: todo va en el color del vértice.
    // _Suma: 1 solo agrega luz, 0 tapa. _Sol: 0 se ve igual de noche (neón), 1 recibe la luz fija de la escena.
    Properties
    {
        _Suma ("Suma", Range(0, 1)) = 1
        _Sol ("Recibe luz", Range(0, 1)) = 0
        _Brillo ("Brillo", Float) = 1
        _Tinte ("Tinte", Color) = (1, 1, 1, 1)
        [Enum(UnityEngine.Rendering.BlendMode)] _Destino ("Mezcla destino", Float) = 10
        [Enum(Off, 0, On, 1)] _Profundo ("Escribe profundidad", Float) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _Prueba ("Prueba de profundidad", Float) = 4
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Ola2"
            Tags { "LightMode" = "UniversalForward" }
            Blend One [_Destino]
            ZWrite [_Profundo] ZTest [_Prueba] Cull Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Tinte; float _Suma, _Sol, _Brillo, _Destino, _Profundo, _Prueba;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float4 color : COLOR; float luz : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };

            float3 ALineal(float3 c) { return c * (c * (c * 0.305306011 + 0.682171111) + 0.012522878); }

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz); o.color = float4(ALineal(v.color.rgb), v.color.a);
                float3 n = TransformObjectToWorldNormal(v.normalOS); o.luz = lerp(1.0, 0.35 + 0.65 * saturate(dot(n, normalize(float3(0.3, 0.8, -0.4))) * 0.5 + 0.5), _Sol); return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float a = i.color.a * _Tinte.a; return half4(i.color.rgb * _Tinte.rgb * (_Brillo * i.luz * a), a * (1.0 - _Suma));
            }
            ENDHLSL
        }
    }
    Fallback Off
}

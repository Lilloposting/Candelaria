// Cosas del escenario de los minijuegos: color por vértice, luz suave propia y brillo por vértice (uv.x). No usa las luces de Unity: el escenario deja las suyas en variables globales,
// así se ve igual en cualquier calidad y no le cambia nada al pueblo. Con _De, _A y _Escribe el mismo shader sirve para lo transparente.
Shader "Candelaria/Mini"
{
    Properties
    {
        _Tinte ("Tinte", Color) = (1, 1, 1, 1)
        _Prende ("Brillo de más", Float) = 0
        [HideInInspector] _De ("De", Float) = 1
        [HideInInspector] _A ("A", Float) = 0
        [HideInInspector] _Escribe ("Escribe profundidad", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Mini"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Blend [_De] [_A]
            ZWrite [_Escribe]
            Cull Back
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tinte; float _Prende, _De, _A, _Escribe;
            CBUFFER_END
            float4 _MiniSol, _MiniSolColor, _MiniCielo, _MiniSuelo, _MiniLuzPos[4], _MiniLuzColor[4];
            struct Entrada { float4 positionOS : POSITION; float3 normalOS : NORMAL; half4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Paso { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; float3 normalWS : TEXCOORD1; half4 color : TEXCOORD2; half brillo : TEXCOORD3; };
            Paso Vert(Entrada e)
            {
                Paso o; float3 p = TransformObjectToWorld(e.positionOS.xyz); o.positionWS = p; o.normalWS = TransformObjectToWorldNormal(e.normalOS); o.positionCS = TransformWorldToHClip(p);
                half3 c = e.color.rgb * _Tinte.rgb; o.color = half4(c * (c * (c * 0.305306011 + 0.682171111) + 0.012522878), e.color.a * _Tinte.a); o.brillo = e.uv.x + _Prende; return o;
            }
            half4 Frag(Paso i) : SV_Target
            {
                float3 n = normalize(i.normalWS), v = normalize(GetCameraPositionWS() - i.positionWS); half3 a = i.color.rgb;
                half3 luz = lerp(_MiniSuelo.rgb, _MiniCielo.rgb, n.y * 0.5 + 0.5) + _MiniSolColor.rgb * saturate((dot(n, _MiniSol.xyz) + 0.25) / 1.25);
                [unroll] for (int k = 0; k < 4; k++) { float3 d = _MiniLuzPos[k].xyz - i.positionWS; float l = length(d), q = saturate(1.0 - l * _MiniLuzPos[k].w); luz += _MiniLuzColor[k].rgb * (q * q * saturate((dot(n, d / max(l, 0.001)) + 0.3) / 1.3)); }
                half f = 1.0 - saturate(dot(n, v)); luz += _MiniCielo.rgb * (f * f * f * 0.8);
                half3 c = a * luz * saturate(1.0 - i.brillo * 0.8) + a * i.brillo; return half4(min(c, 1.0), i.color.a);
            }
            ENDHLSL
        }
    }
}

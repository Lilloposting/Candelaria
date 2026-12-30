// La luz que entra por la ventana de la maqueta: haz y polvo. Solo suma. La forma la recorta AmaHaz con el dibujo de la ventana.
Shader "Cande/AmanecerHaz"
{
    Properties { }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Pass
        {
            Name "Haz"
            Tags { "LightMode" = "UniversalForwardOnly" }
            Cull Off ZWrite Off Blend One One
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "CandeAmanecer.hlsl"
            float4 _AmaBase;
            struct Entrada { float3 pos : POSITION; float4 col : COLOR; float4 mat : TEXCOORD0; };
            struct Paso { float4 positionCS : SV_POSITION; float3 p : TEXCOORD0; float4 col : TEXCOORD1; nointerpolation float mat : TEXCOORD2; };
            float3 AmaLineal(float3 x) { return x * (x * (x * 0.305306011 + 0.682171111) + 0.012522878); }
            Paso Vert(Entrada v)
            {
                Paso o = (Paso)0;
                float3 w = TransformObjectToWorld(v.pos);
                o.positionCS = TransformWorldToHClip(w); o.p = w - _AmaBase.xyz; o.col = float4(AmaLineal(v.col.rgb), v.col.a); o.mat = floor(v.mat.x * 255.0 + 0.5);
                return o;
            }
            half4 Frag(Paso i) : SV_Target
            {
                float3 v = normalize(GetCameraPositionWS() - _AmaBase.xyz - i.p);
                float3 c = AmaHaz(i.p, v, i.col, i.mat, AmaAzar(float3(i.positionCS.xy, 1.0)));
                #ifdef UNITY_COLORSPACE_GAMMA
                c = LinearToSRGB(c);
                #endif
                return half4(c, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}

// Maquetas del amanecer: todo lo solido, incluido el pelo por capas. No usa luces, sombras ni niebla de la escena: la luz viene calculada en
// CandeAmanecer.hlsl y horneada en los vertices, asi que se ve igual con cualquier configuracion de URP.
Shader "Cande/Amanecer"
{
    Properties { }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        Cull Back

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "CandeAmanecer.hlsl"
        float4 _AmaBase;    // donde esta parada la maqueta en el mundo

        struct Entrada { float3 pos : POSITION; float4 nor : NORMAL; float4 col : COLOR; float4 mat : TEXCOORD0; };
        struct Paso
        {
            float4 positionCS : SV_POSITION;
            float3 p : TEXCOORD0;                       // en metros de la maqueta
            float3 b : TEXCOORD1;                       // en su propio marco: el pelo no nada al respirar
            float3 n : TEXCOORD2;
            float4 col : TEXCOORD3;
            float3 aoSolCapa : TEXCOORD4;
            nointerpolation float mat : TEXCOORD5;
        };
        float3 AmaLineal(float3 x) { return x * (x * (x * 0.305306011 + 0.682171111) + 0.012522878); }
        Paso Vert(Entrada v)
        {
            Paso o = (Paso)0;
            float capa = v.mat.z;
            float3 n = normalize(mul((float3x3)GetObjectToWorldMatrix(), v.nor.xyz));
            float3 w = TransformObjectToWorld(v.pos) + n * (capa * 0.024) - float3(0.0, capa * capa * 0.010, 0.0);
            o.positionCS = TransformWorldToHClip(w);
            o.p = w - _AmaBase.xyz; o.b = v.pos; o.n = n;
            o.col = float4(AmaLineal(v.col.rgb), v.col.a);
            o.aoSolCapa = float3(max(v.nor.w, 0.0), v.mat.y, capa);
            o.mat = floor(v.mat.x * 255.0 + 0.5);
            return o;
        }
        void AmaRecorta(Paso i) { if (i.mat > 0.5 && i.mat < 1.5) clip(AmaPelo(i.b, i.aoSolCapa.z)); }
        ENDHLSL

        Pass
        {
            Name "Maqueta"
            Tags { "LightMode" = "UniversalForwardOnly" }
            ZWrite On
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(Paso i) : SV_Target
            {
                AmaRecorta(i);
                float3 v = normalize(GetCameraPositionWS() - _AmaBase.xyz - i.p);
                float3 c = AmaColor(i.p, normalize(i.n), v, i.col, i.aoSolCapa.x, i.aoSolCapa.y, i.mat, i.aoSolCapa.z);
                if (i.mat < 14.5 || i.mat > 15.5) c = AmaTono(c);
                #ifdef UNITY_COLORSPACE_GAMMA
                c = LinearToSRGB(c);
                #endif
                return half4(c, 1.0);
            }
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
            half Frag(Paso i) : SV_Target { AmaRecorta(i); return i.positionCS.z; }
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
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
            half4 Frag(Paso i) : SV_Target { AmaRecorta(i); return half4(PackNormalWSToTexture(half3(normalize(i.n))), 0.0); }
            ENDHLSL
        }
    }
    Fallback Off
}

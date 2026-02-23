Shader "Custom/UIBlurURP"
{
    Properties
    {
        // Esta es la línea que falta para que el Canvas no se queje
        [HideInInspector] _MainTex ("Texture", 2D) = "white" {}
        
        _Size ("Blur Size", Range(0, 10)) = 2.0
        _Color ("Main Color", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        
        // El GrabPass no siempre es estable en URP, 
        // pero para UI en Unity 6 usaremos la textura de la cámara
        
        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 screenPos : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            // Declaramos _MainTex aunque no la usemos para el blur
            sampler2D _MainTex;
            sampler2D _CameraOpaqueTexture; 
            float _Size;
            float4 _Color;

            Varyings vert (Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.screenPos = ComputeScreenPos(output.positionCS);
                output.uv = input.uv;
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                // Calculamos las coordenadas de pantalla para el blur
                float2 screenUV = input.screenPos.xy / input.screenPos.w;
                
                float4 col = float4(0,0,0,0);
                float dist = _Size * 0.001;

                // Muestreo de la textura de fondo de la cámara (URP)
                col += tex2D(_CameraOpaqueTexture, screenUV + float2(-dist, -dist));
                col += tex2D(_CameraOpaqueTexture, screenUV + float2(dist, -dist));
                col += tex2D(_CameraOpaqueTexture, screenUV + float2(-dist, dist));
                col += tex2D(_CameraOpaqueTexture, screenUV + float2(dist, dist));
                col += tex2D(_CameraOpaqueTexture, screenUV);
                
                // Multiplicamos por el color del componente Image (tint)
                return (col / 5.0) * _Color;
            }
            ENDHLSL
        }
    }
}
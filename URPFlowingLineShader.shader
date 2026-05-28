// URP Shader for Flowing Line Effect
// 适用于 Universal Render Pipeline

Shader "Universal Render Pipeline/FlowingLine"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _FlowColor ("Flow Color", Color) = (0, 1, 1, 1)
        _FlowSpeed ("Flow Speed", Float) = 1.0
        _FlowWidth ("Flow Width", Range(0, 1)) = 0.2
        _FlowIntensity ("Flow Intensity", Range(0, 1)) = 1.0
        [NoScaleOffset] _MainTex ("Noise Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        LOD 100

        Pass
        {
            Name "FlowingLine"
            Tags { "LightMode"="UniversalForward" }
            
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float flowUV : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _FlowColor;
                float _FlowSpeed;
                float _FlowWidth;
                float _FlowIntensity;
            CBUFFER_END

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            Varyings vert(Attributes input)
            {
                Varyings output;
                
                VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = vertexInput.positionCS;
                output.uv = input.uv;
                output.color = input.color;
                
                // 使用 UV 的 x 分量作为流动的基础，加上时间实现流动效果
                output.flowUV = input.uv.x + _Time.y * _FlowSpeed;
                
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // 采样噪声纹理
                half4 noise = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, float2(input.flowUV, 0.5));
                
                // 创建流动效果 - 使用正弦波模拟流动
                float flow = sin(input.flowUV * UNITY_PI * 2) * 0.5 + 0.5;
                flow = smoothstep(0.5 - _FlowWidth * 0.5, 0.5 + _FlowWidth * 0.5, flow);
                
                // 混合基础颜色和流动颜色
                half4 finalColor = lerp(_BaseColor, _FlowColor, flow * _FlowIntensity);
                finalColor *= input.color;
                
                // 应用噪声增加细节
                finalColor.rgb += noise.r * 0.1;
                
                return finalColor;
            }
            ENDHLSL
        }
    }
    
    FallBack "Universal Render Pipeline/Lit"
}

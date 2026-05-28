// Unity Built-in Render Pipeline Shader for Flowing Line Effect
// 如需 URP 版本，请使用下方的 URP 着色器

Shader "Custom/FlowingLine"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _FlowColor ("Flow Color", Color) = (0, 1, 1, 1)
        _FlowSpeed ("Flow Speed", Float) = 1.0
        _FlowWidth ("Flow Width", Range(0, 1)) = 0.2
        _FlowIntensity ("Flow Intensity", Range(0, 1)) = 1.0
        _LineWidth ("Line Width", Range(0.001, 1)) = 0.02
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

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float flowUV : TEXCOORD1;
            };

            fixed4 _BaseColor;
            fixed4 _FlowColor;
            float _FlowSpeed;
            float _FlowWidth;
            float _FlowIntensity;
            float _LineWidth;
            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                
                // 使用 UV 的 x 分量作为流动的基础
                o.flowUV = v.uv.x + _Time.y * _FlowSpeed;
                
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 采样噪声纹理
                fixed4 noise = tex2D(_MainTex, float2(i.flowUV, 0.5));
                
                // 创建流动效果
                float flow = sin(i.flowUV * 3.14159 * 2) * 0.5 + 0.5;
                flow = smoothstep(0.5 - _FlowWidth * 0.5, 0.5 + _FlowWidth * 0.5, flow);
                
                // 混合基础颜色和流动颜色
                fixed4 finalColor = lerp(_BaseColor, _FlowColor, flow * _FlowIntensity);
                finalColor *= i.color;
                
                // 应用噪声增加细节
                finalColor.rgb += noise.r * 0.1;
                
                return finalColor;
            }
            ENDCG
        }
    }
    
    FallBack "Diffuse"
}

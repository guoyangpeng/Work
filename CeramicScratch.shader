Shader "Custom/CeramicScratch"
{
    Properties
    {
        _MainTex ("陶瓷纹理 (Texture)", 2D) = "white" {}
        _MaskTex ("遮罩纹理 (Mask)", 2D) = "white" {}
        _OverlayColor ("覆盖层颜色", Color) = (0.8, 0.8, 0.8, 1)
        _OverlayAlpha ("覆盖层透明度", Range(0, 1)) = 1
        _Glossiness ("光滑度", Range(0,1)) = 0.5
        _Metallic ("金属度", Range(0,1)) = 0.0
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        
        #pragma target 3.0
        
        sampler2D _MainTex;
        sampler2D _MaskTex;
        fixed4 _OverlayColor;
        half _OverlayAlpha;
        half _Glossiness;
        half _Metallic;
        
        struct Input
        {
            float2 uv_MainTex;
            float2 uv_MaskTex;
        };
        
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // 采样陶瓷纹理
            fixed4 ceramicColor = tex2D(_MainTex, IN.uv_MainTex);
            
            // 采样遮罩纹理（获取绘制程度）
            fixed4 maskColor = tex2D(_MaskTex, IN.uv_MaskTex);
            
            // 计算最终Alpha值（遮罩Alpha * 覆盖层Alpha）
            fixed overlayAlpha = maskColor.a * _OverlayAlpha;
            
            // 混合颜色：未绘制区域显示覆盖层颜色，已绘制区域显示陶瓷纹理
            fixed3 finalColor = lerp(ceramicColor.rgb, _OverlayColor.rgb, overlayAlpha);
            
            o.Albedo = finalColor;
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    
    FallBack "Diffuse"
}

Shader "shader2D/HighlightOutline"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _lineWidth("lineWidth", Range(0,10)) = 1
        _lineColor("lineColor", Color) = (1,1,1,1)
        
        // 均匀高亮属性
        _HighlightColor("Highlight Color", Color) = (1,1,0,0.5)
        _HighlightIntensity("Highlight Intensity", Range(0, 5)) = 1
        _HighlightActive("Highlight Active", Range(0,1)) = 0
    }
    
    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
        }
        
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct VertexInput
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct VertexOutput
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _lineWidth;
            float4 _lineColor;
            
            // 均匀高亮属性
            float4 _HighlightColor;
            float _HighlightIntensity;
            float _HighlightActive;

            VertexOutput vert(VertexInput v)
            {
                VertexOutput o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(VertexOutput i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                float originalAlpha = col.a; // 保存原始透明度
                
                // 采样周围4个点
                float2 up_uv = i.uv + float2(0,1) * _lineWidth * _MainTex_TexelSize.xy;
                float2 down_uv = i.uv + float2(0,-1) * _lineWidth * _MainTex_TexelSize.xy;
                float2 left_uv = i.uv + float2(-1,0) * _lineWidth * _MainTex_TexelSize.xy;
                float2 right_uv = i.uv + float2(1,0) * _lineWidth * _MainTex_TexelSize.xy;

                // 计算边缘检测
                float w = tex2D(_MainTex, up_uv).a * 
                          tex2D(_MainTex, down_uv).a * 
                          tex2D(_MainTex, left_uv).a * 
                          tex2D(_MainTex, right_uv).a;
                
                // 描边处理
                col.rgb = lerp(_lineColor, col.rgb, w);
                
                // ========== 均匀高亮处理 ==========
                if (_HighlightActive > 0.5 && originalAlpha > 0.01)
                {
                    // 计算高亮强度
                    float highlightFactor = _HighlightIntensity * _HighlightColor.a;
                    
                    // 混合高亮颜色（整体均匀应用）
                    col.rgb = lerp(col.rgb, _HighlightColor.rgb, highlightFactor);
                    
                    // 增加发光效果（整体增强）
                    col.rgb += _HighlightColor.rgb * highlightFactor * 0.5;
                    
                    // 保持原始透明度
                    col.a = originalAlpha;
                }
                
                return col;
            }
            ENDCG
        }
    }
}
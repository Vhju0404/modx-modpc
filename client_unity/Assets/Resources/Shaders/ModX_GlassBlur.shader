Shader "Custom/ModX_GlassBlur"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _TintColor ("Tint Color", Color) = (0.08, 0.12, 0.16, 0.62)
        _BorderColor ("Border Color", Color) = (0.75, 0.88, 0.96, 0.34)
        _HighlightColor ("Top Sheen Color", Color) = (0.85, 0.94, 1.0, 0.08)
        _RectSize ("Rect Size (W, H, Radius, Border)", Vector) = (640, 360, 14, 1.2)
        _BlurRadius ("Blur Radius (px)", Range(0, 16)) = 7.0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        GrabPass { "_ModXGlassGrab" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _ModXGlassGrab;
            float4 _ModXGlassGrab_TexelSize;

            fixed4 _TintColor;
            fixed4 _BorderColor;
            fixed4 _HighlightColor;
            float4 _RectSize;
            float _BlurRadius;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 grabPos : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.grabPos = ComputeGrabScreenPos(o.pos);
                return o;
            }

            float sdRoundedRect(float2 p, float2 halfSize, float radius)
            {
                float2 q = abs(p) - halfSize + radius;
                return min(max(q.x, q.y), 0.0) + length(max(q, 0.0)) - radius;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 size = max(_RectSize.xy, float2(2.0, 2.0));
                float radius = clamp(_RectSize.z, 0.0, min(size.x, size.y) * 0.5);
                float borderW = max(_RectSize.w, 0.5);

                float2 localPos = (i.uv - 0.5) * size;
                float dist = sdRoundedRect(localPos, size * 0.5, radius);

                float shapeAlpha = smoothstep(0.85, -0.65, dist);
                if (shapeAlpha <= 0.002)
                {
                    discard;
                }

                float2 grabUV = i.grabPos.xy / max(i.grabPos.w, 0.0001);
                float2 texel = _ModXGlassGrab_TexelSize.xy * _BlurRadius;

                fixed3 bg = tex2D(_ModXGlassGrab, grabUV).rgb * 0.16;

                static const float2 kInner[4] = {
                    float2( 0.45,  0.00), float2(-0.45,  0.00),
                    float2( 0.00,  0.45), float2( 0.00, -0.45)
                };
                for (int k = 0; k < 4; k++)
                {
                    bg += tex2D(_ModXGlassGrab, grabUV + kInner[k] * texel).rgb * 0.09;
                }

                static const float2 kOuter[12] = {
                    float2( 1.000,  0.000), float2( 0.866,  0.500), float2( 0.500,  0.866),
                    float2( 0.000,  1.000), float2(-0.500,  0.866), float2(-0.866,  0.500),
                    float2(-1.000,  0.000), float2(-0.866, -0.500), float2(-0.500, -0.866),
                    float2( 0.000, -1.000), float2( 0.500, -0.866), float2( 0.866, -0.500)
                };
                for (int j = 0; j < 12; j++)
                {
                    bg += tex2D(_ModXGlassGrab, grabUV + kOuter[j] * texel).rgb * 0.04;
                }

                float luma = dot(bg, float3(0.299, 0.587, 0.114));
                bg = lerp(float3(luma, luma, luma), bg, 1.10);

                float topSheen = saturate(1.0 - i.uv.y * 1.45);
                fixed3 col = lerp(bg, _TintColor.rgb, _TintColor.a);
                col += _HighlightColor.rgb * (_HighlightColor.a * topSheen);

                float innerEdge = smoothstep(-borderW - 0.75, -borderW + 0.15, dist) * shapeAlpha;
                float rimBoost = 0.78 + 0.35 * saturate(1.0 - i.uv.y);
                float rimAlpha = saturate(_BorderColor.a * rimBoost) * innerEdge;
                col = lerp(col, _BorderColor.rgb, rimAlpha);

                return fixed4(col, shapeAlpha);
            }
            ENDCG
        }
    }
    Fallback Off
}

Shader "Custom/HueShift" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_Hue ("Hue", Range(0, 1)) = 0
	}
	// Reconstructed 2026-11-08 (bg-review/REPORT.md §1):
	// the shipped source was a DummyShaderTextExporter stub (opaque, _Hue never read).
	// The original binary proves a shader named Custom/HueShift with a _Hue float
	// exists (Shader.Find @ 0x101f6c7b, SetFloat("_Hue") @ 0x101fb0c4), and Evans's
	// live report proves it blends alpha (no black backing on the original).
	// Its exact source is unrecoverable (no copy in clean-original or original/),
	// so this is a faithful reconstruction: transparent + real hue rotation.
	SubShader{
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		LOD 200

		ZWrite Off
		Cull Off
		Blend SrcAlpha OneMinusSrcAlpha

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;
			float4 _MainTex_ST;
			float _Hue;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = (input.uv.xy * _MainTex_ST.xy) + _MainTex_ST.zw;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float3 RGBToHSV(float3 c)
			{
				float4 K = float4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
				float4 p = lerp(float4(c.bg, K.wz), float4(c.gb, K.xy), step(c.b, c.g));
				float4 q = lerp(float4(p.xyw, c.r), float4(c.r, p.yzx), step(p.x, c.r));
				float d = q.x - min(q.w, q.y);
				float e = 1.0e-10;
				return float3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
			}

			float3 HSVToRGB(float3 c)
			{
				float4 K = float4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
				float3 p = abs(frac(c.xxx + K.xyz) * 6.0 - K.www);
				return c.z * lerp(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
			}

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				float4 c = _MainTex.Sample(sampler_MainTex, input.uv.xy);
				float3 hsv = RGBToHSV(c.rgb);
				hsv.x = frac(hsv.x + _Hue);
				c.rgb = HSVToRGB(hsv);
				return c;
			}

			ENDHLSL
		}
	}
}

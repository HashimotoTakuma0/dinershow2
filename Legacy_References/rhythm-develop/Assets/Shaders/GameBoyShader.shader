﻿Shader "GameBoyShader"
{
	Properties
	{
		_MainTex( "Texture", 2D ) = "white" {}
		_FilterSize( "FilterSize", Int ) = 4
		_Threshold( "Threshold", Float ) = 0.1
		_Offset( "Offset", Int ) = 0
		_Width( "Width", int ) = 1028
		_Height( "Height", int ) = 1028
	}
	SubShader
	{
		// No culling or depth
		Cull Off ZWrite Off ZTest Always
		Tags {"Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent"}
		Blend SrcAlpha OneMinusSrcAlpha

		Pass
		{
			CGPROGRAM
#pragma vertex vert
#pragma fragment frag

#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct v2f
			{
				float2 uv : TEXCOORD0;
				float4 vertex : SV_POSITION;
			};

			v2f vert( appdata v )
			{
				v2f o;
				o.vertex = UnityObjectToClipPos( v.vertex );
				o.uv = v.uv;
				return o;
			}

			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			float _FilterSize;
			float _Threshold;
			int _Offset;
			float _Width;
			float _Height;

			fixed4 frag( v2f i ) : SV_Target
			{
				float w = _Width;
				float h = _Height;
				float x0 = i.uv.x - _FilterSize / w;
				float x1 = i.uv.x;
				float x2 = i.uv.x + _FilterSize / w;
				float y0 = i.uv.y - _FilterSize / h;
				float y2 = i.uv.y;
				float y1 = i.uv.y + _FilterSize / h;

				float4 col00 = tex2D( _MainTex, float2( x0, y0 ) );
				float4 col01 = tex2D( _MainTex, float2( x0, y1 ) );
				float4 col02 = tex2D( _MainTex, float2( x0, y2 ) );
				float4 col10 = tex2D( _MainTex, float2( x1, y0 ) );
				float4 col11 = tex2D( _MainTex, float2( x1, y1 ) );
				float4 col12 = tex2D( _MainTex, float2( x1, y2 ) );
				float4 col20 = tex2D( _MainTex, float2( x2, y0 ) );
				float4 col21 = tex2D( _MainTex, float2( x2, y1 ) );
				float4 col22 = tex2D( _MainTex, float2( x2, y2 ) );

				col00.rgb = dot( col00.rgb, float3( 0.2, 0.7, 0.07 ) );
				col01.rgb = dot( col01.rgb, float3( 0.2, 0.7, 0.07 ) );
				col02.rgb = dot( col02.rgb, float3( 0.2, 0.7, 0.07 ) );
				col10.rgb = dot( col10.rgb, float3( 0.2, 0.7, 0.07 ) );
				col11.rgb = dot( col20.rgb, float3( 0.2, 0.7, 0.07 ) );
				col12.rgb = dot( col12.rgb, float3( 0.2, 0.7, 0.07 ) );
				col20.rgb = dot( col20.rgb, float3( 0.2, 0.7, 0.07 ) );
				col21.rgb = dot( col21.rgb, float3( 0.2, 0.7, 0.07 ) );
				col22.rgb = dot( col22.rgb, float3( 0.2, 0.7, 0.07 ) );

				float4 diff1 = ( col00 + col01 * 2 + col02 ) - ( col20 + col21 * 2 + col22 );
				float4 diff2 = ( col00 + col10 * 2 + col20 ) - ( col02 + col12 * 2 + col22 );
				float diff = diff1.r * diff1.r + diff2.r * diff2.r;

				bool edge = false;

				if( abs( diff ) > _Threshold )
				{
					edge = true;
				}

				float4 col = tex2D( _MainTex, i.uv );
				col.rgb = dot( col.rgb, float3( 0.2, 0.7, 0.07 ) );

				int kido = floor( col.r * 5 + _Offset );

				if( edge )
				{
					kido = 0;
				}

				if( kido <= 0 )
				{
					col = float4( 15 / 255.0, 56 / 255.0, 15 / 255.0, 1 );
				}
				else if( kido == 1 )
				{
					col = float4( 31 / 255.0, 52 / 255.0, 36 / 255.0, 1 );
				}
				else if( kido == 2 )
				{
					col = float4( 93 / 255.0, 118 / 255.0, 71 / 255.0, 1 );
				}
				else if( kido == 3 )
				{
					col = float4( 183 / 255.0, 198 / 255.0, 125 / 255.0, 1 );
				}
				else
				{
					col = float4( 230 / 255.0, 239 / 255.0, 207 / 255.0, 1 );
				}

				col.a = col11.a;

				return col;
			}
			ENDCG
		}
	}
}

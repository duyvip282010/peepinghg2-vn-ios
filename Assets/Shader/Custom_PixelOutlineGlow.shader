Shader "Custom/PixelOutlineGlow" {
    Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_OutlineColor ("Outline Color", Vector) = (1,1,1,1)
		_OutlineWidth ("Outline Width (texels)", Range(1, 10)) = 2
		[Header(Hard Ring Glow baked into mask)] _GlowWidth ("Ring Glow Width (texels)", Range(0, 10)) = 0
		_GlowAlpha ("Ring Glow Alpha", Range(0, 1)) = 0.35
		[Header(Soft Glow composited by OutlineMaskFeature)] _GlowColor ("Glow Color", Vector) = (1,1,1,1)
		_GlowIntensity ("Glow Intensity", Range(0, 8)) = 5
		_GlowRadius ("Glow Radius", Range(0.5, 4)) = 2
		_GlowAdditive ("Glow Additive", Range(0, 1)) = 1
		[Toggle] _IsOutline ("Is Outline Material", Float) = 0
        _Color ("Color", Color) = (1,1,1,1)
    }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            sampler2D _MainTex;
            float4 _MainTex_ST; float4 _Color;
            Varyings vert(Attributes IN) {
                Varyings OUT;
                OUT.positionCS = UnityObjectToClipPos(IN.positionOS);
                OUT.uv = IN.uv * _MainTex_ST.xy + _MainTex_ST.zw;
                OUT.color = IN.color;
                return OUT;
            }
            half4 frag(Varyings IN) : SV_Target {
                half4 c = tex2D(_MainTex, IN.uv) * IN.color * _Color;
                return c;
            }
            ENDHLSL
        }
    }
    Fallback Off
}

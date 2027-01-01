Shader "Hidden/Custom/OutlineExtract" {
    Properties { }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        ZWrite Off ZTest Always Cull Off
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
                        sampler2D _MainTex;
            struct appdata { uint vertexID : SV_VertexID; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata v) {
                v2f o;
                o.uv = float2((v.vertexID << 1) & 2, v.vertexID & 2);
                o.pos = float4(o.uv * 2.0 - 1.0, 0.0, 1.0);
                #if UNITY_UV_STARTS_AT_TOP
                o.uv.y = 1.0 - o.uv.y;
                #endif
                return o;
            }
            float4 frag(v2f i) : SV_Target { return float4(0, 0, 0, 0); }
            ENDCG
        }
    }
    Fallback Off
}


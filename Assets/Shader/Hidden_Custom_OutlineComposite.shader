Shader "Hidden/Custom/OutlineComposite" {
    Properties { }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct appdata { uint vertexID : SV_VertexID; };
            struct v2f { float4 pos : SV_POSITION; };
            v2f vert(appdata v) {
                v2f o;
                float2 uv = float2((v.vertexID << 1) & 2, v.vertexID & 2);
                o.pos = float4(uv * 2.0 - 1.0, 0.0, 1.0);
                return o;
            }
            float4 frag(v2f i) : SV_Target { return float4(0, 0, 0, 0); }
            ENDCG
        }
    }
    Fallback Off
}

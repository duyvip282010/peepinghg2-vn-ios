Shader "TextMeshPro/Distance Field" {
    Properties {
        _FaceTex ("Face Texture", 2D) = "white" {}
        _FaceUVSpeedX ("Face UV Speed X", Range(-5, 5)) = 0
        _FaceUVSpeedY ("Face UV Speed Y", Range(-5, 5)) = 0
        _FaceColor ("Face Color", Color) = (1,1,1,1)
        _FaceDilate ("Face Dilate", Range(-1, 1)) = 0
        _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _OutlineTex ("Outline Texture", 2D) = "white" {}
        _OutlineUVSpeedX ("Outline UV Speed X", Range(-5, 5)) = 0
        _OutlineUVSpeedY ("Outline UV Speed Y", Range(-5, 5)) = 0
        _OutlineWidth ("Outline Thickness", Range(0, 1)) = 0
        _OutlineSoftness ("Outline Softness", Range(0, 1)) = 0
        _Bevel ("Bevel", Range(0, 1)) = 0.5
        _BevelOffset ("Bevel Offset", Range(-0.5, 0.5)) = 0
        _BevelWidth ("Bevel Width", Range(-0.5, 0.5)) = 0
        _BevelClamp ("Bevel Clamp", Range(0, 1)) = 0
        _BevelRoundness ("Bevel Roundness", Range(0, 1)) = 0
        _LightAngle ("Light Angle", Range(0, 6.2831855)) = 3.1416
        _SpecularColor ("Specular", Color) = (1,1,1,1)
        _SpecularPower ("Specular", Range(0, 4)) = 2
        _Reflectivity ("Reflectivity", Range(5, 15)) = 10
        _Diffuse ("Diffuse", Range(0, 1)) = 0.5
        _Ambient ("Ambient", Range(1, 0)) = 0.5
        _BumpMap ("Normal map", 2D) = "bump" {}
        _BumpOutline ("Bump Outline", Range(0, 1)) = 0
        _BumpFace ("Bump Face", Range(0, 1)) = 0
        _ReflectFaceColor ("Reflection Color", Color) = (0,0,0,1)
        _ReflectOutlineColor ("Reflection Color", Color) = (0,0,0,1)
        _Cube ("Reflection Cubemap", Cube) = "black" {}
        _EnvMatrixRotation ("Texture Rotation", Vector) = (0,0,0,0)
        _UnderlayColor ("Border Color", Color) = (0,0,0,0.5)
        _UnderlayOffsetX ("Border OffsetX", Range(-1, 1)) = 0
        _UnderlayOffsetY ("Border OffsetY", Range(-1, 1)) = 0
        _UnderlayDilate ("Border Dilate", Range(-1, 1)) = 0
        _UnderlaySoftness ("Border Softness", Range(0, 1)) = 0
        _GlowColor ("Color", Color) = (0,1,0,0.5)
        _GlowOffset ("Offset", Range(-1, 1)) = 0
        _GlowInner ("Inner", Range(0, 1)) = 0.05
        _GlowOuter ("Outer", Range(0, 1)) = 0.05
        _GlowPower ("Falloff", Range(1, 0)) = 0.75
        _WeightNormal ("Weight Normal", Float) = 0
        _WeightBold ("Weight Bold", Float) = 0.5
        _ShaderFlags ("Flags", Float) = 0
        _ScaleRatioA ("Scale RatioA", Float) = 1
        _ScaleRatioB ("Scale RatioB", Float) = 1
        _ScaleRatioC ("Scale RatioC", Float) = 1
        _MainTex ("Font Atlas", 2D) = "white" {}
        _TextureWidth ("Texture Width", Float) = 512
        _TextureHeight ("Texture Height", Float) = 512
        _GradientScale ("Gradient Scale", Float) = 5
        _ScaleX ("Scale X", Float) = 1
        _ScaleY ("Scale Y", Float) = 1
        _PerspectiveFilter ("Perspective Correction", Range(0, 1)) = 0.875
        _Sharpness ("Sharpness", Range(-1, 1)) = 0
        _VertexOffsetX ("Vertex OffsetX", Float) = 0
        _VertexOffsetY ("Vertex OffsetY", Float) = 0
        _MaskCoord ("Mask Coordinates", Vector) = (0,0,32767,32767)
        _ClipRect ("Clip Rect", Vector) = (-32767,-32767,32767,32767)
        _MaskSoftnessX ("Mask SoftnessX", Float) = 0
        _MaskSoftnessY ("Mask SoftnessY", Float) = 0
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _CullMode ("Cull Mode", Float) = 0
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Stencil {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull [_CullMode]
        ZWrite Off
        Lighting Off
        Fog { Mode Off }
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile __ OUTLINE_ON
            #pragma multi_compile __ UNDERLAY_ON UNDERLAY_INNER
            #pragma multi_compile __ UNITY_UI_CLIP_RECT
            #pragma multi_compile __ UNITY_UI_ALPHACLIP
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord0 : TEXCOORD0;
                float2 texcoord1 : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f {
                float4 position : SV_POSITION;
                fixed4 faceColor : COLOR0;
                float2 atlas : TEXCOORD0;
                float4 mask : TEXCOORD1;
                float4 underlayUV : TEXCOORD2;
                float bias : TEXCOORD3;
                float outline : TEXCOORD4;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float _TextureWidth;
            float _TextureHeight;
            float _GradientScale;
            float _WeightNormal;
            float _WeightBold;
            float _ScaleRatioA;
            float _ScaleRatioC;
            float _VertexOffsetX;
            float _VertexOffsetY;
            float _FaceDilate;
            float _OutlineWidth;
            float _OutlineSoftness;
            float _UnderlayOffsetX;
            float _UnderlayOffsetY;
            float _UnderlayDilate;
            float _UnderlaySoftness;
            fixed4 _FaceColor;
            fixed4 _OutlineColor;
            fixed4 _UnderlayColor;
            float4 _ClipRect;
            float _MaskSoftnessX;
            float _MaskSoftnessY;

            v2f vert(appdata v) {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float bold = step(v.texcoord1.y, -0.0001);
                float weight = lerp(_WeightNormal, _WeightBold, bold) / 4.0;
                float4 vertPos = v.vertex;
                vertPos.x += _VertexOffsetX;
                vertPos.y += _VertexOffsetY;
                o.position = UnityObjectToClipPos(vertPos);
                o.faceColor = fixed4(v.color.rgb * _FaceColor.rgb, v.color.a * _FaceColor.a);
                o.atlas = v.texcoord0;
                float2 invTex = 1.0 / max(float2(_TextureWidth, _TextureHeight), float2(1.0, 1.0));
                float underlayOff = _GradientScale;
                o.underlayUV = float4(
                    v.texcoord0 - float2(_UnderlayOffsetX, _UnderlayOffsetY) * _ScaleRatioC * underlayOff * invTex,
                    _UnderlayDilate * _ScaleRatioC * 0.5,
                    max(_UnderlaySoftness * _ScaleRatioC * 0.5, 0.001)
                );
                o.bias = (weight + _FaceDilate) * _ScaleRatioA * 0.5;
                o.outline = _OutlineWidth * _ScaleRatioA * 0.5;
                float4 clampedRect = clamp(_ClipRect, -2e10, 2e10);
                o.mask = float4(vertPos.xy * 2.0 - clampedRect.xy - clampedRect.zw,
                    0.25 / max(0.0001, half2(_MaskSoftnessX, _MaskSoftnessY)));
                return o;
            }

            fixed4 frag(v2f i) : SV_Target {
                float d = tex2D(_MainTex, i.atlas).a;
                float fw = max(fwidth(d), 0.002);
                float edge = 0.5 - i.bias;
                float faceAlpha = smoothstep(edge - fw, edge + fw, d);
                fixed4 col = fixed4(i.faceColor.rgb * i.faceColor.a, i.faceColor.a) * faceAlpha;

                #if OUTLINE_ON
                float olEdge = edge - i.outline;
                float olSoft = max(fw, _OutlineSoftness * _ScaleRatioA * 0.5);
                float olAlpha = smoothstep(olEdge - olSoft, olEdge + olSoft, d);
                fixed4 olCol = fixed4(_OutlineColor.rgb * _OutlineColor.a, _OutlineColor.a) * i.faceColor.a;
                col = lerp(olCol * olAlpha, fixed4(i.faceColor.rgb * i.faceColor.a, i.faceColor.a), faceAlpha);
                #endif

                #if UNDERLAY_ON
                float ud = tex2D(_MainTex, i.underlayUV.xy).a;
                float uAlpha = smoothstep(0.5 - i.underlayUV.z - i.underlayUV.w, 0.5 - i.underlayUV.z + i.underlayUV.w, ud);
                fixed4 uCol = fixed4(_UnderlayColor.rgb * _UnderlayColor.a, _UnderlayColor.a) * i.faceColor.a * uAlpha;
                col += uCol * (1.0 - col.a);
                #endif

                #if UNITY_UI_CLIP_RECT
                half2 m = saturate((_ClipRect.zw - _ClipRect.xy - abs(i.mask.xy)) * i.mask.zw);
                col *= m.x * m.y;
                #endif

                #if UNITY_UI_ALPHACLIP
                clip(col.a - 0.001);
                #endif

                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}

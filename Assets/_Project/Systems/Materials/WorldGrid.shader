Shader "Lab/WorldGrid"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (0.20, 0.22, 0.24, 1)
        _LineColor("Line Color", Color) = (0.45, 0.50, 0.55, 1)
        _MajorColor("Major Line Color", Color) = (0.85, 0.45, 0.15, 1)
        _CellSize("Cell Size (m)", Float) = 1
        _LineWidth("Line Width (m)", Float) = 0.02
        _MajorEvery("Major Line Every (cells)", Float) = 5
        [Toggle(FROM_CORNER)] _FromCorner("Start Grid At Object Corner", Float) = 0
        _GridOffset("Grid Offset (m)", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardUnlit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local_fragment FROM_CORNER

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 positionOS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _LineColor;
                float4 _MajorColor;
                float4 _GridOffset;
                float _CellSize;
                float _LineWidth;
                float _MajorEvery;
                float _FromCorner;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs positions = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = positions.positionCS;
                output.positionWS = positions.positionWS;
                output.positionOS = input.positionOS.xyz;
                return output;
            }

            // 1 where the pixel sits on a grid line, 0 between lines.
            // Lines are never drawn thinner than one pixel, which kills the moire in the distance.
            float GridMask(float2 coordinate, float cell, float width)
            {
                float2 pixel = max(fwidth(coordinate), 1e-5);
                float2 offset = abs(coordinate / cell - round(coordinate / cell)) * cell;
                float2 halfWidth = max(width * 0.5, pixel);
                float2 mask = 1.0 - smoothstep(halfWidth - pixel, halfWidth + pixel, offset);

                return max(mask.x, mask.y);
            }

            float3 ObjectScale()
            {
                return float3(
                    length(unity_ObjectToWorld._m00_m10_m20),
                    length(unity_ObjectToWorld._m01_m11_m21),
                    length(unity_ObjectToWorld._m02_m12_m22));
            }

            half4 frag(Varyings input) : SV_Target
            {
            #ifdef FROM_CORNER
                // A Unity cube mesh spans -0.5 .. 0.5, so half a side moves the origin to the corner.
                float3 scale = ObjectScale();
                float2 coordinate = (input.positionOS.xz + 0.5) * scale.xz + _GridOffset.xy;
            #else
                float2 coordinate = input.positionWS.xz + _GridOffset.xy;
            #endif

                float minor = GridMask(coordinate, _CellSize, _LineWidth);
                float major = GridMask(coordinate, _CellSize * _MajorEvery, _LineWidth * 2.0);

                half3 color = _BaseColor.rgb;
                color = lerp(color, _LineColor.rgb, minor);
                color = lerp(color, _MajorColor.rgb, major);

                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }

    Fallback Off
}

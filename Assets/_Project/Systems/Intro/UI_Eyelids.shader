Shader "Lab/UI/Eyelids"
{
    Properties
    {
        [PerRendererData] _MainTex("Sprite", 2D) = "white" {}
        _LidColor("Lid Color", Color) = (0, 0, 0, 1)
        _Open("Open", Range(0, 1)) = 0
        _Softness("Edge Softness", Range(0.01, 0.6)) = 0.25
        _Curve("Lid Curve", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags { "Queue" = "Overlay" "RenderType" = "Transparent" "IgnoreProjector" = "True" "PreviewType" = "Plane" }

        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _LidColor;
                half _Open;
                half _Softness;
                half _Curve;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2.0 - 1.0;

                float lidHeight = _Open * 2.0 * (1.0 - _Curve * p.x * p.x);
                float softness = _Softness * (0.3 + _Open);
                float covered = smoothstep(lidHeight - softness, lidHeight + softness, abs(p.y));
                // closed eyes cover everything: the soft edge alone leaves a half-see-through line across the middle
                covered = max(covered, 1.0 - saturate(_Open * 20.0));

                return half4(_LidColor.rgb, _LidColor.a * covered);
            }
            ENDHLSL
        }
    }
}

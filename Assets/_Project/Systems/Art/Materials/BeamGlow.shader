// Glowing energy beam for LineRenderers: white-hot core, coloured halo, pulses running away from
// the emitter. The colour comes from the LineRenderer's vertex colour, so scripts tint it per beam.
// Additive, so it brightens what is behind it and never darkens; HDR output feeds Bloom.
// Expects LineTextureMode.Tile: uv.x then counts metres along the beam, uv.y runs across it.
Shader "EscapeFromLab/BeamGlow"
{
    Properties
    {
        [HDR] _Tint ("Tint", Color) = (1, 1, 1, 1)
        _Intensity ("Intensity", Float) = 3
        _CoreWidth ("Core Width", Range(0.01, 1)) = 0.3
        _CoreWhiteness ("Core Whiteness", Range(0, 1)) = 0.6
        _Falloff ("Halo Falloff", Range(0.5, 8)) = 2.5
        _PulseFrequency ("Pulses per Metre", Float) = 3
        _PulseSpeed ("Pulse Speed", Float) = 6
        _PulseAmount ("Pulse Amount", Range(0, 1)) = 0.3
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "BeamGlow"
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _Intensity;
                half _CoreWidth;
                half _CoreWhiteness;
                half _Falloff;
                half _PulseFrequency;
                half _PulseSpeed;
                half _PulseAmount;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half across = abs(input.uv.y * 2 - 1);              // 0 on the beam's axis, 1 at its edge

                half halo = pow(saturate(1 - across), _Falloff);
                half core = saturate(1 - across / _CoreWidth);
                core *= core;

                // Phase falls as time rises, so the pulses travel towards larger uv.x: away from the emitter.
                half pulse = 1 + _PulseAmount * sin((input.uv.x * _PulseFrequency - _Time.y * _PulseSpeed) * TWO_PI);

                half3 tint = input.color.rgb * _Tint.rgb;
                half3 rgb = tint * halo * pulse + lerp(tint, half3(1, 1, 1), _CoreWhiteness) * core;

                return half4(rgb * _Intensity * input.color.a, 1);
            }
            ENDHLSL
        }
    }
}

Shader "TheSoulCollector/SoulBond"
{
    Properties
    {
        _CoreColor ("Core Color", Color) = (0.02, 0, 0.04, 1)
        [HDR] _RimColor ("Rim Color", Color) = (1.2, 0.25, 2.6, 1)
        _CoreWidth ("Core Width", Range(0, 1)) = 0.45
        _CoreSoftness ("Core Softness", Range(0.01, 1)) = 0.25
        _Reveal ("Reveal", Range(0, 1)) = 1
        _Fade ("Fade", Range(0, 1)) = 1
        _TipSoftness ("Tip Softness", Range(0.001, 0.2)) = 0.02
        _TipLength ("Tip Glow Length", Range(0.001, 0.3)) = 0.06
        _TipBoost ("Tip Glow Boost", Range(0, 5)) = 1.5
        _EdgeSoftness ("Edge Softness", Range(0.05, 1)) = 0.3
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent+150"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex BondVertex
            #pragma fragment BondFragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _CoreColor;
                half4 _RimColor;
                half _CoreWidth;
                half _CoreSoftness;
                half _Reveal;
                half _Fade;
                half _TipSoftness;
                half _TipLength;
                half _TipBoost;
                half _EdgeSoftness;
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

            Varyings BondVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 BondFragment(Varyings input) : SV_Target
            {
                half along = input.uv.x;
                half head = _Reveal * (1.0 + _TipSoftness);
                half visible = 1.0 - smoothstep(head - _TipSoftness, head, along);
                half across = abs(input.uv.y * 2.0 - 1.0);
                half edge = smoothstep(0.0, _EdgeSoftness, 1.0 - across);
                half core = 1.0 - smoothstep(_CoreWidth, _CoreWidth + _CoreSoftness, across);
                half tip = saturate(1.0 - (head - along) / _TipLength) * (1.0 - _Reveal);

                half4 color = lerp(_RimColor, _CoreColor, core) * input.color;
                color.rgb += _RimColor.rgb * tip * _TipBoost;
                color.a *= visible * edge * _Fade;
                return color;
            }
            ENDHLSL
        }
    }
}

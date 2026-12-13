Shader "TheSoulCollector/ShadowAura"
{
    Properties
    {
        _DarkColor ("Dark Color", Color) = (0.03, 0.03, 0.04, 1)
        _GrayColor ("Gray Color", Color) = (0.42, 0.42, 0.46, 1)
        _Thickness ("Thickness", Range(0, 0.2)) = 0.05
        _RimPower ("Rim Power", Range(0.5, 6)) = 2
        _BodyAlpha ("Body Alpha", Range(0, 1)) = 0.3
        _PulseSpeed ("Pulse Speed", Float) = 4
        _Fade ("Fade", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent+50"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma vertex AuraVertex
            #pragma fragment AuraFragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _DarkColor;
                half4 _GrayColor;
                half _Thickness;
                half _RimPower;
                half _BodyAlpha;
                half _PulseSpeed;
                half _Fade;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewWS : TEXCOORD1;
            };

            Varyings AuraVertex(Attributes input)
            {
                Varyings output;
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz) + normalWS * _Thickness;
                output.positionCS = TransformWorldToHClip(positionWS);
                output.normalWS = normalWS;
                output.viewWS = GetWorldSpaceViewDir(positionWS);
                return output;
            }

            half4 AuraFragment(Varyings input) : SV_Target
            {
                half facing = saturate(dot(normalize(input.normalWS), normalize(input.viewWS)));
                half rim = pow(1.0 - facing, _RimPower);
                half pulse = 0.5 + 0.5 * sin(_Time.y * _PulseSpeed);

                half4 color;
                color.rgb = lerp(_DarkColor.rgb, _GrayColor.rgb, rim * (0.6 + 0.4 * pulse));
                color.a = saturate(_BodyAlpha + rim) * (0.75 + 0.25 * pulse) * _Fade;
                return color;
            }
            ENDHLSL
        }
    }
}

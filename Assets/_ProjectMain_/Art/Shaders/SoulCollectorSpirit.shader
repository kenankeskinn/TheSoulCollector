Shader "TheSoulCollector/SoulCollectorSpirit"
{
    Properties
    {
        _BaseMap ("Base Map", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _Opacity ("Body Opacity", Range(0, 1)) = 0.8
        [HDR] _RimColor ("Rim Color", Color) = (0.4, 0.48, 0.6, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 2.5
        _RimStrength ("Rim Strength", Range(0, 2)) = 0.5
        _RimOpacity ("Rim Opacity", Range(0, 1)) = 0.3
        _FadeBottom ("Fade Bottom (Relative To Hips)", Float) = -1.15
        _FadeTop ("Fade Top (Relative To Hips)", Float) = -0.6
        [HDR] _GlowColor ("Soul Sight Glow Color", Color) = (0.45, 0.85, 1, 1)
        _GlowStrength ("Soul Sight Glow Strength", Range(0, 2)) = 0.35
        _Glow ("Soul Sight Glow Amount", Range(0, 1)) = 0
        _Presence ("Presence", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half4 _RimColor;
            half _Opacity;
            half _RimPower;
            half _RimStrength;
            half _RimOpacity;
            float _FadeBottom;
            float _FadeTop;
            half4 _GlowColor;
            half _GlowStrength;
            half _Glow;
            half _Presence;
        CBUFFER_END

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float2 uv : TEXCOORD0;
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 positionWS : TEXCOORD1;
            float3 normalWS : TEXCOORD2;
            float fogFactor : TEXCOORD3;
        };

        Varyings SpiritVertex(Attributes input)
        {
            Varyings output;
            VertexPositionInputs positionInputs = GetVertexPositionInputs(input.positionOS.xyz);
            VertexNormalInputs normalInputs = GetVertexNormalInputs(input.normalOS);
            output.positionCS = positionInputs.positionCS;
            output.positionWS = positionInputs.positionWS;
            output.normalWS = normalInputs.normalWS;
            output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
            output.fogFactor = ComputeFogFactor(positionInputs.positionCS.z);
            return output;
        }

        half HeightFade(float3 positionWS)
        {
            float height = positionWS.y - GetObjectToWorldMatrix()._m13;
            return smoothstep(_FadeBottom, _FadeTop, height);
        }
        ENDHLSL

        Pass
        {
            Name "DepthPrefill"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            ZWrite On
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma vertex SpiritVertex
            #pragma fragment DepthFragment

            half4 DepthFragment(Varyings input) : SV_Target
            {
                clip(min(HeightFade(input.positionWS) - 0.05, _Presence - 0.99));
                return 0;
            }
            ENDHLSL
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
            #pragma vertex SpiritVertex
            #pragma fragment SpiritFragment
            #pragma multi_compile_fog

            half4 SpiritFragment(Varyings input) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * _BaseColor;
                float3 normalWS = normalize(input.normalWS);
                float3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);

                Light mainLight = GetMainLight();
                half halfLambert = dot(normalWS, mainLight.direction) * 0.5 + 0.5;
                half3 lighting = SampleSH(normalWS) + mainLight.color * (halfLambert * halfLambert);

                half fresnel = pow(1.0 - saturate(dot(normalWS, viewDirWS)), _RimPower);
                half3 color = albedo.rgb * lighting + _RimColor.rgb * (fresnel * _RimStrength);
                color += _GlowColor.rgb * (_Glow * _GlowStrength * (0.25 + fresnel));
                half alpha = saturate(_Opacity + fresnel * _RimOpacity) * HeightFade(input.positionWS) * _Presence;

                color = MixFog(color, input.fogFactor);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}

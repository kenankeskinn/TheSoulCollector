Shader "TheSoulCollector/ShadowTether"
{
    Properties
    {
        _CoreColor ("Core Color", Color) = (0.02, 0.015, 0.035, 0.95)
        _RimColor ("Rim Color", Color) = (0.3, 0.27, 0.38, 0.55)
        _NoiseScale ("Noise Scale (Along, Across)", Vector) = (1.4, 2.5, 0, 0)
        _ScrollSpeed ("Scroll Speed", Float) = 1.6
        _Erosion ("Erosion", Range(0, 1.5)) = 0.75
        _Fade ("Fade", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent+100"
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
            #pragma vertex TetherVertex
            #pragma fragment TetherFragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _CoreColor;
                half4 _RimColor;
                float4 _NoiseScale;
                half _ScrollSpeed;
                half _Erosion;
                half _Fade;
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

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float ValueNoise(float2 p)
            {
                float2 cell = floor(p);
                float2 local = frac(p);
                float2 blend = local * local * (3.0 - 2.0 * local);
                float bottom = lerp(Hash(cell), Hash(cell + float2(1.0, 0.0)), blend.x);
                float top = lerp(Hash(cell + float2(0.0, 1.0)), Hash(cell + float2(1.0, 1.0)), blend.x);
                return lerp(bottom, top, blend.y);
            }

            Varyings TetherVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 TetherFragment(Varyings input) : SV_Target
            {
                float2 p = float2(input.uv.x * _NoiseScale.x - _Time.y * _ScrollSpeed, input.uv.y * _NoiseScale.y);
                half noise = ValueNoise(p) * 0.65 + ValueNoise(p * 2.3 + 7.1) * 0.35;
                half body = 1.0 - abs(input.uv.y * 2.0 - 1.0);
                half shape = saturate(body * 1.7 - (1.0 - noise) * _Erosion);
                half core = smoothstep(0.25, 0.8, shape);

                half4 color = lerp(_RimColor, _CoreColor, core);
                color.a *= smoothstep(0.0, 0.35, shape) * input.color.a * _Fade;
                return color;
            }
            ENDHLSL
        }
    }
}

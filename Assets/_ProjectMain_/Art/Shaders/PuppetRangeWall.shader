Shader "TheSoulCollector/PuppetRangeWall"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (0.25, 0.6, 1.5, 0.6)
        _FocusRadius ("Focus Radius", Float) = 7
        _TopSoftness ("Top Softness", Range(0.05, 1)) = 0.5
        _NoiseScale ("Noise Scale (Around, Up)", Vector) = (60, 1.2, 0, 0)
        _ScrollSpeed ("Scroll Speed", Float) = 0.6
        _BaseGlow ("Base Glow", Range(0, 4)) = 1.5
        _Reveal ("Reveal", Range(0, 1)) = 1
        _FocusPosition ("Focus Position", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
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
            #pragma vertex WallVertex
            #pragma fragment WallFragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _NoiseScale;
                float4 _FocusPosition;
                float _FocusRadius;
                half _TopSoftness;
                half _ScrollSpeed;
                half _BaseGlow;
                half _Reveal;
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
                float3 positionWS : TEXCOORD1;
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

            Varyings WallVertex(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.uv = input.uv;
                return output;
            }

            half4 WallFragment(Varyings input) : SV_Target
            {
                float distanceToFocus = length(input.positionWS.xz - _FocusPosition.xz);
                half near = 1.0 - smoothstep(_FocusRadius * 0.35, _FocusRadius, distanceToFocus);
                half rise = 1.0 - smoothstep(_Reveal * (1.0 - _TopSoftness), _Reveal, input.uv.y);

                float2 p = float2(input.uv.x * _NoiseScale.x, input.positionWS.y * _NoiseScale.y - _Time.y * _ScrollSpeed);
                half noise = ValueNoise(p) * 0.65 + ValueNoise(p * 2.3 + 7.1) * 0.35;
                half base = pow(1.0 - input.uv.y, 3.0);
                half body = lerp(0.45, 1.0, noise) * (0.5 + base * _BaseGlow);

                half4 color;
                color.rgb = _Color.rgb * (1.0 + base * _BaseGlow);
                color.a = _Color.a * near * rise * saturate(body) * smoothstep(0.0, 0.15, _Reveal);
                return color;
            }
            ENDHLSL
        }
    }
}

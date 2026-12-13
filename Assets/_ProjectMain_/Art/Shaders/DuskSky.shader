Shader "TheSoulCollector/DuskSky"
{
    Properties
    {
        [Header(Gradient)]
        _ZenithColor ("Zenith Color", Color) = (0.035, 0.05, 0.16, 1)
        _MidColor ("Mid Color", Color) = (0.2, 0.15, 0.36, 1)
        _HorizonColor ("Horizon Color", Color) = (0.62, 0.34, 0.38, 1)
        _GroundColor ("Ground Color", Color) = (0.3, 0.2, 0.27, 1)
        _MidHeight ("Mid Height", Range(0.05, 0.9)) = 0.28
        _HorizonSharpness ("Horizon Sharpness", Range(0.2, 4)) = 1.2

        [Header(Sunset Glow)]
        _SunsetDirection ("Sunset Direction", Vector) = (1, 0, 0, 0)
        [HDR] _GlowColor ("Glow Color", Color) = (1.6, 0.62, 0.22, 1)
        _GlowSpread ("Glow Spread", Range(0.5, 12)) = 3
        _GlowHeight ("Glow Height", Range(0.02, 0.6)) = 0.16

        [Header(Stars)]
        _StarDensity ("Star Density", Range(20, 300)) = 110
        _StarAmount ("Star Amount", Range(0, 1)) = 0.3
        _StarBrightness ("Star Brightness", Range(0, 8)) = 2.4
        _TwinkleSpeed ("Twinkle Speed", Range(0, 6)) = 1.6

        [Header(Moon)]
        _MoonDirection ("Moon Direction", Vector) = (-0.5, 0.6, 0.3, 0)
        [HDR] _MoonColor ("Moon Color", Color) = (1.5, 1.45, 1.3, 1)
        _MoonSize ("Moon Size", Range(0.005, 0.12)) = 0.035
        _MoonPhase ("Moon Phase", Range(0, 1)) = 0.55
        _MoonHalo ("Moon Halo", Range(0, 1)) = 0.3

        [Header(Clouds)]
        _CloudColor ("Cloud Color", Color) = (0.16, 0.12, 0.24, 1)
        [HDR] _CloudLitColor ("Cloud Lit Color", Color) = (1.25, 0.5, 0.3, 1)
        _CloudCoverage ("Cloud Coverage", Range(0, 1)) = 0.45
        _CloudScale ("Cloud Scale", Range(0.2, 6)) = 1.6
        _CloudSpeed ("Cloud Speed", Range(0, 0.2)) = 0.012
        _CloudHeight ("Cloud Height", Range(0.05, 1)) = 0.4
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Background"
            "Queue" = "Background"
            "PreviewType" = "Skybox"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "DuskSky"

            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex SkyVertex
            #pragma fragment SkyFragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ZenithColor;
                half4 _MidColor;
                half4 _HorizonColor;
                half4 _GroundColor;
                half _MidHeight;
                half _HorizonSharpness;
                float4 _SunsetDirection;
                half4 _GlowColor;
                half _GlowSpread;
                half _GlowHeight;
                half _StarDensity;
                half _StarAmount;
                half _StarBrightness;
                half _TwinkleSpeed;
                float4 _MoonDirection;
                half4 _MoonColor;
                half _MoonSize;
                half _MoonPhase;
                half _MoonHalo;
                half4 _CloudColor;
                half4 _CloudLitColor;
                half _CloudCoverage;
                half _CloudScale;
                half _CloudSpeed;
                half _CloudHeight;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings SkyVertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.direction = input.positionOS.xyz;
                return output;
            }

            float Hash31(float3 p)
            {
                p = frac(p * 0.1031);
                p += dot(p, p.zyx + 31.32);
                return frac((p.x + p.y) * p.z);
            }

            float3 Hash33(float3 p)
            {
                p = frac(p * float3(0.1031, 0.1030, 0.0973));
                p += dot(p, p.yxz + 33.33);
                return frac((p.xxy + p.yxx) * p.zyx);
            }

            float Hash21(float2 p)
            {
                float3 q = frac(float3(p.xyx) * 0.1031);
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            float ValueNoise(float2 p)
            {
                float2 cell = floor(p);
                float2 local = frac(p);
                local = local * local * (3.0 - 2.0 * local);
                float a = Hash21(cell);
                float b = Hash21(cell + float2(1.0, 0.0));
                float c = Hash21(cell + float2(0.0, 1.0));
                float d = Hash21(cell + float2(1.0, 1.0));
                return lerp(lerp(a, b, local.x), lerp(c, d, local.x), local.y);
            }

            float Fbm(float2 p)
            {
                float value = 0.0;
                float amplitude = 0.5;
                for (int i = 0; i < 4; i++)
                {
                    value += ValueNoise(p) * amplitude;
                    p = p * 2.03 + 17.1;
                    amplitude *= 0.5;
                }
                return value;
            }

            half Stars(float3 direction)
            {
                float3 scaled = direction * _StarDensity;
                float3 cell = floor(scaled);
                float3 local = frac(scaled) - 0.5;
                float3 random = Hash33(cell);
                float3 offset = (random - 0.5) * 0.7;
                float distanceToStar = length(local - offset);
                float exists = step(1.0 - _StarAmount * 0.25, Hash31(cell + 7.7));
                float size = lerp(0.035, 0.09, random.x * random.x);
                float core = smoothstep(size, 0.0, distanceToStar);
                float twinkle = 0.65 + 0.35 * sin(_Time.y * _TwinkleSpeed * (0.5 + random.y) + random.z * 6.2831);
                return core * exists * twinkle * (0.35 + random.y * 0.65);
            }

            half4 SkyFragment(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);
                float height = direction.y;
                float up = saturate(height);

                half3 sky = lerp(_HorizonColor.rgb, _MidColor.rgb, pow(saturate(up / _MidHeight), _HorizonSharpness));
                sky = lerp(sky, _ZenithColor.rgb, smoothstep(_MidHeight, 1.0, up));

                float3 sunsetDirection = normalize(float3(_SunsetDirection.x, 0.0, _SunsetDirection.z));
                float2 horizontal = normalize(direction.xz + 0.00001);
                float facing = saturate(dot(horizontal, sunsetDirection.xz) * 0.5 + 0.5);
                float glowBand = exp(-abs(height) / _GlowHeight);
                float glow = pow(abs(facing), _GlowSpread) * glowBand;
                sky += _GlowColor.rgb * glow;
                sky += _GlowColor.rgb * pow(abs(facing), _GlowSpread * 0.35) * exp(-up / (_GlowHeight * 3.5)) * 0.18;

                float skyMask = smoothstep(0.0, 0.25, up);
                half starFade = skyMask * saturate(1.0 - glow * 2.5) * smoothstep(0.05, 0.5, up);
                sky += Stars(direction) * _StarBrightness * starFade;

                float3 moonDirection = normalize(_MoonDirection.xyz);
                float moonAngle = acos(clamp(dot(direction, moonDirection), -1.0, 1.0));
                float moonDisc = smoothstep(_MoonSize, _MoonSize * 0.86, moonAngle);
                float3 moonRight = normalize(cross(float3(0.0, 1.0, 0.0), moonDirection));
                float3 shadowDirection = normalize(moonDirection + moonRight * _MoonSize * lerp(0.0, 2.2, _MoonPhase));
                float shadowAngle = acos(clamp(dot(direction, shadowDirection), -1.0, 1.0));
                float shadowDisc = smoothstep(_MoonSize * 1.02, _MoonSize * 0.9, shadowAngle);
                float moon = moonDisc * saturate(1.0 - shadowDisc);
                float halo = exp(-moonAngle / (_MoonSize * 5.0)) * _MoonHalo;
                sky += _MoonColor.rgb * (moon + halo * 0.35) * step(0.0, height);

                float2 cloudUV = direction.xz / (up + _CloudHeight) * _CloudScale + _Time.y * _CloudSpeed;
                float cloudNoise = Fbm(cloudUV);
                float cloud = smoothstep(1.0 - _CloudCoverage, 1.0 - _CloudCoverage + 0.35, cloudNoise + 0.2);
                cloud *= smoothstep(0.02, 0.2, up) * (1.0 - smoothstep(0.35, 0.8, up));
                half3 cloudColor = lerp(_CloudColor.rgb, _CloudLitColor.rgb, pow(facing, 2.0) * saturate(1.0 - up * 2.2));
                sky = lerp(sky, cloudColor, cloud * 0.85);

                half3 ground = lerp(_GroundColor.rgb, sky, exp(min(height, 0.0) * 14.0));
                half3 color = lerp(ground, sky, step(0.0, height));

                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}

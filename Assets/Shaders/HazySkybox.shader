Shader "Custom/HazySkybox"
{
    Properties
    {
        _ZenithColor   ("Zenith Color",   Color) = (0.56, 0.65, 0.72, 1)
        _HorizonColor  ("Horizon Color",  Color) = (0.91, 0.93, 0.95, 1)
        _GroundColor   ("Ground Color",   Color) = (0.55, 0.60, 0.64, 1)
        _GradientPower ("Gradient Power", Range(0.1, 3)) = 0.6
        _HorizonBlend  ("Below-Horizon Blend", Range(0.05, 1)) = 0.35

        _CloudColor    ("Cloud Color",    Color) = (0.95, 0.97, 1, 1)
        _CloudScale    ("Cloud Scale",    Range(0.2, 6)) = 1.5
        _CloudStrength ("Cloud Strength", Range(0, 1)) = 0.35
        _CloudSoftness ("Cloud Softness", Range(0.05, 1)) = 0.6
        _CloudSpeed    ("Cloud Speed",    Range(0, 0.1)) = 0.005

        _GlowColor     ("Glow Color",     Color) = (1, 1, 1, 1)
        _GlowDirection ("Glow Direction (xyz)", Vector) = (0.3, 0.25, 0.9, 0)
        _GlowPower     ("Glow Tightness", Range(1, 64)) = 6
        _GlowIntensity ("Glow Intensity", Range(0, 2)) = 0.35

        _Exposure      ("Exposure",       Range(0.2, 2)) = 1
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _ZenithColor, _HorizonColor, _GroundColor;
            half _GradientPower, _HorizonBlend;
            fixed4 _CloudColor;
            half _CloudScale, _CloudStrength, _CloudSoftness, _CloudSpeed;
            fixed4 _GlowColor;
            float4 _GlowDirection;
            half _GlowPower, _GlowIntensity;
            half _Exposure;

            struct appdata { float4 vertex : POSITION; };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float vnoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = hash21(i);
                float b = hash21(i + float2(1, 0));
                float c = hash21(i + float2(0, 1));
                float d = hash21(i + float2(1, 1));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float fbm(float2 p)
            {
                float v = 0.0;
                float a = 0.5;
                for (int i = 0; i < 5; i++)
                {
                    v += a * vnoise(p);
                    p = p * 2.03 + 17.1;
                    a *= 0.5;
                }
                return v;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float h = d.y;

                // Vertical gradient: horizon -> zenith, with a soft fade below the horizon
                float up = pow(saturate(h), _GradientPower);
                float3 col = lerp(_HorizonColor.rgb, _ZenithColor.rgb, up);
                float down = saturate(-h / _HorizonBlend);
                col = lerp(col, _GroundColor.rgb, down);

                // Soft wispy clouds projected onto a plane above the viewer
                float2 uv = d.xz / (abs(h) + 0.25) * _CloudScale;
                uv += _Time.y * _CloudSpeed;
                float n = fbm(uv);
                n = smoothstep(0.5 - _CloudSoftness * 0.5, 0.5 + _CloudSoftness * 0.5, n);
                float cloudFade = smoothstep(0.0, 0.35, h);   // fade into haze at the horizon
                col = lerp(col, _CloudColor.rgb, n * _CloudStrength * cloudFade);

                // Broad diffuse glow where the hidden sun sits (no sun disc)
                float3 gd = normalize(_GlowDirection.xyz);
                float glow = pow(saturate(dot(d, gd)), _GlowPower);
                col += _GlowColor.rgb * glow * _GlowIntensity;

                return fixed4(col * _Exposure, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}

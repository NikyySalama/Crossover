Shader "Crossover/Rain Curtain"
{
    Properties { _Intensity ("Shower intensity", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+100" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; };
            CBUFFER_START(UnityPerMaterial)
            float4 _IntersectionCenter;
            float _Intensity;
            float _WeatherTime;
            CBUFFER_END
            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }
            float Noise(float2 p)
            {
                float2 cell = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                float4 n = frac(sin(float4(dot(cell,float2(127.1,311.7)), dot(cell+float2(1,0),float2(127.1,311.7)),
                    dot(cell+float2(0,1),float2(127.1,311.7)), dot(cell+1,float2(127.1,311.7)))) * 43758.5453);
                return lerp(lerp(n.x,n.y,f.x),lerp(n.z,n.w,f.x),f.y);
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float3 ray = input.positionWS - _WorldSpaceCameraPos;
                if (ray.y >= -0.0001) return 0;
                float t = (_IntersectionCenter.y - _WorldSpaceCameraPos.y) / ray.y;
                float2 ground = (_WorldSpaceCameraPos + ray * t - _IntersectionCenter.xyz).xz;
                float2 drift = float2(_WeatherTime * 0.12, -_WeatherTime * 0.08);
                float broad = Noise(ground * 0.23 + drift);
                float detail = Noise(ground * 0.61 - drift * 1.3);
                // A continuous bank across roads AND houses; no rectangular street masks.
                // Low-frequency distortion prevents a perfect circular boundary as it drifts.
                float radius = length(ground) + (broad - 0.5) * 1.4;
                float gradient = smoothstep(0, 11, max(0,radius));
                float cloud = 0.77 + broad * 0.25 + detail * 0.12;
                float alpha = _Intensity * (0.045 + gradient * 0.62) * cloud;
                return half4(0.53,0.61,0.67,min(alpha,0.72));
            }
            ENDHLSL
        }
    }
}

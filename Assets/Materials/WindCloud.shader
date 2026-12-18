Shader "Crossover/Wind Cloud"
{
    Properties { _Fade ("Opacity",Range(0,1)) = 1 _Seed ("Shape variation",Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+50" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            CBUFFER_START(UnityPerMaterial)
            float _Fade;
            float _Seed;
            CBUFFER_END
            V Vert(A input) { V o; o.positionCS=TransformObjectToHClip(input.positionOS.xyz);o.uv=input.uv;return o; }
            float Puff(float2 p,float2 center,float2 radius) { return length((p-center)/radius); }
            half4 Frag(V input) : SV_Target
            {
                float2 p=input.uv*2-1;
                float shift=sin(_Seed)*0.06;
                float d=Puff(p,float2(-0.55,-0.13),float2(0.34,0.43));
                d=min(d,Puff(p,float2(-0.25,0.08+shift),float2(0.38,0.62)));
                d=min(d,Puff(p,float2(0.16,0.14-shift),float2(0.42,0.64)));
                d=min(d,Puff(p,float2(0.55,-0.13),float2(0.34,0.45)));
                d=min(d,Puff(p,float2(0,-0.22),float2(0.62,0.38)));
                float cloudNoise=sin(p.x*19+_Seed)*sin(p.y*17-_Seed)*0.015;
                float alpha=(1-smoothstep(0.84,1.04,d+cloudNoise))*_Fade*0.97;
                float volume=sqrt(saturate(1-d*d));
                float light=saturate(0.44+0.34*volume+0.16*input.uv.y);
                return half4(half3(0.94,0.96,1)*light,alpha);
            }
            ENDHLSL
        }
    }
}

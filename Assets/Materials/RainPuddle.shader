Shader "Crossover/Rain Puddle"
{
 Properties {
  _BaseColor ("Water tint", Color) = (0.18,0.25,0.3,0.9)
  _ReflectionStrength ("Reflection strength", Range(0,1)) = 0.3
  _PlanarReflection ("Planar reflection", 2D) = "black" {}
  _ReflectionReady ("Captured reflection", Float) = 0
  _RippleStrength ("Rain ripple highlights", Range(0,2)) = 1
 }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
  Pass {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma target 3.0
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
   #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
   #define _SURFACE_TYPE_TRANSPARENT 1
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
   TEXTURE2D(_PlanarReflection);
   SAMPLER(sampler_PlanarReflection);
   struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
   struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 positionWS : TEXCOORD1; };
   CBUFFER_START(UnityPerMaterial)
    half4 _BaseColor;
    half _ReflectionStrength;
    float _ReflectionReady;
    float _RippleStrength;
   CBUFFER_END
   Varyings Vert(Attributes input) {
    Varyings o;
    o.positionCS=TransformObjectToHClip(input.positionOS.xyz);
    o.uv=input.uv;
    o.positionWS=TransformObjectToWorld(input.positionOS.xyz);
    return o;
   }
   half3 WaterHighlight(Light light,float3 normal,float3 view) {
    float specular=pow(saturate(dot(normal,normalize(view+light.direction))),128);
    return light.color*light.distanceAttenuation*light.shadowAttenuation*specular*0.95*half3(0.82,0.91,1);
   }
   half4 Frag(Varyings input) : SV_Target {
    float2 p=input.uv*2-1, world=input.positionWS.xz;
    float seed=dot(TransformObjectToWorld(float3(0,0,0)).xz,float2(2.37,5.19));
    float shape=length(p)+sin(p.x*5+p.y*3+seed)*0.12+sin(p.y*7-p.x*2+seed*1.7)*0.045;
    float aa=max(fwidth(shape),0.007);
    float edge=1-smoothstep(0.77-aa,0.77+aa,shape);
    float2 slope=float2(sin(world.x*5+world.y*2+_Time.y),cos(world.y*6-world.x*2+_Time.y*1.2))*0.018;
    float rings=0;
    // Derivatives must be taken before floor/frac split the world into droplet cells.
    // Per-cell distance derivatives jump at cell borders and draw a dotted grid.
    float ringWidth=max(length(fwidth(world*2.3))*0.65,0.012);
    float2 tile=floor(world*2.3), local=frac(world*2.3);
    for(int i=-1;i<=1;i++) for(int j=-1;j<=1;j++) {
     float2 cell=tile+float2(i,j);
     float hash=frac(sin(dot(cell,float2(127.1,311.7)))*43758.5453);
     float2 center=float2(i,j)+float2(0.2+hash*0.6,0.2+frac(hash*17.3)*0.6);
     float phase=frac(_Time.y*0.95+hash*7);
     float2 delta=local-center;
     float distance=length(delta), band=distance-phase*0.38;
     float envelope=(1-smoothstep(0.025,0.12,abs(band)))*(1-phase);
     slope+=delta/max(distance,0.001)*sin(band*65)*envelope*0.075;
     float arc=saturate(0.3+dot(delta/max(distance,0.001),float2(0.7,0.4)));
     rings+=(1-smoothstep(ringWidth,ringWidth*2,abs(band)))*pow(1-phase,1.5)*arc;
    }
    float3 normal=normalize(float3(slope.x,1,slope.y));
    float3 view=GetWorldSpaceNormalizeViewDir(input.positionWS);
    float2 screenUV=GetNormalizedScreenSpaceUV(input.positionCS);
    half3 asphalt=SampleSceneColor(saturate(screenUV+slope*0.008));
    half3 reflected=SAMPLE_TEXTURE2D(_PlanarReflection,sampler_PlanarReflection,saturate(screenUV+slope*0.018)).rgb;
    // Soften only bright reflected stars/lights, preserving the accepted water body.
    float reflectedLuminance=dot(reflected,half3(0.2126,0.7152,0.0722));
    float brightReflection=saturate((reflectedLuminance-0.12)*3);
    reflected=lerp(reflected,reflected*half3(0.62,0.72,0.8),brightReflection);
    float fresnel=0.15+pow(1-saturate(dot(view,normal)),4)*0.65;
    float reflectionWeight=saturate(_ReflectionStrength+fresnel)*_ReflectionReady;
    half3 water=lerp(asphalt*0.93,reflected*1.15,reflectionWeight);
    // Small silver arcs and a broken meniscus read as water at the gameplay distance.
    float rim=(1-smoothstep(0.012,0.05,abs(shape-0.75)))*pow(saturate(dot(normalize(p+0.0001),normalize(float2(-0.6,0.8)))),4);
    water+=half3(0.035,0.055,0.075)*rings*_RippleStrength;
    water+=half3(0.04,0.065,0.09)*rim;
    water+=WaterHighlight(GetMainLight(),normal,view);
    #if defined(_ADDITIONAL_LIGHTS) || defined(_ADDITIONAL_LIGHTS_VERTEX)
    InputData inputData=(InputData)0;
    inputData.positionWS=input.positionWS;
    inputData.normalizedScreenSpaceUV=screenUV;
    uint pixelLightCount=GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(pixelLightCount)
     water+=WaterHighlight(GetAdditionalLight(lightIndex,input.positionWS,half4(1,1,1,1)),normal,view);
    LIGHT_LOOP_END
    #endif
    return half4(water,edge*_BaseColor.a);
   }
   ENDHLSL
  }
 }
}

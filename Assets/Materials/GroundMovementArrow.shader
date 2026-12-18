Shader "Crossover/Ground Movement Arrow"
{
    Properties
    {
        [MainColor] _BaseColor ("Arrow Color", Color) = (0, 0.76, 1, 1)
        _OutlineColor ("Outline Tint (Alpha = Strength)", Color) = (0.012, 0.035, 0.10, 0)
        _Opacity ("Opacity", Range(0,1)) = 1
        _ShadowIntensity ("Received Shadow Strength", Range(0,1)) = 0.95
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Name "LitGroundChevron"
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fog

            // Transparent ground paint samples shadow maps at its world position.
            #define _SURFACE_TYPE_TRANSPARENT 1
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _OutlineColor;
                half _Opacity;
                half _ShadowIntensity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half fill : TEXCOORD2;
                half fogFactor : TEXCOORD3;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                VertexPositionInputs position = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = position.positionCS;
                output.positionWS = position.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.fill = input.color.r;
                output.fogFactor = ComputeFogFactor(position.positionCS.z);
                return output;
            }

            half3 DiffuseLight(Light light, half3 normalWS)
            {
                #if defined(_LIGHT_LAYERS)
                if (!IsMatchingLightLayer(light.layerMask, GetMeshRenderingLayer())) return 0;
                #endif
                half shadow = lerp(1, light.shadowAttenuation, _ShadowIntensity);
                return light.color * (light.distanceAttenuation * shadow * saturate(dot(normalWS, light.direction)));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half alpha = saturate(_Opacity * _BaseColor.a);
                clip(alpha - 0.0001h);
                half3 normalWS = normalize(input.normalWS);
                // The rim is part of a solid mesh. Its alpha controls the tint, not a hole
                // in the object: zero restores the fill color on the entire bevel.
                half outlineStrength = (1 - input.fill) * saturate(_OutlineColor.a);
                half3 albedo = lerp(_BaseColor.rgb, _OutlineColor.rgb, outlineStrength);
                half4 shadowMask = half4(1,1,1,1);
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                half3 lighting = max(SampleSH(normalWS), 0);
                lighting += DiffuseLight(GetMainLight(shadowCoord, input.positionWS, shadowMask), normalWS);

                #if defined(_ADDITIONAL_LIGHTS) || defined(_ADDITIONAL_LIGHTS_VERTEX)
                // Sample small street/head lights per pixel even on vertex-light quality settings.
                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                uint pixelLightCount = GetAdditionalLightsCount();
                #if USE_CLUSTER_LIGHT_LOOP
                [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
                {
                    CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK
                    lighting += DiffuseLight(GetAdditionalLight(lightIndex, input.positionWS, shadowMask), normalWS);
                }
                #endif
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    lighting += DiffuseLight(GetAdditionalLight(lightIndex, input.positionWS, shadowMask), normalWS);
                LIGHT_LOOP_END
                #endif

                // Matte, uniformly colored faces: no emission, white rim, gradient or painted shadow.
                half3 color = MixFog(albedo * lighting, input.fogFactor);
                return half4(color, alpha);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _OutlineColor;
                half _Opacity;
                half _ShadowIntensity;
            CBUFFER_END
            float3 _LightDirection;
            float3 _LightPosition;
            struct ShadowAttributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct ShadowVaryings { float4 positionCS : SV_POSITION; };

            ShadowVaryings ShadowVert(ShadowAttributes input)
            {
                ShadowVaryings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 lightDirection = normalize(_LightPosition - positionWS);
                #else
                float3 lightDirection = _LightDirection;
                #endif
                output.positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirection));
                output.positionCS = ApplyShadowClamping(output.positionCS);
                return output;
            }

            half4 ShadowFrag(ShadowVaryings input) : SV_Target
            {
                // Dither only the shadow map during fades, keeping it synchronized with the marker.
                half alpha = saturate(_Opacity * _BaseColor.a);
                clip(alpha - 0.0001h);
                clip(alpha - InterleavedGradientNoise(input.positionCS.xy, 0));
                return 0;
            }
            ENDHLSL
        }
    }
}

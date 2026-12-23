// Shows a texture multiplied by the light that was baked into the vertex colours of the maze (see MazeLighting).
// The baked light also stores the direction the torch light mostly comes from, so the normal map can make the
// stone catch the light on its bumps. No real-time lights are used, so it is very cheap, which matters in VR.
Shader "Navigation/BakedLit"
{
    Properties
    {
        _BaseMap("Texture", 2D) = "white" {}
        _BaseColor("Tint", Color) = (1, 1, 1, 1)
        _BumpMap("Normal map", 2D) = "bump" {}
        _BumpScale("Relief strength", Range(0, 2)) = 1
        _OcclusionMap("Ambient occlusion map", 2D) = "white" {}
        _OcclusionStrength("Ambient occlusion strength", Range(0, 1)) = 1
        _Saturation("Saturation of the texture", Range(0, 1)) = 1
        _LightScale("Light scale (must match MazeLighting.StoredLightScale)", Float) = 2
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "BakedLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_BumpMap);
            SAMPLER(sampler_BumpMap);
            TEXTURE2D(_OcclusionMap);
            SAMPLER(sampler_OcclusionMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half _BumpScale;
                half _OcclusionStrength;
                half _Saturation;
                half _LightScale;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
                float3 lightDirectionOS : TEXCOORD1;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 lightDirectionTS : TEXCOORD1;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.color = input.color;

                // The light direction, turned into the space of the normal map (its length says how clear the direction is)
                float3 bitangent = cross(input.normalOS, input.tangentOS.xyz) * input.tangentOS.w;
                output.lightDirectionTS = half3(
                    dot(input.lightDirectionOS, input.tangentOS.xyz),
                    dot(input.lightDirectionOS, bitangent),
                    dot(input.lightDirectionOS, input.normalOS));
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half3 stone = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).rgb;
                half grey = dot(stone, half3(0.299, 0.587, 0.114));
                half3 albedo = lerp(grey.xxx, stone, _Saturation) * _BaseColor.rgb;

                half occlusion = lerp(1, SAMPLE_TEXTURE2D(_OcclusionMap, sampler_OcclusionMap, input.uv).r, _OcclusionStrength);

                // Relief: how much light a bump catches compared with a flat surface
                half3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv), _BumpScale);
                half directionality = saturate(length(input.lightDirectionTS));
                half3 lightTS = input.lightDirectionTS / max(length(input.lightDirectionTS), 0.0001);
                half bumpy = 0.15 + 0.85 * saturate(dot(normalTS, lightTS));
                half flat = 0.15 + 0.85 * saturate(lightTS.z);
                half relief = lerp(1, clamp(bumpy / flat, 0.2, 1.8), directionality);

                return half4(albedo * occlusion * relief * input.color.rgb * _LightScale, 1);
            }
            ENDHLSL
        }
    }
}

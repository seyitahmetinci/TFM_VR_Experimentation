// For the props of the maze (statues, barrels, doors...). The walls get their light per vertex, but a prop is a separate
// model, so it gets the baked light of the place where it stands: one colour and one main direction, set from code
// for every renderer (see MazeLighting.SampleLight). Normal map, ambient occlusion, roughness and metal come from the
// textures, so a prop reacts to the torch light like a real object. No real-time lights are used.
Shader "Navigation/BakedProp"
{
    Properties
    {
        _BaseMap("Colour", 2D) = "white" {}
        _BaseColor("Tint", Color) = (1, 1, 1, 1)
        _BumpMap("Normal map", 2D) = "bump" {}
        _ArmMap("AO (red), roughness (green), metal (blue)", 2D) = "white" {}
        [HDR] _EmissionColor("Emission", Color) = (0, 0, 0, 1)
        _AmbientColor("Ambient light", Color) = (0.06, 0.07, 0.11, 1)
        _LightColor("Torch light colour", Color) = (0, 0, 0, 1)
        _LightDirection("Torch light direction (xyz), how clear it is is the length", Vector) = (0, 1, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "BakedProp"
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
            TEXTURE2D(_ArmMap);
            SAMPLER(sampler_ArmMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _EmissionColor;
                half4 _AmbientColor;
                half4 _LightColor;
                half4 _LightDirection;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 tangentOS : TANGENT;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                half3 normalWS : TEXCOORD2;
                half4 tangentWS : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                VertexPositionInputs positions = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normals = GetVertexNormalInputs(input.normalOS, input.tangentOS);
                output.positionCS = positions.positionCS;
                output.positionWS = positions.positionWS;
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.normalWS = normals.normalWS;
                output.tangentWS = half4(normals.tangentWS, input.tangentOS.w * GetOddNegativeScale());
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4 baseSample = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
                half3 albedo = baseSample.rgb * _BaseColor.rgb;
                half3 arm = SAMPLE_TEXTURE2D(_ArmMap, sampler_ArmMap, input.uv).rgb;
                half occlusion = arm.r;
                half roughness = max(arm.g, 0.05h);
                half metal = arm.b;

                half3 normalTS = UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv));
                half3 bitangent = cross(input.normalWS, input.tangentWS.xyz) * input.tangentWS.w;
                half3 normalWS = normalize(mul(normalTS, half3x3(input.tangentWS.xyz, bitangent, input.normalWS)));

                half3 lightDir = _LightDirection.xyz;
                half directionality = saturate(length(lightDir));
                lightDir = lightDir / max(length(lightDir), 0.0001h);

                // Diffuse: soft wrap, so the dark side is not black. A light with no clear direction acts like ambient light.
                half wrapped = saturate((dot(normalWS, lightDir) + 0.3h) / 1.3h);
                half3 light = _LightColor.rgb * lerp(0.6h, wrapped, directionality);

                half3 diffuseColor = albedo * (1.0h - metal * 0.85h);
                half3 color = diffuseColor * (_AmbientColor.rgb + light) * occlusion;

                // Highlights: torch light glinting on varnish, brass and iron
                half3 viewDir = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half3 halfDir = normalize(lightDir + viewDir);
                half smoothness = 1.0h - roughness;
                half power = lerp(6.0h, 220.0h, smoothness * smoothness);
                half3 specularColor = lerp(half3(0.04h, 0.04h, 0.04h), albedo, metal);
                half3 specular = specularColor * pow(saturate(dot(normalWS, halfDir)), power) * smoothness * 2.0h
                    * _LightColor.rgb * directionality * saturate(dot(normalWS, lightDir) * 4.0h);

                return half4(color + specular * occlusion + _EmissionColor.rgb, 1);
            }
            ENDHLSL
        }
    }
}

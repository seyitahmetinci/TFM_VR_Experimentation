// Round, soft sparks for the particles that rise from a portal pad (no texture: the round shape is drawn from the UV).
Shader "Room/PortalSparks"
{
    Properties
    {
        [HDR] _Color ("Colour", Color) = (0, 0.83, 1, 1)
        _Intensity ("Intensity", Range(0, 3)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Intensity;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float distanceFromCentre = length(input.uv - 0.5) * 2.0;
                float softness = saturate(1.0 - distanceFromCentre);
                softness *= softness;

                // The particle's own colour and alpha (fade in and out over its life) tint the spark
                float3 colour = input.color.rgb * _Color.rgb * input.color.a;
                return float4(colour * softness * _Intensity, 1.0);
            }
            ENDHLSL
        }
    }
}

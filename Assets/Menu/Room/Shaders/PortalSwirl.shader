// The swirling disc in the middle of a portal pad: two arms turning against each other,
// a bright core and a thin rim. Meant for a flat Unity cylinder (radius 0.5), seen from above.
Shader "Room/PortalSwirl"
{
    Properties
    {
        [HDR] _Color ("Colour", Color) = (0, 0.83, 1, 1)
        _Intensity ("Intensity", Range(0, 3)) = 1
        _Speed ("Turning speed", Float) = 0.5
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Intensity;
                float _Speed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionOS = input.positionOS.xyz;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                // Position on the disc: 0 in the centre, 1 at the edge
                float2 p = input.positionOS.xz * 2.0;
                float radius = length(p);
                float angle = atan2(p.y, p.x);
                float time = _Time.y * _Speed;

                float armsA = 0.5 + 0.5 * sin(angle * 3.0 + radius * 9.0 - time * 2.0);
                float armsB = 0.5 + 0.5 * sin(angle * 5.0 - radius * 6.0 + time * 1.3);
                float swirl = pow(armsA * armsB, 1.5);

                float core = exp(-radius * 3.0);
                float rim = smoothstep(0.80, 0.92, radius) * (1.0 - smoothstep(0.92, 1.0, radius));

                float glow = swirl * (0.3 + 0.7 * (1.0 - radius)) + core * 0.5 + rim * 0.7;

                // Capped at the pad's colour, so the disc keeps its hue; only the brightest spots lift toward white
                float brightness = saturate(glow * _Intensity);
                float3 colour = _Color.rgb * (0.08 + 0.92 * brightness) + 0.25 * brightness * brightness;
                return float4(colour, 1.0);
            }
            ENDHLSL
        }
    }
}

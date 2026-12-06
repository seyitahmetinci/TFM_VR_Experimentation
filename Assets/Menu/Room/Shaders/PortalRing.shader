// The glowing border of a portal pad: a thin bright ring with a soft halo, and a few brighter
// stretches that run slowly round it. Meant for a flat Unity quad, seen from above.
// Added on top of the picture (additive), so it only ever adds light and never hides the pad.
Shader "Room/PortalRing"
{
    Properties
    {
        [HDR] _Color ("Colour", Color) = (0, 0.83, 1, 1)
        _Intensity ("Intensity", Range(0, 3)) = 1
        _Radius ("Ring radius (0 = centre, 1 = edge of the quad)", Range(0.1, 1)) = 0.92
        _Width ("Ring width", Range(0.005, 0.2)) = 0.035
        _Speed ("Running speed", Float) = 0.6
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
                float _Radius;
                float _Width;
                float _Speed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                // Position on the quad: 0 in the centre, 1 at the middle of an edge
                float2 p = (input.uv - 0.5) * 2.0;
                float radius = length(p);
                float angle = atan2(p.y, p.x);
                float time = _Time.y * _Speed;

                float offset = abs(radius - _Radius);

                // A sharp bright band, and a wider soft halo around it
                float band = exp(-pow(offset / _Width, 2.0));
                float halo = exp(-offset / (_Width * 4.0)) * 0.35;

                // Bright stretches running round the ring, on top of a steady glow
                float runners = 0.5 + 0.5 * sin(angle * 6.0 - time * 6.2831853);
                float strength = (band + halo) * (0.55 + 0.45 * runners);

                // The brightest part of the band lifts a little toward white, so it looks like a hot light
                float3 colour = _Color.rgb * strength * _Intensity + 0.2 * band * band * _Intensity;
                return float4(colour, 1.0);
            }
            ENDHLSL
        }
    }
}

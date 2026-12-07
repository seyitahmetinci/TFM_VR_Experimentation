// The Room's portal beam (Assets/Menu/Room/Shaders/PortalBeam.shader) made for a bright sky.
// The Room version adds light, which disappears against a pale background; this one paints over it.
Shader "ObstacleCourse/PortalBeamDaylight"
{
    Properties
    {
        [HDR] _Color ("Colour", Color) = (0, 0.6, 1, 1)
        _Intensity ("Intensity", Range(0, 3)) = 1
        _Streaks ("Streaks around the column", Float) = 12
        _Speed ("Rising speed", Float) = 0.5
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Intensity;
                float _Streaks;
                float _Speed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewDirWS : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(positionWS);
                output.positionOS = input.positionOS.xyz;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.viewDirWS = GetWorldSpaceViewDir(positionWS);
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                // 0 at the bottom of the cylinder, 1 at the top
                float height = saturate(input.positionOS.y * 0.5 + 0.5);
                // Angle around the column; whole numbers of streaks keep the seam invisible
                float angle = atan2(input.positionOS.z, input.positionOS.x);

                float streaks = 0.5 + 0.5 * sin(angle * round(_Streaks));
                float rising = 0.5 + 0.5 * sin(height * 14.0 - _Time.y * _Speed * 6.0 + angle * 2.0);
                float pattern = lerp(0.5, 1.0, streaks * rising);

                // Strong at the pad, gone at the top; the base fades in so it has no hard edge
                float fade = (1.0 - height) * smoothstep(0.0, 0.06, height);

                // Soft edges, so the column looks like light and not like a tube
                float facing = saturate(dot(normalize(input.normalWS), normalize(input.viewDirWS)));
                float soft = smoothstep(0.0, 0.7, facing);

                return float4(_Color.rgb, saturate(_Intensity * pattern * fade * soft));
            }
            ENDHLSL
        }
    }
}

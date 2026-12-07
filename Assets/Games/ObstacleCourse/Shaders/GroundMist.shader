// A sea of mist far below: it thickens quickly under its surface and thins out quickly above it. It is drawn
// over the whole view and works out, for every pixel, how much mist the line of sight passes through.
Shader "ObstacleCourse/GroundMist"
{
    Properties
    {
        _Colour ("Mist colour", Color) = (0.74, 0.78, 0.85, 1)
        _Density ("Density at the surface", Float) = 0.05
        _Falloff ("How quickly it thins going up", Float) = 0.07
        _SurfaceHeight ("Height of the surface of the mist", Float) = -145
        _MaxAmount ("Most it can hide", Range(0, 1)) = 0.93
        _PatchSize ("Size of the cloud patches in metres", Float) = 40
        _Patchiness ("How patchy it is", Range(0, 1)) = 0.8
        _Drift ("Drift in metres per second (x, z)", Vector) = (0.7, 0.3, 0, 0)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent-100" "RenderType" = "Transparent" }

        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            struct Attributes
            {
                uint vertexID : SV_VertexID;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _Colour;
                float4 _Drift;
                float _Density;
                float _Falloff;
                float _SurfaceHeight;
                float _MaxAmount;
                float _PatchSize;
                float _Patchiness;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
                return output;
            }

            float Random(float2 cell)
            {
                return frac(sin(dot(cell, float2(127.1, 311.7))) * 43758.5453);
            }

            float Noise(float2 p)
            {
                float2 cell = floor(p);
                float2 t = smoothstep(0.0, 1.0, frac(p));
                return lerp(lerp(Random(cell), Random(cell + float2(1, 0)), t.x),
                            lerp(Random(cell + float2(0, 1)), Random(cell + float2(1, 1)), t.x), t.y);
            }

            float Clouds(float2 p)
            {
                return Noise(p) * 0.57 + Noise(p * 2.13 + 7.7) * 0.29 + Noise(p * 4.31 + 3.1) * 0.14;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.positionCS.xy / _ScaledScreenParams.xy;
                #if UNITY_REVERSED_Z
                    float depth = SampleSceneDepth(uv);
                #else
                    float depth = lerp(UNITY_NEAR_CLIP_VALUE, 1, SampleSceneDepth(uv));
                #endif
                float3 surface = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);

                float3 ray = surface - _WorldSpaceCameraPos;
                float dist = length(ray);
                float3 dir = ray / max(dist, 0.001);

                // Mist whose density falls off exponentially with height, summed along the ray
                float atCamera = _Density * exp(-_Falloff * (_WorldSpaceCameraPos.y - _SurfaceHeight));
                float climb = _Falloff * dir.y * dist;
                float average = abs(climb) > 0.001 ? (1.0 - exp(-climb)) / climb : 1.0;
                float thickness = atCamera * dist * average;

                // Break the surface into drifting patches, where the ray goes down through it
                float layer = _SurfaceHeight;
                float below = saturate((layer + 15.0 - surface.y) / 15.0);
                if (below > 0.0 && dir.y < -0.001)
                {
                    float3 crossing = _WorldSpaceCameraPos + dir * ((layer - _WorldSpaceCameraPos.y) / dir.y);
                    float2 p = (crossing.xz + _Drift.xy * _Time.y) / _PatchSize;
                    float patches = saturate((Clouds(p) - 0.35) * 3.0) * 2.2;
                    thickness *= lerp(1.0, patches, _Patchiness * below);
                }

                float amount = min(1.0 - exp(-thickness), _MaxAmount);
                return half4(_Colour.rgb, amount);
            }
            ENDHLSL
        }
    }
}

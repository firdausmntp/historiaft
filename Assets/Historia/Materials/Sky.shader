Shader "Historia/Langit"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" }
        Pass
        {
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            float4 _ShadowEllipse;
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; };
            Varyings Vert(float4 pos:POSITION, float2 uv:TEXCOORD0)
            {
                Varyings o;
                o.positionCS = float4(uv * 2 - 1, 0, 1);
                o.uv = uv;
                #if UNITY_UV_STARTS_AT_TOP
                    o.positionCS.y *= _ProjectionParams.x;
                #endif
                return o;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.uv;
                // Fine drafting grid, measured in screen pixels so it stays still during orbit.
                float2 px = (p - 0.5) * _ScreenParams.xy;
                float pitch = max(44.0, min(_ScreenParams.x, _ScreenParams.y) / 14.0);
                float2 grid = abs(frac(px / pitch + 0.5) - 0.5) * pitch;
                float2 major = abs(frac(px / (4.0 * pitch) + 0.5) - 0.5) * (4.0 * pitch);
                float gridLine = 1.0 - smoothstep(0.0, 1.1, min(grid.x, grid.y));
                float tick = (1.0 - smoothstep(0.0, 1.5, min(major.x, major.y)))
                           * (1.0 - smoothstep(3.5, 5.0, max(major.x, major.y)));
                float3 paper = float3(0.961, 0.953, 0.928);
                float3 color = lerp(paper, float3(0.32, 0.415, 0.45), .10 * gridLine + .22 * tick);
                float2 relative = (p - _ShadowEllipse.xy) / max(_ShadowEllipse.zw, 0.001);
                color *= 1 - 0.23 * exp(-2.3 * dot(relative,relative));
                #ifndef UNITY_COLORSPACE_GAMMA
                    color = SRGBToLinear(color);
                #endif
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}

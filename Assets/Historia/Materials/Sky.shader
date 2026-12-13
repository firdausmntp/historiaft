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
                float x = p.x * _ScreenParams.x / _ScreenParams.y;
                float horizon = _ScreenParams.x > _ScreenParams.y ? 0.33 : 0.575;
                float y = p.y - horizon;
                float3 color = lerp(float3(0.98,0.975,0.922), float3(0.585,0.83,0.968), smoothstep(-0.035,0.52,y));
                float ridge = 0.047 * sin(10*x+1) + 0.014 * cos(35*x) + 0.008 * sin(74*x);
                float nearRidge = 0.038 * cos(17*x+1) + 0.01 * sin(62*x);
                color = lerp(color,float3(0.74,0.862,0.902),1-smoothstep(ridge,ridge+0.003,y));
                color = lerp(color,float3(0.60,0.781,0.825),1-smoothstep(nearRidge,nearRidge+0.003,y+0.057));
                color = lerp(color,float3(0.888,0.953,0.97),1-smoothstep(-0.30,0.03,y));
                float2 relative = (p - _ShadowEllipse.xy) / max(_ShadowEllipse.zw, 0.001);
                color *= 1 - 0.28 * exp(-2.3 * dot(relative,relative));
                #ifndef UNITY_COLORSPACE_GAMMA
                    color = SRGBToLinear(color);
                #endif
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}

Shader "Historia/Diorama"
{
    Properties { [HideInInspector] _Construction ("Reveal", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            float4 _Construction;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; half4 color : COLOR; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 normal : TEXCOORD1;
                float2 surface : TEXCOORD2;
                float height : TEXCOORD3;
                half4 color : COLOR;
            };
            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.world = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.world);
                output.normal = TransformObjectToWorldNormal(input.normalOS);
                output.color = input.color;
                output.height = input.positionOS.y;
                float3 axis = abs(input.normalOS);
                if (axis.y > max(axis.x, axis.z))
                    output.surface = input.positionOS.xz;
                else
                    output.surface = axis.x > axis.z ? input.positionOS.zy : input.positionOS.xy;
                if (input.color.a * 255.0 < 1.5 && input.color.a > 0)
                    output.surface = axis.x > axis.z ? input.positionOS.zy : input.positionOS.xy;
                #ifndef UNITY_COLORSPACE_GAMMA
                    output.color.rgb = SRGBToLinear(output.color.rgb);
                #endif
                return output;
            }

            // The mesh stores a surface index in the vertex alpha channel.
            // Fade fine lines below one pixel to keep roof tiles stable during a pinch gesture.
            half3 Finish(float2 uv, half3 color, half surface)
            {
                float2 tile = uv * float2(9.2, 14.0);
                float2 panel = uv * float2(2.45, 2.73);
                float2 paver = uv * float2(4.6, 8.7);
                float2 tileWidth = fwidth(tile);
                float2 panelWidth = fwidth(panel);
                float2 paverWidth = fwidth(paver);
                if (surface < 0.5) return color;
                if (surface < 1.5)
                {
                    float2 wave = frac(tile);
                    half ridge = 0.17 * cos(wave.x * 6.283185);
                    half lip = 0.21 * smoothstep(0.72, 1.0, wave.y);
                    half detail = 1 - smoothstep(0.35, 1.0, max(tileWidth.x, tileWidth.y));
                    return color * (0.95 + (ridge - lip) * detail);
                }
                if (surface < 3.5)
                {
                    bool cladding = surface < 2.5;
                    float2 cell = cladding ? panel : paver;
                    if (!cladding) cell.x += 0.5 * fmod(floor(cell.y), 2.0);
                    float2 px = max(cladding ? panelWidth : paverWidth, 0.001);
                    float2 dist = abs(frac(cell + 0.5) - 0.5) / px;
                    half seam = 1 - smoothstep(0.0, 0.9, min(dist.x, dist.y));
                    half visibility = 1 - smoothstep(0.3, 1.0, max(px.x, px.y));
                    return color * (1 - (cladding ? 0.23 : 0.17) * seam * visibility);
                }
                if (surface < 4.5)
                {
                    half stone = sin(uv.x * 33 + 7 * sin(uv.y * 12)) * sin(uv.y * 47);
                    return color * (1 + 0.095 * stone);
                }
                half sky = saturate(uv.y / 8.0);
                half haze = sin(uv.x * 3 + uv.y * 2.6 + 1.7 * sin(uv.y * 3));
                return color * (0.58 + 0.6 * sky + 0.12 * haze) + half3(0.035,0.047,0.065) * sky;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                Light sun = GetMainLight(TransformWorldToShadowCoord(input.world));
                half diffuse = saturate(dot(input.normal, sun.direction)) * sun.shadowAttenuation;
                half3 ambient = lerp(half3(0.22,0.24,0.30), half3(0.65,0.73,0.83), input.normal.y * 0.5 + 0.5);
                half3 paint = Finish(input.surface, input.color.rgb, input.color.a * 255.0);
                half3 lit = paint * (ambient + diffuse * half3(0.70,0.62,0.48));
                if (_Construction.y > 0)
                {
                    float below = _Construction.x - input.height;
                    clip(below);
                    float edge = 1 - smoothstep(0, max(0.035, fwidth(input.height) * 1.6), below);
                    lit = lerp(lit, half3(1.0, .59, .12), edge);
                }
                return half4(lit, 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}

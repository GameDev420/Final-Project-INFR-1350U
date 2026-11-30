Shader "Custom/LUTColorGrading"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _LUT("LUT", 2D) = "white" {}
        _Contribution("Contribution", Range(0, 1)) = 1.0
        [Space]
        [Toggle] _OneMinusLUT("One Minus LUT", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        // Disable culling, depth writing, and depth testing for full-screen effects
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            // Includes libraries for transformations and texture sampling
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            #define COLORS 32.0 // Define number of colors for the LUT

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            TEXTURE2D(_LUT);
            SAMPLER(sampler_LUT);

            float4 _LUT_TexelSize;

            CBUFFER_START(UnityPerMaterial)
            float _Contribution;
            float _OneMinusLUT;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);

                float maxColor = COLORS - 1.0;

                // Calculate texel offsets based on LUT texel size
                float halfColX = 0.5 / _LUT_TexelSize.z;
                float halfColY = 0.5 / _LUT_TexelSize.w;
                float threshold = maxColor / COLORS;

                // Calculate LUT lookup coordinates
                float xOffset = halfColX + color.r * threshold / COLORS;
                float yOffset = halfColY + color.g * threshold;
                float cell = floor(color.b * maxColor);

                // Sample the LUT texture
                float2 lutPos = float2(cell / COLORS + xOffset, yOffset);
                half4 gradedCol = _OneMinusLUT ? half4(1, 1, 1, 1) - SAMPLE_TEXTURE2D(_LUT, sampler_LUT, lutPos) : SAMPLE_TEXTURE2D(_LUT, sampler_LUT, lutPos);

                // Blend the original texture color with the LUT color based on the contribution factor
                return lerp(color, gradedCol, _Contribution);
            }
            ENDHLSL
        }
    }
}

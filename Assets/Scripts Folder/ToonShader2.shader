Shader "Custom/ToonShader2"
{
    Properties
    {
        [Header(Base Texture Settings)]
        _MainTex ("Albedo Texture", 2D) = "white" {}
        _BaseColor ("Base Color Tint", Color) = (1, 1, 1, 1)

        [Header(Wall Pattern)]
        _PatternColor ("Pattern Line Color", Color) = (0.65, 0.65, 0.65, 1)
        _PatternScale ("Pattern Scale", Float) = 5
        _PatternThickness ("Pattern Thickness", Range(0.001, 0.2)) = 0.025
        _PatternStrength ("Pattern Strength", Range(0, 1)) = 0.5
        _PanelVariation ("Panel Color Variation", Range(0, 1)) = 0.08

        [Header(Toon Shadow Settings)]
        _ShadowColor ("Shadow Color Tint", Color) = (0.3, 0.3, 0.45, 1)
        _ShadowThreshold ("Shadow Threshold", Range(-1, 1)) = 0.0
        _ShadowSmoothness ("Shadow Smoothness", Range(0.001, 0.2)) = 0.01

        [Header(Specular Settings)]
        _SpecularColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Glossiness ("Glossiness / Roughness Power", Range(1, 256)) = 32
        _SpecThreshold ("Specular Threshold", Range(0.01, 1)) = 0.5

        [Header(Rim Lighting)]
        _RimColor ("Rim Color", Color) = (1, 1, 1, 1)
        _RimPower ("Rim Power", Range(0.1, 8.0)) = 3.0
        _RimThreshold ("Rim Threshold", Range(0, 1)) = 0.5

        [Header(Outline Settings)]
        _OutlineColor ("Outline Color", Color) = (0, 0, 0, 1)
        _OutlineThickness ("Outline Thickness", Range(0.0, 0.05)) = 0.005
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "RenderPipeline"="UniversalPipeline"
            "Queue"="Geometry"
        }

        // =============================================================
        // PASS 1: OUTLINE PASS
        // =============================================================

        Pass
        {
            Name "Outline"
            Cull Front

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
            };

            float4 _OutlineColor;
            float _OutlineThickness;

            Varyings vert(Attributes input)
            {
                Varyings output;

                float3 normalWS =
                    TransformObjectToWorldNormal(input.normalOS);

                float3 positionWS =
                    TransformObjectToWorld(input.positionOS.xyz)
                    + (normalWS * _OutlineThickness);

                output.positionCS =
                    TransformWorldToHClip(positionWS);

                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                return _OutlineColor;
            }

            ENDHLSL
        }


        // =============================================================
        // PASS 2: TOON LIGHTING
        // =============================================================

        Pass
        {
            Name "ForwardLit"

            Tags
            {
                "LightMode"="UniversalForward"
            }

            Cull Back

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"


            // ---------------------------------------------------------
            // STRUCTS
            // ---------------------------------------------------------

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;

                float3 positionWS : TEXCOORD0;

                float3 normalWS : TEXCOORD1;

                float2 uv : TEXCOORD2;
            };


            // ---------------------------------------------------------
            // TEXTURES
            // ---------------------------------------------------------

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);


            // ---------------------------------------------------------
            // MATERIAL VARIABLES
            // ---------------------------------------------------------

            CBUFFER_START(UnityPerMaterial)

                float4 _MainTex_ST;

                float4 _BaseColor;

                // Wall pattern
                float4 _PatternColor;
                float _PatternScale;
                float _PatternThickness;
                float _PatternStrength;
                float _PanelVariation;

                // Toon shadows
                float4 _ShadowColor;
                float _ShadowThreshold;
                float _ShadowSmoothness;

                // Specular
                float4 _SpecularColor;
                float _Glossiness;
                float _SpecThreshold;

                // Rim lighting
                float4 _RimColor;
                float _RimPower;
                float _RimThreshold;

            CBUFFER_END


            // =========================================================
            // VERTEX
            // =========================================================

            Varyings vert(Attributes input)
            {
                Varyings output;

                output.positionWS =
                    TransformObjectToWorld(input.positionOS.xyz);

                output.positionCS =
                    TransformWorldToHClip(output.positionWS);

                output.normalWS =
                    TransformObjectToWorldNormal(input.normalOS);

                output.uv =
                    TRANSFORM_TEX(input.uv, _MainTex);

                return output;
            }


            // =========================================================
            // SIMPLE RANDOM FUNCTION
            // =========================================================

            float Random2D(float2 value)
            {
                return frac(
                    sin(
                        dot(
                            value,
                            float2(12.9898, 78.233)
                        )
                    )
                    * 43758.5453
                );
            }


            // =========================================================
            // FRAGMENT
            // =========================================================

            float4 frag(Varyings input) : SV_Target
            {

                // -----------------------------------------------------
                // Surface & View Vectors
                // -----------------------------------------------------

                float3 normalWS =
                    normalize(input.normalWS);

                float3 viewDirWS =
                    SafeNormalize(
                        GetCameraPositionWS()
                        - input.positionWS
                    );


                // -----------------------------------------------------
                // Main Light
                // -----------------------------------------------------

                Light mainLight =
                    GetMainLight();

                float3 lightDirWS =
                    normalize(mainLight.direction);

                float3 lightColor =
                    mainLight.color;


                // =====================================================
                // BASE TEXTURE
                // =====================================================

                float4 albedo =
                    SAMPLE_TEXTURE2D(
                        _MainTex,
                        sampler_MainTex,
                        input.uv
                    )
                    * _BaseColor;


                // =====================================================
                // PROCEDURAL WALL PATTERN
                // =====================================================

                // Scale the UVs to determine how many panels appear.
                float2 patternUV =
                    input.uv * _PatternScale;


                // Find which panel we're inside.
                float2 panelID =
                    floor(patternUV);


                // Position inside the current panel.
                float2 panelUV =
                    frac(patternUV);


                // -----------------------------------------------------
                // PANEL EDGE
                // -----------------------------------------------------

                // Distance to each edge of the panel.
                float edgeX =
                    min(
                        panelUV.x,
                        1.0 - panelUV.x
                    );

                float edgeY =
                    min(
                        panelUV.y,
                        1.0 - panelUV.y
                    );


                // Closest edge.
                float edge =
                    min(edgeX, edgeY);


                // Create thin lines.
                float pattern =
                    1.0 -
                    smoothstep(
                        0.0,
                        _PatternThickness,
                        edge
                    );


                // -----------------------------------------------------
                // PANEL COLOR VARIATION
                // -----------------------------------------------------

                float randomValue =
                    Random2D(panelID);


                // Create subtle brightness variation.
                float variation =
                    lerp(
                        1.0 - _PanelVariation,
                        1.0 + _PanelVariation,
                        randomValue
                    );


                // Apply variation to the base texture.
                albedo.rgb *= variation;


                // -----------------------------------------------------
                // PATTERN COLOR
                // -----------------------------------------------------

                albedo.rgb =
                    lerp(
                        albedo.rgb,
                        _PatternColor.rgb,
                        pattern * _PatternStrength
                    );


                // =====================================================
                // TOON LIGHTING
                // =====================================================

                float NdotL =
                    dot(
                        normalWS,
                        lightDirWS
                    );


                float toonLighting =
                    smoothstep(
                        _ShadowThreshold - _ShadowSmoothness,
                        _ShadowThreshold + _ShadowSmoothness,
                        NdotL
                    );


                // -----------------------------------------------------
                // Shadow tint
                // -----------------------------------------------------

                float3 shadowTintedAlbedo =
                    albedo.rgb
                    * _ShadowColor.rgb;


                float3 diffuse =
                    lerp(
                        shadowTintedAlbedo,
                        albedo.rgb * lightColor,
                        toonLighting
                    );


                // =====================================================
                // CEL SPECULAR
                // =====================================================

                float3 halfDir =
                    normalize(
                        lightDirWS
                        + viewDirWS
                    );


                float NdotH =
                    max(
                        0.0,
                        dot(
                            normalWS,
                            halfDir
                        )
                    );


                float specIntensity =
                    pow(
                        NdotH,
                        _Glossiness
                    );


                float celSpecular =
                    smoothstep(
                        _SpecThreshold,
                        _SpecThreshold + 0.01,
                        specIntensity
                    );


                float3 specular =
                    _SpecularColor.rgb
                    * celSpecular
                    * toonLighting;


                // =====================================================
                // RIM LIGHT
                // =====================================================

                float fresnel =
                    1.0 -
                    saturate(
                        dot(
                            normalWS,
                            viewDirWS
                        )
                    );


                float rimIntensity =
                    pow(
                        fresnel,
                        _RimPower
                    );


                float celRim =
                    smoothstep(
                        _RimThreshold,
                        _RimThreshold + 0.01,
                        rimIntensity
                    );


                float3 rim =
                    _RimColor.rgb
                    * celRim
                    * toonLighting;


                // =====================================================
                // FINAL COLOR
                // =====================================================

                float3 finalColor =
                    diffuse
                    + specular
                    + rim;


                return float4(
                    finalColor,
                    albedo.a
                );
            }

            ENDHLSL
        }
    }
}
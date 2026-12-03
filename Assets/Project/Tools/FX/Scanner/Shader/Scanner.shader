Shader "URP/ScannerIntersection"
{
    Properties
    {
        _IntersectionWidth("Intersection Width", Range(0, 10)) = 1
        _IntersectionColor("Intersection Color", Color) = (1, 0, 0, 1)
        [HDR]_IntersectionEmission("Intersection Emission", Color) = (1, 0, 0, 1)
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off

        Pass
        {
            Name "Intersection"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            
            // VR-специфичные макросы
            #pragma multi_compile_instancing
            #pragma multi_compile __ UNITY_SINGLE_PASS_STEREO

            // URP includes
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            
            // Включаем библиотеку для VR
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"


            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                float4 color      : COLOR;
                
                // Добавляем обязательный макрос для Single Pass
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 worldPos    : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float4 color       : COLOR;
                float4 screenPos   : TEXCOORD2;
                
                // Добавляем обязательный макрос для Single Pass
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float _IntersectionWidth;
            half4 _IntersectionColor;
            half4 _IntersectionEmission;

            Varyings vert(Attributes v)
            {
                Varyings o;
                
                // Обязательные макросы для Single Pass
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                // ✅ Исправлено: Преобразование float3 в float4 с w=1.0
                float4 worldPos = float4(TransformObjectToWorld(v.positionOS.xyz), 1.0);
                float3 worldNormal = TransformObjectToWorldNormal(v.normalOS);

                o.positionHCS = TransformWorldToHClip(worldPos.xyz);
                o.worldPos = worldPos.xyz;
                o.worldNormal = worldNormal;
                o.color = v.color;

                // Передаем screenPos, так как он ещё нужен
                o.screenPos = ComputeScreenPos(o.positionHCS);

                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                // Обязательный макрос для Single Pass,
                // который корректно настраивает контекст для каждого глаза
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                // Правильные UV для VR
                float2 uv = UnityStereoTransformScreenSpaceTex(i.screenPos.xy / i.screenPos.w);

                // ... остальной код не изменился
                float sceneRawDepth = SampleSceneDepth(uv);
                float sceneDepth = LinearEyeDepth(sceneRawDepth, _ZBufferParams);

                float fragDepth = i.screenPos.w; // Eye depth

                float depthDiff = abs(sceneDepth - fragDepth);
                float intersection = saturate(1.0 - depthDiff / _IntersectionWidth);

                half4 intersectionColor = intersection * (_IntersectionColor + _IntersectionEmission);

                half4 finalColor = intersectionColor * i.color;
                finalColor.a = saturate(intersection) * i.color.a;

                return finalColor;
            }
            ENDHLSL
        }
    }
}
Shader "SD Character Builder/Toon"
{
    Properties
    {
        [MainColor] _BaseColor ("Color", Color) = (1,1,1,1)
        [MainTexture] _BaseMap ("Texture", 2D) = "white" {}
        _MapStrength ("Texture Strength", Range(0,1)) = 1
        _ShadeTint ("Shade Tint", Color) = (0.80,0.74,0.84,1)
        _ShadeStep ("Shade Step", Range(-1,1)) = -0.05
        _ShadeSoft ("Shade Softness", Range(0.001,0.5)) = 0.06
        [Toggle] _Unlit ("Unlit", Float) = 0
        [Toggle] _VertexColor ("Color from the mesh (merged characters)", Float) = 0
        [Toggle(_WORN)] _Wear ("Worn-out clothes", Float) = 0
        _Worn ("How worn", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Src Blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Dst Blend", Float) = 0
        [Enum(Off,0,On,1)] _ZWrite ("Z Write", Float) = 1
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
        // The white of the eye writes 1, everything else 0; the iris shows only on 1 and is drawn last.
        [IntRange] _Stencil ("Stencil", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Test", Float) = 8
        [Enum(UnityEngine.Rendering.StencilOp)] _StencilPass ("Stencil Pass", Float) = 2
        _Nearer ("Nearer to the camera", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "SDWorn.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        float4 _SDLightOverride; // xyz direction, w = 1 when used (thumbnails)
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _MapStrength;
            half4 _ShadeTint;
            half _ShadeStep, _ShadeSoft, _Unlit, _VertexColor, _Wear, _Worn;
            float _SrcBlend, _DstBlend, _ZWrite, _Cull, _Stencil, _StencilComp, _StencilPass, _Nearer;
        CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; half4 color : COLOR;
            #ifdef _WORN
            float4 rest : TEXCOORD3;
            #endif
            UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float2 uv : TEXCOORD1; half4 tint : TEXCOORD2;
            #ifdef _WORN
            float4 rest : TEXCOORD3;
            #endif
            UNITY_VERTEX_OUTPUT_STEREO };
        V vert (A i)
        {
            V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            // At the same place of the picture, so the white never cuts into an iris that has moved.
            float3 view = TransformWorldToView(TransformObjectToWorld(i.p.xyz));
            view += (unity_OrthoParams.w > 0.5 ? float3(0, 0, 1) : -normalize(view)) * _Nearer;
            o.p = TransformWViewToHClip(view);
            o.n = TransformObjectToWorldNormal(i.n);
            o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
            #ifdef _WORN
            o.rest = i.rest;
            #endif
            // Colors in the mesh are kept as sRGB; alpha is 0 where no shade shows. Other meshes may hold colors too, those are ignored.
            half3 c = i.color.rgb;
            #ifndef UNITY_COLORSPACE_GAMMA
            c = SRGBToLinear(c);
            #endif
            o.tint = _VertexColor > 0.5 ? half4(c, 1 - i.color.a) : half4(1, 1, 1, _Unlit);
            return o;
        }
        ENDHLSL
        Pass
        {
            Name "Forward"
            Stencil { Ref [_Stencil] ReadMask 1 WriteMask 1 Comp [_StencilComp] Pass [_StencilPass] }
            Tags { "LightMode"="UniversalForward" }
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]
            Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ _WORN
            half4 frag (V i, bool front : SV_IsFrontFace) : SV_Target
            {
                half4 map = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                half4 c = half4(lerp(1, map.rgb, _MapStrength), map.a) * _BaseColor * half4(i.tint.rgb, 1);
                #ifdef _WORN
                c.rgb = SDWorn(i.rest, c.rgb, _Worn);
                #endif
                Light l = GetMainLight();
                float3 n = normalize(i.n) * (front ? 1.0 : -1.0);
                half lit = smoothstep(_ShadeStep - _ShadeSoft, _ShadeStep + _ShadeSoft, dot(n, _SDLightOverride.w > 0.5 ? normalize(_SDLightOverride.xyz) : l.direction));
                c.rgb *= lerp(lerp(_ShadeTint.rgb, half3(1,1,1), lit), half3(1,1,1), i.tint.a);
                return c;
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite [_ZWrite]
            ColorMask R
            Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ _WORN
            half4 frag (V i) : SV_Target
            {
                #ifdef _WORN
                SDWorn(i.rest, 0, _Worn);
                #endif
                return i.p.z;
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite [_ZWrite]
            Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ _WORN
            half4 frag (V i) : SV_Target
            {
                #ifdef _WORN
                SDWorn(i.rest, 0, _Worn);
                #endif
                return half4(normalize(i.n), 0);
            }
            ENDHLSL
        }
    }
}

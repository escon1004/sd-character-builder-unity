// The second look: a soft vinyl figure. Takes the same materials as SDToon.shader, no pictures, one pass.
// What a surface is made of (_Kind) picks its shade colour, softness, sheen and rim; all of that is settled per point, not per pixel.
Shader "SD Character Builder/Vinyl"
{
    Properties
    {
        [MainColor] _BaseColor ("Color", Color) = (1,1,1,1)
        [MainTexture] _BaseMap ("Texture", 2D) = "white" {}
        _MapStrength ("Texture Strength", Range(0,1)) = 1
        [Enum(Cloth,0,Skin,1,Hair,2,Glossy,3,EyeWhite,4,Iris,5)] _Kind ("Made of", Float) = 0
        [Toggle] _Unlit ("Unlit", Float) = 0
        [Toggle] _VertexColor ("Color from the mesh (merged characters)", Float) = 0
        [Toggle(_WORN)] _Wear ("Worn-out clothes", Float) = 0
        _Worn ("How worn", Range(0,1)) = 0
        // Merged characters: UV x = kind, y = how much of the light hair and chin take away.
        [Toggle] _Baked ("Kind and contact shade from the mesh", Float) = 0
        // Others look it up in a small volume around the head, made by VinylLook.cs.
        [Toggle] _Contact ("Contact shade from the volume", Float) = 0
        [NoScaleOffset] _ContactMap ("Contact volume", 3D) = "" {}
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
        TEXTURE3D(_ContactMap); SAMPLER(sampler_ContactMap);
        float4 _SDLightOverride; // xyz direction, w = 1 when used (thumbnails)
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _MapStrength;
            float4x4 _HeadBox;      // from the world into the volume, 0 to 1
            half _Kind, _Unlit, _VertexColor, _Baked, _Contact, _Wear, _Worn;
            float _SrcBlend, _DstBlend, _ZWrite, _Cull, _Stencil, _StencilComp, _StencilPass, _Nearer;
        CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; half4 color : COLOR;
            #ifdef _WORN
            float4 rest : TEXCOORD3;
            #endif
            UNITY_VERTEX_INPUT_INSTANCE_ID };
        float3 Place(float3 at, out float3 world)
        {
            world = TransformObjectToWorld(at);
            // At the same place of the picture, so the white never cuts into an iris that has moved.
            float3 view = TransformWorldToView(world);
            return view + (unity_OrthoParams.w > 0.5 ? float3(0, 0, 1) : -normalize(view)) * _Nearer;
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
            struct V
            {
                float4 p : SV_POSITION;
                float3 n : TEXCOORD0;
                float2 uv : TEXCOORD1;
                half4 tint : TEXCOORD2;     // own colour, a = 1 where no light shows
                half4 deep : TEXCOORD3;     // colour in the shade, a = how far the light wraps around
                half4 shine : TEXCOORD4;    // strength and tightness of the sheen, rim, glow through the edge of the shade
                float4 at : TEXCOORD5;      // world position, a = contact shade from the mesh
                float4 box : TEXCOORD6;     // place in the volume, a = kind
                #ifdef _WORN
                float4 rest : TEXCOORD7;
                #endif
                UNITY_VERTEX_OUTPUT_STEREO
            };
            V vert (A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.p = TransformWViewToHClip(Place(i.p.xyz, o.at.xyz));
                o.n = TransformObjectToWorldNormal(i.n);
                o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                #ifdef _WORN
                o.rest = i.rest;
                #endif
                half3 c = i.color.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                c = SRGBToLinear(c);
                #endif
                o.tint = _VertexColor > 0.5 ? half4(c, 1 - i.color.a) : half4(_BaseColor.rgb, _Unlit);
                half kind = _Baked > 0.5 ? round(i.uv.x) : _Kind;
                o.at.w = _Baked > 0.5 ? i.uv.y : 0;

                // Purer than the colour itself: yellow goes to orange, pink to red, grey stays grey.
                half3 base = o.tint.rgb;
                half3 pure = base / max(max(base.r, base.g), max(base.b, 0.004));
                half lift = 0.013;
                if (kind < 0.5)      { o.deep = half4(base * lerp(1, pure, 0.6) * half3(0.60, 0.52, 0.52), 0.55); o.shine = half4(0.03, 5, 0.10, 0); }
                else if (kind < 1.5) { o.deep = half4(base * half3(0.78, 0.36, 0.29), 0.60);                      o.shine = half4(0.10, 6, 0.16, 0.08); }
                else if (kind < 2.5) { o.deep = half4(base * pure * half3(0.60, 0.38, 0.36), 0.25);               o.shine = half4(0.20, 11, 0.14, 0.03); lift = 0.012; }
                else if (kind < 3.5) { o.deep = half4(base * lerp(1, pure, 0.3) * 0.36, 0.30);                    o.shine = half4(0.55, 50, 0.22, 0); }
                else                 { o.deep = half4(base * half3(0.62, 0.50, 0.56), 0.80);                      o.shine = 0; lift = 0.006; o.tint.a = 0; }
                o.box = float4(mul(_HeadBox, float4(o.at.xyz + o.n * lift, 1)).xyz, kind);
                return o;
            }
            half4 frag (V i, bool front : SV_IsFrontFace) : SV_Target
            {
                #ifdef _WORN
                half3 worn = SDWorn(i.rest, i.tint.rgb, _Worn);
                i.deep.rgb *= worn / max(i.tint.rgb, 0.02);
                i.tint.rgb = worn;
                #endif
                half4 c = half4(i.tint.rgb, _BaseColor.a);
                half kind = i.box.w;
                half4 map = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                map.rgb = lerp(1, map.rgb, _MapStrength);
                half shade = i.at.w;
                if (_Contact > 0.5)
                {
                    half4 near = SAMPLE_TEXTURE3D_LOD(_ContactMap, sampler_ContactMap, i.box.xyz, 0);
                    shade = kind > 3.5 ? max(near.r, near.a) : kind > 1.5 && kind < 2.5 ? near.b : max(near.r, near.g);
                }
                if (kind > 4.5)
                {
                    // The bands of the picture melt into each other, the white glint stays sharp.
                    half3 soft = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, i.uv, 6).rgb;
                    half glint = smoothstep(0.75, 0.95, min(map.r, map.g));
                    half3 e = lerp(map.rgb, soft, 0.85) * lerp(1.0, 0.62, smoothstep(0.25, 0.95, i.uv.y));
                    half2 q = (i.uv - half2(0.66, 0.74)) * half2(1, 1.25);      // window light on the wet surface
                    e += 0.16 * smoothstep(0.20, 0.10, length(q)) * smoothstep(0.55, 0.85, i.uv.y);
                    return half4(lerp(e * (1 - 0.45 * shade), map.rgb, glint) * i.tint.rgb, map.a * c.a);
                }
                float3 n = normalize(i.n) * (front ? 1.0 : -1.0);
                half3 v = GetWorldSpaceNormalizeViewDir(i.at.xyz);
                half3 l = _SDLightOverride.w > 0.5 ? normalize(_SDLightOverride.xyz) : GetMainLight().direction;
                half lit = saturate((dot(n, l) + i.deep.a) / (1 + i.deep.a));
                half hair = kind > 1.5 && kind < 2.5, face = saturate(dot(n, v));
                lit *= 1 - 0.55 * hair * (1 - face) * (1 - face);        // locks turn deeper towards their edges
                // Hair: the shade near the head only deepens what is dark already, further off that gets lighter; the lit side stays clean.
                i.deep.rgb = lerp(i.deep.rgb, lerp(lerp(i.deep.rgb, i.tint.rgb, 0.08), i.deep.rgb * 0.62, shade), hair);
                shade *= 1 - hair * lit;
                lit = lit * (2 - lit) * (1 - shade);
                half3 col = lerp(i.deep.rgb, i.tint.rgb, lit);
                col.r += i.shine.w * lit * (1 - lit) * 4 * i.tint.r;
                half sky = n.y * 0.5 + 0.5, open = 1 - shade;
                half edge = 1 - face;
                edge *= edge * edge;
                col += i.shine.x * pow(saturate(dot(n, normalize(l + v))), i.shine.y) * open * (0.3 + 0.7 * i.tint.rgb);
                col += i.shine.z * edge * sky * open * (0.35 + 0.65 * i.tint.rgb);
                c.rgb = lerp(col, i.tint.rgb, i.tint.a) * map.rgb;
                c.a *= map.a;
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
            struct V { float4 p : SV_POSITION; float4 rest : TEXCOORD0; };
            V vert (A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i); float3 w; o.p = TransformWViewToHClip(Place(i.p.xyz, w)); o.rest = 99;
                #ifdef _WORN
                o.rest = i.rest;
                #endif
                return o;
            }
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
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float4 rest : TEXCOORD1; };
            V vert (A i) { V o; UNITY_SETUP_INSTANCE_ID(i); float3 w; o.p = TransformWViewToHClip(Place(i.p.xyz, w)); o.n = TransformObjectToWorldNormal(i.n); o.rest = 99;
                #ifdef _WORN
                o.rest = i.rest;
                #endif
                return o; }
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

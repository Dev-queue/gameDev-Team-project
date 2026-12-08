Shader "Distorted/Equipment Matte Cleanup"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment EquipmentSpriteFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"

            fixed4 EquipmentSpriteFragment(v2f input) : SV_Target
            {
                fixed4 sprite = SampleSpriteTexture(input.texcoord);
                half3 rgb = sprite.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    rgb = LinearToGammaSpace(rgb);
                #endif
                half darkest = min(rgb.r, min(rgb.g, rgb.b));
                half brightest = max(rgb.r, max(rgb.g, rgb.b));
                half matte = smoothstep(0.89h, 0.97h, darkest)
                            * (1.0h - smoothstep(0.025h, 0.09h, brightest - darkest));
                fixed4 color = sprite * input.color;
                color.a *= 1.0h - matte;
                color.rgb *= color.a;
                return color;
            }
            ENDCG
        }
    }
}
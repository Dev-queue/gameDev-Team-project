
Shader "Distorted/VignetteGrain"
{
    Properties
    {
        _MainTex ("Screen Texture", 2D) = "white" {}
        _VignetteStrength ("Vignette Strength", Range(0, 1.5)) = 0.55
        _VignetteInner ("Vignette Inner Radius", Range(0, 1)) = 0.45
        _VignetteOuter ("Vignette Outer Radius", Range(0.5, 1.5)) = 1.05
        _GrainAmount ("Grain Amount", Range(0, 0.2)) = 0.035
        _Tint ("Tint", Color) = (0.18, 0.08, 0.24, 1)
        _TintAmount ("Tint Amount", Range(0, 0.5)) = 0.12
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _VignetteStrength;
            float _VignetteInner;
            float _VignetteOuter;
            float _GrainAmount;
            fixed4 _Tint;
            float _TintAmount;


            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            fixed4 frag(v2f_img i) : SV_Target
            {
                fixed4 color = tex2D(_MainTex, i.uv);


                float2 centered = i.uv - 0.5;
                float distanceFromCenter = length(centered) * 2.0;
                float vignette = 1.0 - smoothstep(_VignetteInner, _VignetteOuter, distanceFromCenter) * _VignetteStrength;
                color.rgb *= vignette;

                float grain = hash21(i.uv * _ScreenParams.xy + _Time.y * 60.0) - 0.5;
                color.rgb += grain * _GrainAmount;

                color.rgb = lerp(color.rgb, _Tint.rgb, _TintAmount);
                return color;
            }
            ENDCG
        }
    }

    Fallback Off
}

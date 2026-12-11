Shader "Willowhaven/Menu/Pixel Current"
{
    Properties
    {
        [PerRendererData] _MainTex("Water Sprite", 2D) = "white" {}
        _FlowTime("Unscaled Time", Float) = 0
        _Strength("Motion", Range(0,1)) = 0
        _Waterfall("Vertical Flow", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct VertexInput { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct VertexOutput { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _FlowTime, _Strength, _Waterfall;

            VertexOutput vert(VertexInput input)
            {
                VertexOutput result;
                result.pos = UnityObjectToClipPos(input.vertex);
                result.uv = input.uv;
                result.color = input.color;
                return result;
            }

            float4 frag(VertexOutput input) : SV_Target
            {
                float4 color = tex2D(_MainTex, input.uv);
                float2 pixel = floor(input.uv * _MainTex_TexelSize.zw);
                float t = _FlowTime;
                float horizontal = sin(pixel.y*.21 + t*1.54 + pixel.x*.016) * 2.5;
                float vertical = cos(pixel.x*.054 - t*1.28 + pixel.y*.083) * .85;
                float falling = sin(pixel.x*.42 + pixel.y*.12 + t*9.4) * 4.0;
                float2 offset = lerp(float2(horizontal, vertical), float2(horizontal*.4, falling), _Waterfall);
                float4 shifted = tex2D(_MainTex, input.uv + round(offset)*_MainTex_TexelSize.xy);
                float3 shade = lerp(color.rgb, shifted.rgb, _Strength * step(.85, shifted.a) * .82);
                float sheen = pow(saturate(sin(pixel.y*.37 + pixel.x*.039 + t*lerp(1.1,12,_Waterfall))), 6);
                shade += float3(.12,.20,.26) * sheen * _Strength * (.16 + .30*_Waterfall);
                return float4(shade, color.a) * input.color;
            }
            ENDCG
        }
    }
}

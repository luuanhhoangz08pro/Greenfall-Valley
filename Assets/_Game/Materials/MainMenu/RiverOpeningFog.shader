Shader "Willowhaven/Menu/River Opening Fog"
{
    Properties
    {
        [PerRendererData] _MainTex ("River fog field", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Front ("Fog front", Float) = 0
        _Clearing ("Clearing", Float) = 0
        _DriftTime ("Drift", Float) = 0
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct Input
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varying
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 position : TEXCOORD1;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float4 _ClipRect;
            float _Front;
            float _Clearing;
            float _DriftTime;

            Varying vert(Input input)
            {
                Varying output;
                output.position = input.vertex.xy;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.color = input.color * _Color;
                output.uv = input.uv;
                return output;
            }

            fixed4 frag(Varying input) : SV_Target
            {
                float2 uv = input.uv;
                float time = _DriftTime;
                float3 fog = tex2D(_MainTex, uv + float2(-.113, -.078) * time).rgb;
                float wave = sin(uv.x*8 - uv.y*2.6 + fog.g*3.8 - time*2.1);
                float height = uv.y*.78 + uv.x*.21 + (fog.r-.5)*.23 + wave*.051;
                float distance = lerp(_Front - height, height - _Front, _Clearing);
                float softness = .045 + fog.g*.036;
                float alpha = smoothstep(-softness, .057, distance);
                float pale = smoothstep(.23, .87, fog.b*.72 + fog.g*.28);
                fixed3 body = lerp(fixed3(.38,.53,.57), fixed3(.89,.82,.68), .36 + pale*.59);
                fixed3 edge = lerp(fixed3(.54,.66,.67), fixed3(.85,.79,.65), pale);
                fixed3 color = lerp(edge, body, smoothstep(-.026, .129, distance));
                #ifdef UNITY_UI_CLIP_RECT
                alpha *= UnityGet2DClipping(input.position, _ClipRect);
                #endif
                return fixed4(color * input.color.rgb, alpha * input.color.a);
            }
            ENDCG
        }
    }
}

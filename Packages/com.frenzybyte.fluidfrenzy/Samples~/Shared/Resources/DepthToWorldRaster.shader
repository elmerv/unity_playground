Shader "Hidden/FluidFrenzy/DepthToWorldRaster"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"
            Texture2D _CameraDepthTexture;
            float2 _ScreenPos;



            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                // sample the texture
#if UNITY_REVERSED_Z
                float4 col = float4(_ScreenPos.xy, _CameraDepthTexture.Load(int3(_ScreenPos, 0)).r, 1);
#else
                float4 col = float4(_ScreenPos.xy, _CameraDepthTexture.Load(int3(_ScreenPos, 0)).r * 2 - 1, 1);
#endif
                return col;
            }
            ENDCG
        }
    }
}

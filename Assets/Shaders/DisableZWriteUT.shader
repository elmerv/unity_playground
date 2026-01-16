// Shader "Custom/DisableZWriteUT"

// {

// 	SubShader {
// 		Tags {
// 			"RenderType" = "Opaque"
// 			}
// 		Pass {
// 			ZWrite Off
// 		}
// 	}

// }

Shader "Custom/DisableZWriteUT"
{
    Properties
    {
        _GrowthValue ("Growth", Range(0, 1)) = 0
        _CenterPoint ("Impact Center", Vector) = (0.5, 0.5, 0, 0)
        _MaxRadius ("Max Radius", Float) = 0.7
        _BranchVariation ("Branch Speed Variation", Range(0, 0.3)) = 0.15
        _NoiseScale ("Noise Scale", Float) = 20.0
        _CrackTexture ("Crack Texture", 2D) = "white" {}
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        
        Stencil
        {
            Ref 1
            Comp Always
            Pass Replace
        }
        
        Pass
        {
            ZWrite Off
            ColorMask 0
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            
            float _GrowthValue;
            float2 _CenterPoint;
            float _MaxRadius;
            float _BranchVariation;
            float _NoiseScale;
            sampler2D _CrackTexture;


            float hash(float2 p){
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.545);  
            }

            float noise(float2 p){
                float2 i = floor(p);
                float2 f = frac(p);
                                
                f = f * f * (3.0 - 2.0 * f);
                
                float a = hash(i);
                float b = hash(i + float2(1.0, 0.0));
                float c = hash(i + float2(0.0, 1.0));
                float d = hash(i + float2(1.0, 1.0));
                
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);

            }

            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {

                // float crackValue = tex2D(_CrackTexture, i.uv).r;

                // if (crackValue < 0.5)
                //     discard;



                float2 offset = i.uv - _CenterPoint;
                float distance = length(offset);
                float angle = atan2(offset.y, offset.x);

                // float currentRadius = _GrowthValue * _MaxRadius;
                    // This ensures the fastest branch reaches _MaxRadius at _GrowthValue = 1.0
                float maxBranchSpeed = 1.0 + _BranchVariation * 0.5;  // Maximum possible
                float currentRadius = (_GrowthValue * _MaxRadius) / maxBranchSpeed;

                // Add angular variation - some branches grow faster
                float angularNoise = noise(float2(angle * 3.0, 0));
                float branchSpeed = 1.0 + (angularNoise - 0.5) * _BranchVariation;
                
                // Add radial noise for irregularity
                float radialNoise = noise(i.uv * _NoiseScale);
                float irregularity = (radialNoise - 0.5) * 0.1;
                
                // Combined radius with variation
                float variedRadius = currentRadius * branchSpeed + irregularity;

                
                // Discard OUTSIDE the circle (keep inside)
                if (distance > variedRadius)
                    discard;
                
                return fixed4(0, 0, 0, 0);
            }
            ENDCG
        }
    }
}
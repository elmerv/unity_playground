Shader "Unlit/wallCrackDisplacement 1"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        // Displacement properties
        _ImpactPoint ("Impact Point (World)", Vector) = (0,0,0,0)
        _DentAmount ("Dent Amount", Float) = 0
        _DentRadius ("Dent Radius", Float) = 0.5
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
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;  // Added normal for displacement

            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;

            v2f vert (appdata v)
            {
                // Convert vertex to world space
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
    
                // Convert normal to world space
                float3 worldNormal = UnityObjectToWorldNormal(v.normal);
    
                // Direction from vertex to impact point
                float3 toImpact = normalize(_ImpactPoint - worldPos);
    
                // Check if this side faces the impact (dot product)
                float facingImpact = dot(worldNormal, toImpact);
    
                // Only displace if facing toward impact (positive dot product)
                if (facingImpact > 0)
                {
                    // Calculate distance from impact point
                    float dist = distance(worldPos, _ImpactPoint);
        
                    // Create falloff mask
                    float dentMask = 1.0 - saturate(dist / _DentRadius);
                    dentMask = smoothstep(0, 1, dentMask);
        
                    // Displace vertex along its normal (inward)
                    // Scale by how much it's facing impact
                    v.vertex.xyz -= v.normal * dentMask * _DentAmount * facingImpact;
                }
    
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv);
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
}

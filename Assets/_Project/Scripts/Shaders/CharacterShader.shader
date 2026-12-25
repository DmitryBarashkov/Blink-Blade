Shader "Custom/CharacterShader"
{
    Properties
    {
        _Color ("Albedo Color", Color) = (1,1,1,1)
        _MainTex ("Albedo", 2D) = "white" {}

        _Metallic ("Metallic", Range(0,1)) = 0
        _Glossiness ("Smoothness", Range(0,1)) = 0.3

        [Header(Outline)]
        _OutlineColor ("Outline Color", Color) = (0.02,0.08,0.15,1)
        _OutlineWidth ("Outline Width", Range(0,0.05)) = 0.008

        [Header(Rim Light)]
        _RimColor ("Rim Color", Color) = (0.4,0.8,1,1)
        _RimPower ("Rim Power", Range(0.5,8)) = 3
        _RimIntensity ("Rim Intensity", Range(0,3)) = 0.8
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }

        // OUTLINE PASS
        Pass
        {
            Cull Front
            ZWrite On

            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _OutlineColor;
            float _OutlineWidth;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            v2f vert(appdata v)
            {
                v2f o;

                float3 normal = normalize(v.normal);

                float4 pos = UnityObjectToClipPos(v.vertex);
                float3 viewNormal = mul(
                    (float3x3)UNITY_MATRIX_IT_MV,
                    normal
                );

                float2 offset = normalize(viewNormal.xy)
                    * _OutlineWidth * pos.w;

                pos.xy += offset;

                o.pos = pos;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return _OutlineColor;
            }

            ENDCG
        }

        // STANDARD + RIM PASS
        CGPROGRAM

        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0

        sampler2D _MainTex;
        fixed4 _Color;

        half _Metallic;
        half _Glossiness;

        fixed4 _RimColor;
        half _RimPower;
        half _RimIntensity;

        struct Input
        {
            float2 uv_MainTex;
            float3 viewDir;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;

            o.Albedo = c.rgb;
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            o.Alpha = c.a;

            half rim = 1.0 - saturate(
                dot(normalize(IN.viewDir), o.Normal)
            );

            rim = pow(rim, _RimPower);

            o.Emission += _RimColor.rgb * rim * _RimIntensity;
        }

        ENDCG
    }

    FallBack "Standart"
}

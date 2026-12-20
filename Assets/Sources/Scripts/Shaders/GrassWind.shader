Shader "Custom/GrassWind"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Speed ("Wind Speed", Float) = 3.0
        _Strength ("Wind Strength", Float) = 0.025
        _WaveFrequency ("Wave Along Platform", Float) = 2.5
        _BendDown ("Tip Bend Amount", Float) = 0.25
        _RootShadow ("Root Darkening", Range(0, 0.6)) = 0.15
        [Toggle] _AnchorTop ("Anchor Top (Overhanging Grass)", Float) = 1
    }
    SubShader
    {
        Tags { 
            "Queue"="Transparent" 
            "RenderType"="Transparent" 
            "PreviewType"="Plane" 
            "DisableBatching"="True" 
        }
        Cull Off Lighting Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct v2f {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _Speed;
            float _Strength;
            float _WaveFrequency;
            float _BendDown;
            float _RootShadow;
            float _AnchorTop;

            v2f vert (appdata v) {
                v2f o;

                // 1. Определяем, где корень (неподвижен), а где кончик травы (двигается)
                // Для Sprite Tiled uv.y идет от 0 до 1 на каждой плитке по высоте
                float tipFactor = lerp(v.uv.y, 1.0 - v.uv.y, _AnchorTop);
                
                // Резкий переход: основание жесткое, кончики мягкие
                float weight = pow(tipFactor, 2.2);

                // 2. Мировая координата X каждой вершины создает эффект бегущей по траве волны
                float worldVertexX = mul(unity_ObjectToWorld, v.vertex).x;
                float worldObjY = mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).y;
                float phase = (worldVertexX * _WaveFrequency) + (worldObjY * 1.7);

                // 3. Основная волна ветра + мелкая рябь
                float mainWave = sin(_Time.y * _Speed + phase);
                float flutter = sin(_Time.y * (_Speed * 2.1) + phase * 1.9) * 0.25;
                float totalWind = (mainWave + flutter) * _Strength * weight;

                // Сдвигаем траву по горизонтали
                v.vertex.x += totalWind;

                // 4. Реалистичный изгиб: при отклонении вбок травинка слегка прижимается к земле
                float bendDir = lerp(-1.0, 1.0, _AnchorTop); // Нависающая поджимается вверх, растущая — вниз
                v.vertex.y += abs(totalWind) * _BendDown * bendDir;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;

                // 5. Легкое затемнение у корней для объема (не влияет на тень, если у нее свой цвет)
                float shadowMask = lerp(1.0 - _RootShadow, 1.0, tipFactor);
                o.color = v.color * _Color * fixed4(shadowMask, shadowMask, shadowMask, 1.0);

                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                return tex2D(_MainTex, i.uv) * i.color;
            }
            ENDCG
        }
    }
}
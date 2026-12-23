Shader "Custom/FoliageWind"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Speed ("Wind Speed", Float) = 2.0
        _Strength ("Wind Strength", Float) = 0.05
        _VineLength ("Total Length (Units)", Float) = 3.0
        _PhaseSpread ("Random Phase Spread", Float) = 2.37
        [Toggle] _AnchorTop ("Anchor Top (For Hanging Vines)", Float) = 1
        [Toggle] _UseQuadUV ("Use Standard UV (For 3D Quad)", Float) = 0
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
            float _VineLength;
            float _PhaseSpread;
            float _AnchorTop;
            float _UseQuadUV;

            v2f vert (appdata v) {
                v2f o;
                
                // 1. Вычисляем градиент изгиба (для Sprite Tiled или для 3D Quad)
                float tiledY = saturate((v.vertex.y / max(_VineLength, 0.001)) + 0.5);
                float baseY = lerp(tiledY, v.uv.y, _UseQuadUV);
                
                // Закрепляем верх (лианы) или низ (трава)
                float weight = lerp(baseY, 1.0 - baseY, _AnchorTop);
                weight = weight * weight; // Плавный изгиб от основания к кончику

                // 2. Мировая позиция центра объекта (гарантирует синхронность с тенью)
                float3 worldPos = mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).xyz;
                float phaseOffset = (worldPos.x * _PhaseSpread + worldPos.y * 1.13);

                // 3. Основная волна + дополнительный порыв ветра
                float mainWave = sin(_Time.y * _Speed + phaseOffset);
                float gustWave = sin(_Time.y * (_Speed * 0.43) + phaseOffset * 1.7) * 0.35;

                // 4. Инверсия направления, если объект отзеркален по X (Scale X = -1)
                float dir = sign(unity_ObjectToWorld[0][0]);
                if (dir == 0) dir = 1;

                // Важно: умножаем на dir в локальных координатах, чтобы при отрицательном Scale X 
                // ветер визуально шел в противоположную сторону в мировом пространстве
                float wave = (mainWave + gustWave) * _Strength * weight;
                v.vertex.x += wave;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                return tex2D(_MainTex, i.uv) * i.color;
            }
            ENDCG
        }
    }
}
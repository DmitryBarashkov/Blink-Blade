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
        _LightWrap ("Light Wrap (Softness)", Range(0, 1)) = 0.25
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "DisableBatching"="True"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        CGPROGRAM
        #pragma surface surf FoliageWrapped alpha:fade vertex:vert nofog nolightmap nodynlightmap keepalpha noinstancing

        sampler2D _MainTex;
        fixed4 _Color;
        fixed4 _RendererColor;
        float _Speed;
        float _Strength;
        float _VineLength;
        float _PhaseSpread;
        float _AnchorTop;
        float _UseQuadUV;
        half _LightWrap;

        struct Input
        {
            float2 uv_MainTex;
            fixed4 color;
        };

        void vert(inout appdata_full v, out Input o)
        {
            // 1. Градиент изгиба (для Sprite Tiled или для 3D Quad)
            float tiledY = saturate((v.vertex.y / max(_VineLength, 0.001)) + 0.5);
            float baseY = lerp(tiledY, v.texcoord.y, _UseQuadUV);

            // Закрепляем верх (лианы) или низ (трава)
            float weight = lerp(baseY, 1.0 - baseY, _AnchorTop);
            weight = weight * weight;

            // 2. Мировая позиция центра объекта (синхронность с тенью)
            float3 worldPos = mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).xyz;
            float phaseOffset = (worldPos.x * _PhaseSpread + worldPos.y * 1.13);

            // 3. Основная волна + порыв ветра
            float mainWave = sin(_Time.y * _Speed + phaseOffset);
            float gustWave = sin(_Time.y * (_Speed * 0.43) + phaseOffset * 1.7) * 0.35;

            // 4. Инверсия направления, если объект отзеркален по X (Scale X = -1)
            float dir = sign(unity_ObjectToWorld[0][0]);
            if (dir == 0) dir = 1;

            float wave = (mainWave + gustWave) * _Strength * weight * dir;
            v.vertex.x += wave;

            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.color = v.color * _Color * _RendererColor;
        }

        half4 LightingFoliageWrapped(SurfaceOutput s, half3 lightDir, half atten)
        {
            // abs() не даёт спрайту провалиться в чёрный, если он развёрнут от источника света
            half NdotL = abs(dot(s.Normal, lightDir));
            half wrapped = saturate((NdotL + _LightWrap) / (1.0 + _LightWrap));

            half4 c;
            c.rgb = s.Albedo * _LightColor0.rgb * (wrapped * atten);
            c.a = s.Alpha;
            return c;
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * IN.color;
            o.Albedo = c.rgb * c.a;
            o.Alpha = c.a;
        }
        ENDCG
    }

    Fallback "Sprites/Diffuse"
}
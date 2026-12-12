Shader "Custom/BuiltInFresnelRim"
{
    Properties
    {
        [HDR] _Color ("外圈顏色 (Rim Color)", Color) = (0, 0.8, 1, 1)
        _Power ("外圈粗細 (Power)", Range(0.5, 8.0)) = 3.0
        _Intensity ("發光強度 (Intensity)", Range(0.5, 5.0)) = 1.5
    }
    SubShader
    {
        // 設定為透明渲染佇列
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100

        ZWrite Off
        // 實色透明用 SrcAlpha OneMinusSrcAlpha；想要能量發光疊加感可改為 Blend SrcAlpha One
        Blend SrcAlpha OneMinusSrcAlpha
        // 若想連圓柱背面外圈一起看到，可將下方的 Back 改為 Off
        Cull Back

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldViewDir : TEXCOORD1;
            };

            fixed4 _Color;
            float _Power;
            float _Intensity;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldViewDir = normalize(WorldSpaceViewDir(v.vertex));
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 normal = normalize(i.worldNormal);
                float3 viewDir = normalize(i.worldViewDir);

                // 計算 Fresnel 菲涅爾效應：正對鏡頭為 0（透明），邊緣為 1（顯示）
                float fresnel = pow(1.0 - saturate(dot(normal, viewDir)), _Power);

                fixed4 col = _Color * _Intensity;
                col.a = saturate(fresnel * _Color.a);
                return col;
            }
            ENDCG
        }
    }
}
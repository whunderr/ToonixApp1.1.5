// Upgrade NOTE: replaced 'glstate_matrix_mvp' with 'UNITY_MATRIX_MVP'
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "2D/NewToonBasic" {
Properties {
 _Color ("Main Color", Color) = (0.5,0.5,0.5,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _DistMelt ("Dist Melt", Range(-10,10)) = 0
}
SubShader { 
 Tags { "RenderType"="Opaque" }
 Pass {
  Name "BASE"
  Tags { "RenderType"="Opaque" }
  AlphaTest Greater 0.1
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  sampler2D _MainTex;
  float4 _MainTex_ST;
  fixed4 _Color;
  float _DistMelt;

  struct appdata {
   float4 vertex : POSITION;
   float2 texcoord : TEXCOORD0;
  };

  struct v2f {
   float4 pos : SV_POSITION;
   float2 uv : TEXCOORD0;
  };

  v2f vert(appdata v) {
   v2f o;
   float4 clipPos = UnityObjectToClipPos(v.vertex);
   o.pos = clipPos;
   o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
   if (clipPos.y < _DistMelt) {
    o.pos.y = _DistMelt;
    o.pos.xz = float2(0.0, 0.0);
   }
   return o;
  }

  fixed4 frag(v2f i) : COLOR {
   fixed4 c = tex2D(_MainTex, i.uv) * _Color;
   c.rgb *= 2.0;
   return c;
  }
  ENDCG
 }
}
SubShader { 
 Tags { "RenderType"="Opaque" }
 UsePass "2D/Texture Color"
}
Fallback "2D/Texture Color"
}

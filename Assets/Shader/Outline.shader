// Upgrade NOTE: replaced 'glstate_matrix_invtrans_modelview0' with 'UNITY_MATRIX_IT_MV'
// Upgrade NOTE: replaced 'glstate_matrix_mvp' with 'UNITY_MATRIX_MVP'
// Upgrade NOTE: replaced 'glstate_matrix_projection' with 'UNITY_MATRIX_P'
// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Toon/Outlineline" {
Properties {
 _Color ("Main Color", Color) = (0.5,0.5,0.5,1)
 _OutlineColor ("Outline Color", Color) = (0,0,0,1)
 _Outline ("Outline width", Range(0.002,0.03)) = 0.005
 _Dist ("Outline Dist", Range(0,0.5)) = 0.05
 _DistMelt ("Dist Melt", Range(-10,10)) = 0
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _FaceTex ("Face Overlay", 2D) = "white" {}
 _FaceOn ("Face Overlay On", Float) = 0
}
SubShader { 
 Tags { "RenderType"="Transparent" }
 UsePass "2D/NewToonBasic/BASE"
 Pass {
  Name "FACE"
  Tags { "LIGHTMODE"="Always" "RenderType"="Transparent" }
  Blend SrcAlpha OneMinusSrcAlpha
  ZWrite Off
  Cull Back
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  sampler2D _FaceTex;
  float _FaceOn;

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
   o.pos = UnityObjectToClipPos(v.vertex);
   o.uv = v.texcoord;
   return o;
  }

  fixed4 frag(v2f i) : COLOR {
   fixed4 c = tex2D(_FaceTex, i.uv);
   c.a *= _FaceOn;
   return c;
  }
  ENDCG
 }
 Pass {
  Name "OUTLINE"
  Tags { "LIGHTMODE"="Always" "RenderType"="Transparent" }
  Blend SrcAlpha OneMinusSrcAlpha
  ColorMask RGB
  ZTest LEqual
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  float4 _OutlineColor;
  float _Outline;
  float _DistMelt;
  float _Dist;

  struct appdata {
   float4 vertex : POSITION;
   float3 normal : NORMAL;
  };

  struct v2f {
   float4 pos : SV_POSITION;
   float4 color : COLOR;
  };

  v2f vert(appdata v) {
   v2f o;
   float4 clipPos = UnityObjectToClipPos(v.vertex);
   float3 norm = mul((float3x3)UNITY_MATRIX_IT_MV, normalize(v.normal));
   float2 offset = norm.xy * 3.0;
   offset.x *= UNITY_MATRIX_P[0][0];
   offset.y *= UNITY_MATRIX_P[1][1];
   o.pos = clipPos;
   o.pos.xy = clipPos.xy + offset * _Outline;
   o.pos.z = clipPos.z - _Dist;
   if (o.pos.y <= _DistMelt) {
    o.pos.y = _DistMelt;
    o.pos.xz = float2(0.0, 0.0);
   }
   o.color = _OutlineColor;
   return o;
  }

  fixed4 frag(v2f i) : COLOR {
   return i.color;
  }
  ENDCG
 }
}
SubShader { 
 Tags { "RenderType"="Opaque" }
 UsePass "2D/NewToonBasic/BASE"
 Pass {
  Name "BASE"
  Tags { "LIGHTMODE"="Always" "RenderType"="Opaque" }
  Blend SrcAlpha OneMinusSrcAlpha
  ColorMask RGB
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  float4 _OutlineColor;
  float _Outline;
  float _DistMelt;
  float _Dist;

  struct appdata {
   float4 vertex : POSITION;
   float3 normal : NORMAL;
  };

  struct v2f {
   float4 pos : SV_POSITION;
   float4 color : COLOR;
  };

  v2f vert(appdata v) {
   v2f o;
   float4 clipPos = UnityObjectToClipPos(v.vertex);
   float3 norm = mul((float3x3)UNITY_MATRIX_IT_MV, normalize(v.normal));
   float2 offset = norm.xy * 3.0;
   offset.x *= UNITY_MATRIX_P[0][0];
   offset.y *= UNITY_MATRIX_P[1][1];
   o.pos = clipPos;
   o.pos.xy = clipPos.xy + offset * _Outline;
   if (o.pos.y <= _DistMelt) {
    o.pos.y = _DistMelt;
    o.pos.xz = float2(0.0, 0.0);
   }
   o.color = _OutlineColor;
   return o;
  }

  fixed4 frag(v2f i) : COLOR {
   return i.color;
  }
  ENDCG
 }
}
Fallback "2D/NewToonBasic"
}

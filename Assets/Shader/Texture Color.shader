Shader "2D/Texture Color" {
Properties {
 _Color ("Color Tint", Color) = (1,1,1,1)
 _MainTex ("Texture", 2D) = "" {}
}
SubShader { 
 Pass {
  SetTexture [_MainTex] { ConstantColor [_Color] combine texture * constant }
 }
}
}
Shader "2D/Texture Only" {
Properties {
 _MainTex ("Texture", 2D) = "" {}
}
SubShader { 
 Pass {
  Cull Off
  SetTexture [_MainTex] { combine texture, texture alpha }
 }
}
}
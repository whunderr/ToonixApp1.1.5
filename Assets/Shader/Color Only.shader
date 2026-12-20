Shader "2D/Color Only" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
}
SubShader { 
 Pass {
  Color [_Color]
 }
}
}
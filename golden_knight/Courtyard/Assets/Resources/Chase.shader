Shader "Foundry/Chase" {
 Properties { _Running("Power",Float)=0 }
 SubShader { Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Running;
 struct V {float4 pos:SV_POSITION;float2 radius:TEXCOORD0;};
 V vert(appdata_base v){
  V o;o.pos=UnityObjectToClipPos(v.vertex);
  o.radius=mul(unity_ObjectToWorld,v.vertex).xy-float2(0,2.96);return o;
 }
 float4 frag(V i):SV_Target{
  float a=atan2(i.radius.y,i.radius.x)/6.2831853;
  float led=floor(a*96+.5)/96;
  float trail=frac(led*3+_Time.y*.77);
  float pulse=exp2(-trail*7);
  return float4(.17+.1*_Running+_Running*pulse*3.1,.008+_Running*pulse*pulse*.34,.004+.035*pulse,1);
 }
 ENDCG
 }}
}

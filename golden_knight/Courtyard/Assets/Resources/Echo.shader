Shader "Foundry/Echo" {
 Properties { _Start("First lamp",Float)=2 _Width("Span",Float)=6 _Age("Time",Float)=-1 }
 SubShader { Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Start,_Width,_Age;
 struct V{float4 pos:SV_POSITION;float u:TEXCOORD0;};
 V vert(appdata_base v){
  V o;
  o.pos=UnityObjectToClipPos(v.vertex);
  o.u=saturate((abs(v.vertex.x)-_Start)/_Width);
  return o;
 }
 float4 frag(V i):SV_Target{
  float t=_Age-.58*i.u;
  float lit=smoothstep(-.04,.028,t);
  float flash=exp(-max(0,t)*8);
  return float4(float3(.023,.016,.011)+float3(1,.41,.083)*lit*(.92+flash*4.1),1);
 }
 ENDCG
 }}
}

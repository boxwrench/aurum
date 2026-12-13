Shader "Foundry/Echo" {
 Properties {
  _Start("First lamp",Float)=2
  _Width("Span",Float)=6
  _Pulse("Age and power",Vector)=(-1,0,0,0)
  _Halo("Scatter",Float)=0
  _Dst("Destination",Float)=0
  _Write("Depth",Float)=1
 }
 SubShader { Pass {
 Blend One [_Dst]
 ZWrite [_Write]
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Start,_Width,_Halo;
 float4 _Pulse;
 struct V{float4 pos:SV_POSITION;float3 data:TEXCOORD0;};
 V vert(appdata_base v){
  V o;
  o.pos=UnityObjectToClipPos(v.vertex);
  o.data=float3(v.texcoord.xy*2-1,saturate((abs(v.vertex.x)-_Start)/_Width));
  return o;
 }
 float4 frag(V i):SV_Target{
  float u=i.data.z;
  float t=_Pulse.x-.62*u;
  float lit=smoothstep(-.018,.045,t);
  float flash=exp(-max(0,t)*7);
  float back=exp(-abs(_Pulse.x-.71-.46*(1-u))*16);
  float3 amber=float3(1,.36,.065);
  float3 hot=float3(1,.83,.51);
  float3 col=lit*_Pulse.y*(amber*(.76+back*1.55)+hot*flash*2.6);
  if(_Halo>.5){
   float2 d=abs(i.data.xy);
   float scatter=exp(-dot(d,d)*5)*exp(-length(d)*4);
   float streak=exp(-d.y*56-d.x*4);
   return float4(col*(scatter*.58+streak*.24),0);
  }
  return float4(float3(.052,.033,.016)+col,1);
 }
 ENDCG
 }}
}

Shader "Foundry/SovereignMist" {
 Properties {
  _Grain("Dust",2D)="gray"{}
  _Seed("Gallery",Float)=0
  _Motion("Drift",Float)=1
  _Pulse("Age and power",Vector)=(-1,0,0,0)
 }
 SubShader { Tags {"Queue"="Transparent"} Pass {
 Blend One One
 ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Seed,_Motion;
 float4 _Pulse;
 sampler2D _Grain;
 struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(appdata_base v){
  V o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;return o;
 }
 float4 frag(V i):SV_Target{
  float2 uv=i.uv;
  float time=_Motion*_Time.y;
  float2 p=uv*float2(.48,1.34)+_Seed;
  float fog=tex2D(_Grain,p*.43+float2(time*.021,-time*.019)).r;
  float dust=tex2D(_Grain,p+float2(-time*.013,-time*.036)).g;
  float x=(uv.x-.5)*2;
  float edge=smoothstep(0,.36,uv.y)*smoothstep(0,.28,1-uv.y);
  float rays=.25+.75*tex2D(_Grain,float2(x*.39+_Seed,time*.005)).r;
  float haze=edge*pow(saturate(1-x*x),2)*(.19+fog*dust*2.9)*rays;
  float age=_Pulse.x;
  float hot=smoothstep(.03,.45,age)*exp(-max(0,age-.48)*2.2);
  float3 sky=float3(.09,.16,.22)*lerp(.32,1,age<0?1:_Pulse.y);
  float3 flare=float3(1,.47,.125)*_Pulse.y*(hot*.95+.11);
  return float4(haze*(sky+flare),0);
 }
 ENDCG
 }}
}

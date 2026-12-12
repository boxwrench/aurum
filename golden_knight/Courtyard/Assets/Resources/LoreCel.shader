Shader "Foundry/LoreCel"{
 Properties{
  _Color("Linear pigment",Color)=(1,1,1,1)
  _MainTex("Cloth",2D)="white"{}
  _Architecture("Set",Float)=0
  _Emit("Emission",Float)=0
  _Metal("Metal",Float)=0
  _Cloth("Weave",Float)=0
 }
 SubShader{Tags{"RenderType"="Opaque"} Pass{Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _AegisPower;
 float _Architecture,_Emit,_Metal,_Cloth;
 float4 _Color,_HeroPos; sampler2D _MainTex;
 struct V{float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
 V vert(appdata_base v){
  V o;o.pos=UnityObjectToClipPos(v.vertex);o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
  o.n=UnityObjectToWorldNormal(v.normal);o.uv=v.texcoord;return o;
 }
 float band(float v,float t){float w=clamp(fwidth(v)*.48,.002,.04);return smoothstep(t-w,t+w,v);}
 float4 frag(V i):SV_Target{
  if(_Emit>0)return float4(_Color.rgb*_Emit,1);
  float3 delta=_WorldSpaceCameraPos-i.p;
  float3 n=normalize(i.n),v=normalize(delta);
  if(_Cloth>.5&&dot(n,v)<0)n=-n;
  float3 r=reflect(-v,n);
  float3 key=normalize(float3(.12,1,.19));
  float lum=saturate(dot(n,key))*.82;
  float3 pigment=_Color.rgb;
  float facet=1;
  if(_Architecture>.5){
   float3 d=float3(abs(i.p.x)-3.55,i.p.y-2.26,i.p.z+1.15);
   float3 e=float3(abs(i.p.x)-6,i.p.y-2.26,i.p.z+7.1);
   float3 f=float3(abs(i.p.x)-2.6,i.p.y-2.55,i.p.z-10);
   float lamps=.35/(.65+min(dot(d,d),min(dot(e,e),dot(f,f))));
   float3 hall=float3(abs(i.p.x)-4.05,i.p.y-2.55,abs(i.p.z-22.25)-5.55);
   lamps+=.85/(.85+dot(hall,hall));
   // Bands come only from smooth fields (lamp pools), so ribbed facets cannot tear them.
   // Facet direction shades continuously after banding.
   lum=.13+lamps;
   // Punch: three flat tones per facet (each rib is one normal, so steps stay clean).
   float side=saturate(dot(n,normalize(float3(.55,.3,-.78))))+.1*saturate(dot(n,key));
   facet=lerp(.14,.52,band(side,.28));
   facet=lerp(facet,1.2,band(side,.7));
   pigment+=lamps*float3(.32,.1,.012);
  }else{
   // Soft overhead pool follows the moving knight. The bands stay sharp in motion.
   lum+=.117*saturate(dot(n,normalize(float3(.63,.1,-.74))));
   lum*=1-smoothstep(.45,1.2,length(i.p.xz-_HeroPos.xz));
   if(_Cloth>.5)pigment*=.45+tex2D(_MainTex,i.uv).rgb*3;
  }
  float3 light=lerp(float3(.022,.026,.034),float3(.28,.32,.39),band(lum,.10));
  light=lerp(light,float3(.90,.95,1),band(lum,.401));
  float3 col=pigment*light*facet;
  if(_Architecture>.5&&i.p.z>15){
   float2 offset=i.p.xy-float2(0,2.96);
   float3 toCore=float3(0,2.96,27.7)-i.p;
   float falloff=1/(.7+dot(toCore,toCore));
   float3 dir=normalize(toCore);
   float gleam=pow(saturate(dot(r,dir)),16);
   col+=float3(1,.018,.004)*_AegisPower*falloff*(.14+.44*saturate(dot(n,dir))+3.5*gleam);
   float ring=abs(length(offset)-2.95);
   col+=float3(.19,.084,.021)*saturate(1-ring*4)*smoothstep(27,28,i.p.z);
   col+=float3(.018,.023,.031)*saturate(1-abs(i.p.x)*.6)*saturate(n.y);
  }
  if(_Architecture<.5){
   float spec=pow(saturate(dot(r,key)),8);
   spec=max(spec,pow(saturate(dot(r,normalize(float3(-.9,.42,-.36)))),15));
   float rim=band(1-abs(dot(n,v)),.80);
   spec=max(spec,pow(saturate(dot(r,normalize(float3(.92,.31,.23)))),14));
   col+=band(spec,.55)*lerp(.25,.85,step(.5,_Metal));
   col+=rim*.75*float3(1,.58,.22);
   if(_Cloth>.5)col=col*.38+float3(.002,.003,.005);
  }
  col=lerp(col,float3(.011,.013,.017),.75*saturate((length(delta)-4)/18));
  return float4(LinearToGammaSpace(max(col,0)),1);
 }
 ENDCG
 }}
}

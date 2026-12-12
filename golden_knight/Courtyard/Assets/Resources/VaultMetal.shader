Shader "Foundry/VaultMetal"{
 Properties{ _Color("Base",Color)=(1,1,1,1) _Grain("Noise",2D)="gray"{} _Glossiness("Polish",Float)=.5 _Metallic("Metal",Float)=.5 }
 SubShader{Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Color;float _Glossiness,_Metallic;sampler2D _Grain;
 struct V{float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;};
 float3 _Origin;
 V vert(appdata_base v){
  V o;o.pos=UnityObjectToClipPos(v.vertex);
  o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
  o.n=UnityObjectToWorldNormal(v.normal);
  return o;
 }
 float4 frag(V i):SV_Target{
  float3 p=i.world-_Origin;
  float3 v=normalize(_WorldSpaceCameraPos-i.world);
  float3 n=normalize(i.n);
  float2 uv=p.xz+float2(.48,1)*p.y;
  float grain=tex2D(_Grain,uv*1.4).r;
  float3 r=reflect(-v,n);
  float3 cool=float3(.49,.72,1);
  float3 warm=float3(1,.45,.13);
  float3 base=_Color.rgb*(.59+.68*grain);
  float3 col=base*cool*(.34+.58*saturate(n.y-n.z*.52));
  // Broad skylight along the full length of the ribs.
  float key=pow(saturate(dot(r,normalize(float3(.25,.62,-.89)))),20);
  col+=cool*(key*.35+.135*pow(1-saturate(dot(n,v)),4))*_Glossiness;
  for(int side=-1;side<=1;side+=2){
   for(int j=0;j<3;j++){
    float3 d=float3(side*2.95,1.98,-2-4*j)-p;
    float3 l=normalize(d);
    float spec=pow(saturate(dot(l,r)),32+grain*36);
    col+=warm*(.085+base*2*saturate(dot(l,n))+spec*4*_Glossiness)/(.69+dot(d,d));
   }
  }
  float haze=1-exp(-.00077*dot(i.world-_WorldSpaceCameraPos,i.world-_WorldSpaceCameraPos));
  return float4(lerp(col,float3(.115,.17,.22),haze),1);
 }
 ENDCG
 }}
}

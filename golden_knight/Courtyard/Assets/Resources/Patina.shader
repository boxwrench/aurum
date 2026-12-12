Shader "Foundry/Patina"{
 Properties{ _Color("Base",Color)=(1,1,1,1) _Grain("Noise",2D)="gray"{} _Glossiness("Polish",Float)=.5 _Metallic("Metal",Float)=.5 }
 SubShader{Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Color;float _Glossiness,_Metallic;sampler2D _Grain;
 struct V{float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float3 light:TEXCOORD2;};
 V vert(appdata_base v){
 V o;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.n=UnityObjectToWorldNormal(v.normal);
 float3 d=abs(o.world)-float3(3.55,2.26,1.15);
 float3 d2=abs(o.world)-float3(6,2.26,7.1);
 float3 d3=abs(o.world)-float3(2.6,2.55,10);
 o.light=float3(1,.5,.18)*(.42/(.36+dot(d,d))+.4/(.36+dot(d2,d2))+.47/(.43+dot(d3,d3)));
 return o;}
 float4 frag(V i):SV_Target{
 float3 n=normalize(i.n),view=normalize(_WorldSpaceCameraPos-i.world);
 float3 p=i.world;
 float2 uv=float2(p.x+p.z*.86,p.y+.23*p.z);
 float3 grain=tex2D(_Grain,uv*.35).rgb;
 float grit=grain.r*.56+grain.g*.3+grain.b*.14;
 float3 r=reflect(-view,n);
 float sky=max(0,n.y*.55+.38+n.x*.14);
 float shine=pow(saturate(dot(r,normalize(float3(.46,.52,.72)))),32)+pow(saturate(dot(r,normalize(float3(-.6,.37,-.73)))),40);
 float edge=pow(saturate(1-abs(dot(n,view))),3);
 float3 blue=float3(.66,.81,1);
 float3 col=_Color.rgb*(blue*(.32+sky)+i.light*1.45)*(.37+grit*1.1);
 float3 hall=float3(abs(p.x)-4.05,p.y-2.55,abs(p.z-22.25)-5.55);
 col+=float3(.32,.14,.04)/(.85+dot(hall,hall));
 col+= (shine*.64+edge*.42)*_Glossiness*(blue+i.light)*(.34+grit);
 col+=i.light*.12;
 col*=.5+.5*saturate(p.y*1.6);
 float distanceToEye=distance(_WorldSpaceCameraPos,p);
 float fog=1-exp(-distanceToEye*distanceToEye*.00136);
 return float4(lerp(col,float3(.108,.146,.185),fog),1);
 }
 ENDCG
 }}
}

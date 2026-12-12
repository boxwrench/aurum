Shader "Foundry/RelayOptics" {
 Properties { _LensMode("Lens",Float)=0 }
 SubShader {
 Tags { "RenderType"="Opaque" }
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 float _LensMode, _AegisPower;
 struct V {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;};
 V vert(appdata_base v){
  V o;o.pos=UnityObjectToClipPos(v.vertex);
  o.p=mul(unity_ObjectToWorld,v.vertex).xyz;o.n=UnityObjectToWorldNormal(v.normal);return o;
 }
 // GGX microfacets with Schlick Fresnel and Smith masking.
 float3 metal(float3 n,float3 v,float3 l,float3 tint,float rough){
  float3 h=normalize(l+v);
  float nl=saturate(dot(n,l)), nv=max(.001,dot(n,v)), nh=saturate(dot(n,h));
  float a=rough*rough,k=a*.5,d=nh*nh*(a*a-1)+1;
  float3 f=tint+(1-tint)*pow(1-saturate(dot(v,h)),5);
  return nl*a*a*f/(12.566*d*d*lerp(nv,1,k)*lerp(nl,1,k)+.00001);
 }
 float3 env(float3 r){
  float3 c=float3(.09,.14,.21)*saturate(r.y+.18);
  // Vertical service lamps split by their cage and the overhead clerestory.
  float az=abs(atan2(r.x,-r.z));
  float strip=(1-smoothstep(.046,.079,abs(az-1.12)))*(1-smoothstep(.28,.37,abs(r.y-.08)));
  c+=float3(2.6,1.67,.72)*strip*smoothstep(.012,.04,abs(r.y));
  c+=float3(.56,.32,.14)*(1-smoothstep(.014,.04,abs(az-.94)))*saturate(1-abs(r.y)*2);
  c+=float3(.36,.53,.7)*smoothstep(.55,.88,r.y)*smoothstep(.1,.35,cos(az*12));
  c+=float3(.51,.65,.8)*smoothstep(.89,.97,r.y);
  return c;
 }
 float4 frag(V i):SV_Target {
  float3 delta=i.p-float3(0,2.96,27.92);
  float3 v=normalize(_WorldSpaceCameraPos-i.p), n=normalize(i.n);
  if(_LensMode>1.5){
   // Reuse the dial glass in the local plane of the downward-facing ceiling lens.
   delta=(i.p-float3(0,6.56,22.25)).xzy*(.81/.48);
   v=v.xzy;
  }
  float3 ruby=float3(1,.012,.002);
  float3 c;
  if(_LensMode>.5){
   float2 uv=delta.xy/.81;
   float r=length(uv);
   clip(1-r);
   // The emitter sits behind a shallow convex glass window.
   float z=sqrt(saturate(1-dot(uv,uv)*.73));
   n=normalize(float3(.85*uv,-z));
   float3 ray=refract(-v,n,1/1.51);
   float2 p=uv+ray.xy*(.23+.14*z);
   float rad=length(p);
   float3 reflection=env(reflect(-v,n));
   float fres=.041+.959*pow(1-saturate(dot(n,v)),5);
   float a=atan2(p.y,p.x);
   float inner=1-smoothstep(.68,.698,rad);
   float grooves=.45+.55*sin(118*rad);
   c=float3(.007,.011,.019)+ruby*(.009+.045*_AegisPower)*grooves;
   float teeth=.18+.65*smoothstep(.46,.82,cos(48*a));
   c+=float3(.34,.17,.062)*(1-inner)*(1-smoothstep(.88,.9,rad))*teeth;
   c+=float3(.28,.15,.061)*exp(-130*abs(rad-.684));
   c+=ruby*.25*_AegisPower*exp(-110*abs(rad-.624));
   c+=float3(.06,.12,.16)*exp(-95*abs(r-.91));
   float aperture=1-smoothstep(.61,.7,rad);
   float bar=clamp(floor(p.x/.196+.5),-2,2);
   float2 q=abs(p-float2(bar*.196,0))-float2(.032,.605-.18*abs(bar));
   float sd=length(max(q,0))+min(max(q.x,q.y),0)-.016;
   float aa=max(.003,fwidth(sd));
   float filament=1-smoothstep(-aa,aa,sd);
   float power=_AegisPower*aperture;
   c+=ruby*power*(.15+.8*exp(-max(0,sd)*19)+filament*3);
   c+=float3(1,.36,.12)*filament*power*power*1.12;
   c+=ruby*power*.36*exp(-36*abs(p.y))*(1-abs(p.x));
   c+=reflection*(fres+.22)+float3(.3,.46,.63)*fres;
   c+=float3(.9,.98,1)*pow(saturate(dot(reflect(-v,n),normalize(float3(-.62,.64,-.46)))),95)*2;
   c+=float3(.33,.61,.84)*smoothstep(.26,.71,uv.y)*exp(-30*abs(r-.84));
   c+=ruby*power*.08*exp(-160*abs(uv.y+.025))*(1-r);
   c*=1-.68*smoothstep(.91,1,r);
  }else{
   float d=length(delta.xy);
   float grain=frac(sin(dot(floor(i.p.xy*450),float2(12.9898,78.233)))*43758.545);
   float3 brass=float3(.92,.51,.19);
   c=brass*(.057+.033*grain+.014*sin(d*520));
   c+=env(reflect(-v,n))*brass*.84;
   for(int s=-1;s<=1;s+=2){
    float3 l=normalize(float3(s*4,1,-3)-delta);
    c+=metal(n,v,l,brass,.35)*float3(3,2.4,1.8);
   }
   float3 l=normalize(float3(0,0,-.2)-delta);
   c+=ruby*_AegisPower*(.035+.85*saturate(dot(n,l))+3*metal(n,v,l,brass,.32))/(.2+d*d);
  }
  return float4(LinearToGammaSpace(c/(1+c)),1);
 }
 ENDCG
 }
 }
}

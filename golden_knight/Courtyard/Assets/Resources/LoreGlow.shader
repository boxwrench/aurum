Shader "Foundry/LoreGlow"{
 Properties{_MainTex("Frame",2D)="white"{} _Bloom("Bloom",2D)="black"{}}
 SubShader{
 Cull Off ZWrite Off ZTest Always
 CGINCLUDE
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Bloom,_CameraDepthNormalsTexture;
 float4 _MainTex_TexelSize,_Lens,_Ink,_CameraDepthNormalsTexture_TexelSize;
 float4 highlights(v2f_img i):SV_Target{
  float3 c=tex2D(_MainTex,i.uv).rgb;
  return float4(c*smoothstep(.74,.86,max(c.r,max(c.g,c.b))),1);
 }
 float4 blur(v2f_img i):SV_Target{
  float2 a=_MainTex_TexelSize.xy*1.45;
  return .25*(tex2D(_MainTex,i.uv+a)+tex2D(_MainTex,i.uv-a)+tex2D(_MainTex,i.uv+a*float2(-1,1))+tex2D(_MainTex,i.uv+a*float2(1,-1)));
 }
 float4 ink(v2f_img i):SV_Target{
  float2 t=abs(_MainTex_TexelSize.xy)*.85;
  float3 c=tex2D(_MainTex,i.uv).rgb;
  float3 l=tex2D(_MainTex,i.uv-float2(t.x,0)).rgb;
  float3 u=tex2D(_MainTex,i.uv+float2(0,t.y)).rgb;
  float3 edge=max(abs(c-l),abs(c-u));
  float strength=smoothstep(.115,.42,max(edge.r,max(edge.g,edge.b)))*.3;
  // Geometric ink: silhouettes from depth jumps, creases from normal turns.
  float2 duv=i.uv;
  #if UNITY_UV_STARTS_AT_TOP
  if(_MainTex_TexelSize.y<0)duv.y=1-duv.y;
  #endif
  float2 o=abs(_CameraDepthNormalsTexture_TexelSize.xy)*_Ink.x;
  float d1,d2,d3,d4;float3 n1,n2,n3,n4;
  DecodeDepthNormal(tex2D(_CameraDepthNormalsTexture,duv+o),d1,n1);
  DecodeDepthNormal(tex2D(_CameraDepthNormalsTexture,duv-o),d2,n2);
  DecodeDepthNormal(tex2D(_CameraDepthNormalsTexture,duv+o*float2(-1,1)),d3,n3);
  DecodeDepthNormal(tex2D(_CameraDepthNormalsTexture,duv+o*float2(1,-1)),d4,n4);
  float dmin=min(min(d1,d2),min(d3,d4))*_ProjectionParams.z;
  float jump=max(abs(d1-d2),abs(d3-d4))*_ProjectionParams.z/max(dmin,.05);
  float turn=max(1-dot(n1,n2),1-dot(n3,n4));
  float edgeInk=max(smoothstep(.05,.11,jump),.42*smoothstep(.62,.85,turn)*step(dmin,_Ink.w));
  edgeInk*=lerp(1,.4,smoothstep(_Ink.z,_Ink.w,dmin));
  strength=max(strength,edgeInk*_Ink.y);
  c=lerp(c,float3(.008,.009,.012),strength*(1-smoothstep(.58,.94,max(c.r,max(c.g,c.b)))));
  float3 bloom=tex2D(_Bloom,i.uv).rgb;
  c=1-(1-c)*(1-bloom*.52);
  float2 dist=(i.uv-_Lens.xy)/abs(_MainTex_TexelSize.xy)/max(.8,_Lens.z);
  float2 halo=dist*float2(.19,.59);
  float2 center=dist*float2(.66,1.24);
  c+=_Lens.w*(float3(.56,.008,0)*exp(-dot(halo,halo))+float3(1,.28,.12)*exp(-dot(center,center)));
  return float4(c,1);
 }
 ENDCG
 Pass{
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment highlights
 ENDCG
 }
 Pass{
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment blur
 ENDCG
 }
 Pass{
 CGPROGRAM
 #pragma vertex vert_img
 #pragma fragment ink
 ENDCG
 }
 }}

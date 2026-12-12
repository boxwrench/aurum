Shader "Foundry/Downpour"{
 SubShader{ Tags{"Queue"="Transparent+50"} Pass{ZWrite Off Cull Off Blend SrcAlpha One
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct V{float4 pos:SV_POSITION;float strength:TEXCOORD0;};
 V vert(appdata_full v){
 V o;
 float3 p=v.vertex.xyz;
 p.y=frac(p.y-_Time.y*(1.13+v.color.r*.55))*9-3;
 p.x+=p.y*.16;
 float3 center=mul(unity_ObjectToWorld,float4(0,0,0,1)).xyz;
 float4 eye=mul(UNITY_MATRIX_V,float4(p+center,1));
 eye.x+=(v.texcoord.x-.5)*.012;
 eye.y+=v.texcoord.y*.31;
 eye.x+=v.texcoord.y*.043;
 o.pos=mul(UNITY_MATRIX_P,eye);o.strength=(.049+v.color.g*.14)*saturate(-eye.z*.6)*saturate((14.8-abs(center.z+p.z))*2);return o;
 }
 float4 frag(V i):SV_Target{return float4(.62,.76,.88,i.strength);}
 ENDCG
 }}}

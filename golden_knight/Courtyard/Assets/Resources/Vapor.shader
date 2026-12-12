Shader "Foundry/Vapor"{
 Properties{_Color("Tint",Color)=(1,1,1,1) _Mode("Kind",Float)=0 _Grain("Noise",2D)="gray"{}}
 SubShader{Tags{"Queue"="Transparent"} Pass{Cull Off ZWrite Off Blend SrcAlpha One
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Color;float _Mode;sampler2D _Grain;
 struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(appdata_base v){V o;o.uv=v.texcoord;
 float3 w=mul(unity_ObjectToWorld,float4(0,0,0,1)).xyz;
 float2 size=float2(length(unity_ObjectToWorld._m00_m10_m20),length(unity_ObjectToWorld._m01_m11_m21));
 float4 p=mul(UNITY_MATRIX_V,float4(w,1));p.xy+=v.vertex.xy*size;o.pos=mul(UNITY_MATRIX_P,p);return o;}
 float4 frag(V i):SV_Target{
 float2 p=i.uv*2-1;
 float a=pow(saturate(1-length(p)),3);
 if(_Mode>.5){
 float2 uv=i.uv*float2(.54,.7)-_Time.y*float2(.025,.16);
 float n=tex2D(_Grain,uv).r*tex2D(_Grain,uv*.6-_Time.y*.04).g;
 a=saturate(1-dot(p,p))*smoothstep(.08,.7,n);
 }
 return float4(_Color.rgb,a*_Color.a);
 }
 ENDCG
 }}}

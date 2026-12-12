Shader "Foundry/Archive" {
 Properties { _Scanner("Scanner",Vector)=(0,0,0,0)
  _Tint("Metal",Color)=(0,0,0,1)
  _MainTex("Transmission",2D)="black"{} }
 SubShader { Pass { Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex; float4 _Tint,_Scanner;
 struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(appdata_base v){V o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;return o;}
 float4 frag(V i):SV_Target{
   float2 uv=float2(1-i.uv.x,i.uv.y);
   float2 edge=min(uv,1-uv);
   float fade=smoothstep(0,.12,edge.x)*smoothstep(0,.075,edge.y);
   float3 col=tex2D(_MainTex,uv).rgb*fade+_Tint.rgb;
   if(_Scanner.y>0){
    // Fixed to the painted visor in source pixels, independent of the view.
    float2 p=float2(uv.x,1-uv.y)*float2(1671,941)-float2(1144,230);
    float2 d=p-float2(_Scanner.x*27,0);
    float slit=1-smoothstep(30,37,abs(p.x));
    float core=exp(-dot(d*float2(.19,.47),d*float2(.19,.47)));
    float streak=exp(-abs(d.y)*.37-abs(d.x)*.091)*slit;
    float halo=exp(-length(d*float2(.056,.12)));
    col+=_Scanner.y*(float3(4,.18,.028)*core+float3(1.8,.012,.001)*streak+float3(.62,.003,0)*halo);
   }
   return float4(col,1);
 }
 ENDCG
 }}
}

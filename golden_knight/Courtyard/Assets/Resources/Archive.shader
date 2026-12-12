Shader "Foundry/Archive" {
 Properties { _Tint("Metal",Color)=(0,0,0,1)
  _MainTex("Transmission",2D)="black"{} }
 SubShader { Pass { Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex; float4 _Tint;
 struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(appdata_base v){V o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;return o;}
 float4 frag(V i):SV_Target{
   float2 uv=float2(1-i.uv.x,i.uv.y);
   float2 edge=min(uv,1-uv);
   float fade=smoothstep(0,.12,edge.x)*smoothstep(0,.075,edge.y);
   return float4(tex2D(_MainTex,uv).rgb*fade+_Tint.rgb,1);
 }
 ENDCG
 }}
}

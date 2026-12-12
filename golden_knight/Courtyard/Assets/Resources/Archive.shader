Shader "Foundry/Archive" {
 Properties { _MainTex("Transmission",2D)="black"{} }
 SubShader { Pass { Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(appdata_base v){V o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;return o;}
 float4 frag(V i):SV_Target{
   float2 uv=float2(1-i.uv.x,i.uv.y);
   return tex2D(_MainTex,uv);
 }
 ENDCG
 }}
}

Shader "Foundry/LorePlates" {
 Properties { _MainTex ("Reflection",2D)="black"{} _Grain ("Height",2D)="gray"{} }
 SubShader { Tags{"RenderType"="Opaque"} Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex, _Grain;
 float4 _HeroPos;
 struct v2f {float4 pos:SV_POSITION;float4 screen:TEXCOORD0; float3 world:TEXCOORD1;};
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.screen=ComputeScreenPos(o.pos);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;return o;}
 float4 frag(v2f i):SV_Target{
 float2 p=i.world.xz, tile=frac(p/float2(1.55,1.08)+.5);
 float2 q=abs(tile-.5); float rim=max(q.x,q.y);
 float3 grit=tex2D(_Grain,p*.22).rgb;
 float2 rough=tex2D(_Grain,p*float2(.8,2.6)).rg-.5;
 float wet=smoothstep(.36,.63,grit.r+.22*grit.g-.1);
 float2 uv=i.screen.xy/i.screen.w;uv.y=1-uv.y;
 float2 cell=frac(p*2)-.5;
 float t=frac(_Time.y*1.65+frac(sin(dot(floor(p*2),float2(37.7,83.2)))*359.3));
 float ring=sin((length(cell)-t*.46)*92)*saturate(1-abs(length(cell)-t*.46)*18)*(1-t);
 uv+=float2(rough.x*.04,(grit.b-.5)*.11+rough.y*.04)*(.92-.58*wet)+cell*ring*.037;
 float3 refl=tex2D(_MainTex,uv).rgb;
 float radius=length(i.world.xz-_HeroPos.xz);
 float pool=1-smoothstep(1.51,1.55,radius);
 float3 col=lerp(float3(.095,.105,.13),float3(.243,.255,.278),pool);
 col+=refl*(.08+.21*step(.49,wet)+.12*step(.77,wet))*(1-.72*pool);
 col+=.08*abs(ring)*wet;
 float seam=smoothstep(.487,.498,rim);
 col*=1-.36*seam;
 col+=float3(.08,.09,.1)*saturate(1-abs(rim-.485)*310);
 col*=.98-.48*step(length(q-.442),.016);
 float rail=abs(abs(p.x)-1.55);
 if(rail<.14) col=col*.32+step(.65,frac(p.y*13))*.092;
 if(abs(rail-.14)<.014) col=float3(.24,.182,.094)+refl*.13;
 float3 view=_WorldSpaceCameraPos-i.world;
 col*=.42+.58*smoothstep(.1,.58,length(i.world.xz-_HeroPos.xz));
 return float4(lerp(col,float3(.106,.116,.139),smoothstep(9,30,length(view))),1);
 }
 ENDCG
 } } }

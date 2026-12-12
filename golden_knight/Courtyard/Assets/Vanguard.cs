using UnityEngine;

public static partial class Yard {
 // The painting stays rigid at infinity. These nearer silhouettes occlude it from
 // different viewpoints. Keep a clear cone between the rail and the Sovereign.
 static void Vanguard(SovereignLift lift){
  Material ink=new Material(Resources.Load<Shader>("Archive"));
  ink.mainTexture=Texture2D.blackTexture;
  ink.SetColor("_Tint",new Color(.018f,.024f,.031f));
  Material ember=new Material(glow);
  ember.color=new Color(.63f,.32f,.09f);
  ember.SetColor("_EmissionColor",new Color(.98f,.32f,.055f));
  void Mist(float x,float y,float z,float w,float h,bool warm){
   var o=GameObject.CreatePrimitive(PrimitiveType.Quad);
   Object.Destroy(o.GetComponent<Collider>());
   o.name="Shaft haze";o.transform.SetParent(root,false);
   o.transform.localPosition=new Vector3(x,y,z);
   o.transform.localScale=new Vector3(w,h,1);
   var mat=new Material(Resources.Load<Shader>("Vapor"));
   mat.SetTexture("_Grain",grain);mat.SetFloat("_Mode",warm?0:1);
   mat.color=warm?new Color(1,.38f,.08f,.48f):new Color(.21f,.35f,.48f,.25f);
   var renderer=o.GetComponent<Renderer>();renderer.sharedMaterial=mat;
   renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  }
  void Sentinel(Vector3 p,float size){
   void Part(float x,float y,float z,float w,float h,float d,Material m){
    Piece(p+new Vector3(x,y,z)*size,new Vector3(w,h,d)*size,Quaternion.identity,m);
   }
   Part(0,1.19f,0,.49f,.68f,.33f,ink);
   Part(0,.68f,-.18f,.51f,.98f,.09f,black);
   Part(0,1.61f,0,.38f,.13f,.39f,brass);
   Part(0,1.78f,0,.27f,.29f,.3f,iron);
   Part(0,1.77f,.16f,.115f,.023f,.02f,ember);
   foreach(int s in new[]{-1,1}){
    Part(s*.13f,.44f,0,.17f,.89f,.21f,ink);
    Part(s*.29f,1.44f,0,.24f,.24f,.37f,steel);
    Part(s*.32f,1.12f,0,.14f,.59f,.18f,black);
   }
  }
  void Span(Vector3 a,Vector3 b,int bays,float size){
   Vector3 At(float u,float y)=>Vector3.Lerp(a,b,u)+Vector3.up*y;
   Girder(At(0,-.36f),At(1,-.36f),1.24f,.64f,iron);
   Girder(At(0,-.08f),At(1,-.08f),1.31f,.085f,brass);
   Girder(At(0,.52f)+Vector3.forward*.48f,At(1,.52f)+Vector3.forward*.48f,.07f,.065f,steel);
   for(int j=0;j<bays;j++){
    float u=(float)j/bays;
    var p=At(u,0);
    Sentinel(At((j+.45f)/bays,0),size);
    Piece(p+new Vector3(0,.26f,.48f),new Vector3(.054f,.56f,.064f),Quaternion.identity,brass);
    if(j%4!=0)continue;
    Piece(p+Vector3.down*.6f,new Vector3(.66f,.15f,1.39f),Quaternion.identity,steel);
    Piece(p+new Vector3(0,-.45f,.68f),new Vector3(.18f,.16f,.14f),Quaternion.identity,ember);
    Girder(At(u,-2.1f),At(Mathf.Min(1,u+.062f),-.54f),.17f,.23f,steel);
    if(j%8==0)Rod(p-Vector3.up*16,p-Vector3.up*.65f,.39f,iron);
   }
  }
  // Six galleries recede into the chamber. Each group shares one lit batch.
  for(int tier=0;tier<6;tier++){
   float z=-16-6*tier;
   float y=new[]{.29f,1.27f,2.8f,4.8f,7.7f,11.7f}[tier];
   float x0=tier%2==0?-1:1;
   float width=6+tier*3.3f;
   float offset=tier<2?2.1f:2.6f+tier;
   Vector3 Bay(float u)=>new Vector3(x0*(offset+width*u),y+u*(1+tier*.22f),z-u*3);
   var signal=lift.Gallery(tier,offset,width);
   Girder(Bay(0),Bay(1),.77f,.32f,iron);
   Girder(Bay(0)+Vector3.up*.28f,Bay(1)+Vector3.up*.28f,.084f,.067f,brass);
   for(int j=0;j<=12;j++){
    var p=Bay(j/12f);
    Rod(p,p+Vector3.up*.55f,.046f,steel);
    Rod(p+Vector3.up*.34f,p+Vector3.up*.61f,.083f+tier*.013f,signal);
    if(j%4!=0)continue;
    Rod(p-Vector3.up*19,p,.18f+tier*.046f,iron);
    Rod(p-Vector3.up*.68f,p-Vector3.up*.16f,.31f+tier*.043f,brass);
    if(j==0){
     Rod(p,p+Vector3.up*1.47f,.26f,steel);
     Rod(p+Vector3.up*.78f,p+Vector3.up*1.35f,.28f,signal);
     Flare(p+Vector3.up*1.06f,2.2f,2.7f,true);
    }
   }
  }
  foreach(int side in new[]{-1,1}){
   // Segmented hoses echo the throne ribs.
   for(int lane=0;lane<3;lane++){
    Vector3 Joint(int i){
     float t=i*Mathf.PI/36;
     return new Vector3(side*(.32f+(6.3f+lane*.36f)*Mathf.Sin(t)),3.7f+(4.4f+lane*.6f)*Mathf.Cos(t),-12-lane*.37f);
    }
    for(int i=0;i<18;i++){
     var a=Joint(i);var b=Joint(i+1);
     Rod(a,b,.15f,black);
     Rod(a,Vector3.Lerp(a,b,.22f),.19f,i%6==0?brass:steel);
    }
   }
  }
  Span(new Vector3(23,5,-24),new Vector3(4.15f,.6f,-15.8f),17,.69f);
  Span(new Vector3(-26,2,-31),new Vector3(-5,-.54f,-13.4f),16,.77f);
  Span(new Vector3(-28,-3.9f,-22),new Vector3(26,-2.1f,-16),42,.63f);
  for(int side=-1;side<=1;side+=2){
   for(int j=0;j<4;j++){
    float x=side*(6.9f+4.4f*j), z=-14.9f-j*6.21f;
    float radius=.69f+j*.21f;
    Rod(new Vector3(x,-16,z),new Vector3(x,28,z),radius,ink);
    for(int k=-2;k<=4;k++){
     float y=k*4.15f+j*.88f;
     Rod(new Vector3(x,y,z),new Vector3(x,y+.31f,z),radius*1.39f,steel);
     Rod(new Vector3(x,y+.33f,z),new Vector3(x,y+.44f,z),radius*1.31f,brass);
     Box(x-side*radius,y+1.86f,z+.3f,.16f,.72f,.16f,ember);
     if(k==1&&j<2)Mist(x-side*radius,y+1.86f,z+.55f,3,3,true);
    }
    for(int k=-1;k<=1;k++)Box(x+k*.28f,4,z+radius,.11f,34,.14f,brass);
   }
   for(int i=0;i<4;i++){
    float x=side*(10.2f+i*.26f);
    Girder(new Vector3(x,14,-21),new Vector3(side*(2+i*.8f),7.5f,-13),.055f,.061f,black);
   }
   Mist(6*side,-.92f,-13.2f,13,7,false);
   Mist(12*side,5,-23.8f,15,11,false);
  }
 }

 static void Processional(){
  var fire=new Material(glow);
  fire.color=new Color(.85f,.45f,.15f);
  fire.SetColor("_EmissionColor",new Color(1,.39f,.09f));
  // Engraved station circle with a recessed fan of brass index marks.
  Vector3 Dial(float a,float r)=>new Vector3(Mathf.Sin(a)*r,.018f,-8.25f+r*Mathf.Cos(a));
  for(int i=0;i<64;i++){
   float a=i*Mathf.PI/32,b=(i+1)*Mathf.PI/32;
   foreach(float r in new[]{1.44f,1.86f,2.03f})
    Rod(Dial(a,r),Dial(b,r),.019f,brass);
   Rod(Dial(a,1.51f),Dial(a,i%4==0?1.83f:1.65f),.014f,i%8==0?fire:steel);
  }
  foreach(int s in new[]{-1,1}){
   for(int i=0;i<13;i++){
    float z=1.5f-i;
    Box(s*1.13f,.006f,z,2.24f,.013f,.975f,steel);
    Box(s*2.65f,.01f,z,.41f,.021f,.98f,black);
    for(int j=0;j<10;j++)
     Box(s*2.65f,.037f,z-.45f+j*.1f,.4f,.044f,.046f,steel);
    foreach(float x in new[]{.11f,2.14f})
     Rod(new Vector3(x*s,.01f,z+.37f),new Vector3(x*s,.028f,z+.37f),.034f,brass);
   }
   for(int i=0;i<3;i++){
    float z=-2-4*i;
    // Three nested arches end at the lantern piers. Their outer ribs
    // continue below the bridge, leaving the central sightline clear.
    for(int k=0;k<3;k++){
     Vector3 Rib(float t)=>new Vector3(s*(3.49f+.27f*k)*Mathf.Cos(t),2.16f+(3.42f+.38f*k)*Mathf.Sin(t),z+.24f*k);
     for(int j=-6;j<16;j++){
      var a=Rib(j*Mathf.PI/32);var b=Rib((j+1)*Mathf.PI/32);
      Rod(a,b,k==1?.096f:.19f,k==1?brass:iron);
      Rod(a,Vector3.Lerp(a,b,.17f),k==1?.116f:.22f,j%4==0?brass:steel);
      if(k==0&&j%2==0)Rod(a,Rib(j*Mathf.PI/32)+new Vector3(s*.46f,.25f,.46f),.07f,steel);
     }
    }
    var center=new Vector3(s*2.95f,1.98f,z);
    void Drum(float y,float h,float r,Material m){
     Rod(center+Vector3.up*y,center+Vector3.up*(y+h),r,m);
    }
    Drum(-.6f,.25f,.27f,iron);
    Drum(-.4f,.8f,.112f,fire);
    foreach(int sign in new[]{-1,1}){
     Drum(sign*.38f-.05f,.1f,.245f,brass);
     Drum(sign*.29f-.025f,.05f,.195f,steel);
    }
    for(int j=0;j<8;j++){
     float a=j*Mathf.PI/4;
     var p=center+new Vector3(.174f*Mathf.Cos(a),0,.174f*Mathf.Sin(a));
     Rod(p-Vector3.up*.38f,p+Vector3.up*.38f,.019f,black);
    }
    Rod(center+Vector3.up*.45f,center+new Vector3(.56f*s,1,0),.087f,brass);
    Flare(center,2.3f,2.7f);
   }
   for(int k=0;k<5;k++){
    float x=s*(.28f+k*.59f);
    float y=2.16f+3.42f*Mathf.Sqrt(1-x*x/12.18f);
    Rod(new Vector3(x,y,-10),new Vector3(x,y,4),.105f,k==0?brass:steel);
   }
   // Conduits descend past the open galleries.
   for(int k=0;k<7;k++){
    float x=s*(5.19f+.24f*k);
    for(int j=0;j<14;j++){
     Vector3 Line(float u)=>new Vector3(x,10-u*1.56f,-10.2f-k*.52f-2*Mathf.Sin(u*.42f));
     Rod(Line(j),Line(j+1),.108f,iron);
     Rod(Line(j),Line(j+.075f),.15f,j%3==0?brass:steel);
    }
   }
  }
 }
}

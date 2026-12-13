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
  // Share a single rotor mesh. The hub and outer bearing stay on the pier.
  var rotorParts=new System.Collections.Generic.List<CombineInstance>();
  void Tooth(float angle,float r,float width,float length,float depth,float z=0){
   var turn=Quaternion.AngleAxis(angle,Vector3.forward);
   rotorParts.Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(
    turn*Vector3.up*r+Vector3.forward*z,turn,new Vector3(width,length,depth))});
  }
  for(int j=0;j<30;j++){
   Tooth(j*12,.77f,.17f,.12f,.16f);
   Tooth(j*12,.866f,.079f,.112f,.121f);
   if(j%5==0)Tooth(j*12,.436f,.088f,.605f,.128f);
   if(j<5)Tooth(j*12,.644f,.15f,.136f,.17f);
  }
  int metalIndices=rotorParts.Count*(int)cube.GetIndexCount(0);
  // Short asymmetric brass inlays show rotation even against a dark pier.
  for(int j=0;j<5;j++)Tooth(j*12,.77f,.128f,.053f,.014f,.083f);
  Tooth(0,.434f,.037f,.406f,.012f,.069f);
  Tooth(180,.77f,.064f,.064f,.014f,.083f);
  var wheelMesh=new Mesh{name="Keep ratchet"};
  wheelMesh.CombineMeshes(rotorParts.ToArray());
  var indices=wheelMesh.triangles;
  wheelMesh.subMeshCount=2;
  wheelMesh.SetTriangles(indices,0,metalIndices,0);
  wheelMesh.SetTriangles(indices,metalIndices,indices.Length-metalIndices,1);
  var wheelMetal=new Material(Resources.Load<Shader>("VaultMetal"));
  wheelMetal.color=new Color(.56f,.32f,.115f);
  wheelMetal.SetFloat("_Glossiness",.88f);
  wheelMetal.SetTexture("_Grain",grain);
  wheelMetal.SetVector("_Origin",new Vector3(0,-SovereignLift.Depth,SovereignLift.Landing));
  // Six viaducts. Keep the central sightline open, especially across the hands.
  float[] heights={.15f,1.34f,2.34f,5.05f,6.9f,11.65f};
  for(int tier=0;tier<6;tier++){
   float z=-16-6*tier, side=tier%2==0?-1:1, unit=1+tier*.18f;
   float width=6+tier*3.3f;
   float offset=tier<2?2.1f:2.6f+tier;
   if(tier==4)offset+=4.6f;
   var signal=lift.Gallery(tier,offset,width,out var aura);
   Vector3 Bay(float u)=>new Vector3(side*(offset+width*u),
    heights[tier]+unit*(1.24f*u-.48f*Mathf.Sin(Mathf.PI*u)),z-3*u-2*Mathf.Sin(Mathf.PI*u));
   var up=Vector3.up*unit;
   var face=Vector3.forward*unit;
   var bearing=Bay(0)-up*1.12f+face*.31f;
   Rod(bearing-face*.33f,bearing+face*.15f,.19f*unit,brass);
   Rod(bearing+face*.15f,bearing+face*.19f,.112f*unit,steel);
   Rod(bearing+face*.19f,bearing+face*.2f,.064f*unit,signal);
   var rotor=new GameObject("Keep escapement "+(tier+1));
   lift.Wheels[tier]=rotor.transform;
   rotor.transform.SetParent(root,false);
   rotor.transform.localPosition=bearing;
   rotor.transform.localScale=Vector3.one*unit;
   rotor.AddComponent<MeshFilter>().sharedMesh=wheelMesh;
   var shell=rotor.AddComponent<MeshRenderer>();
   shell.sharedMaterials=new[]{wheelMetal,signal};
   shell.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   // Raking light behind the metalwork, broken up by moving suspended dust.
   var air=lift.Shaft(tier,grain);
   var source=Bay(.34f)-face*.67f;
   Piece(source+up*2.6f,new Vector3(4.8f,14,.003f)*unit,
    Quaternion.AngleAxis(side*(12+tier),Vector3.forward),air);
   // One mechanical repeater on the rail for each distant reply. Its
   // local x lies inside the gallery start, so it always fires on the strike.
   float index=2+2*(tier/2);
   var hub=new Vector3(side*index*.39f,1.004f,-10.61f+.009f*index*index);
   Vector3 axis=new Vector3(-side*index*.046f,.14f,1).normalized;
   void Disc(float a,float b,float r,Material m)=>Rod(hub+axis*a,hub+axis*b,r,m);
   Disc(-.09f,.091f,.159f,iron);
   Disc(.09f,.125f,.148f,brass);
   Disc(.125f,.14f,.119f,steel);
   Disc(.14f,.15f,.085f,signal);
   Disc(.15f,.164f,.055f,iron);
   Disc(.164f,.175f,.023f,signal);
   var lens=hub+axis*.18f;
   Box(lens.x,lens.y,lens.z,.66f,.66f,.002f,aura);
   for(int k=0;k<8;k++){
    float a=k*Mathf.PI/4;
    var stud=hub+Quaternion.LookRotation(axis)*new Vector3(.13f*Mathf.Cos(a),.13f*Mathf.Sin(a),.125f);
    Rod(stud,stud+axis*.012f,.01f,steel);
   }
   for(int j=0;j<=18;j++){
    float u=j/18f;
    var p=Bay(u);
    if(j<18){
     var q=Bay((j+1)/18f);
     Girder(p,q,.59f*unit,.17f*unit,iron);
     Girder(p+face*.30f,q+face*.30f,.037f*unit,.036f*unit,signal);
     Girder(p+up*.22f+face*.22f,q+up*.22f+face*.22f,.03f*unit,.03f*unit,brass);
     // Suspended catenary above a scalloped steel arch with vertical webbing.
     Vector3 Rib(int n,float h)=>Bay(n/18f)+up*(h*Mathf.Pow((n%6-3)/3f,2)-.18f);
     var r=Rib(j,-1.14f);
     Girder(r,Rib(j+1,-1.14f),.29f*unit,.096f*unit,steel);
     Girder(r,p,.064f*unit,.06f*unit,brass);
     if(tier>0)Girder(Rib(j,1.32f)+up*.59f,Rib(j+1,1.32f)+up*.59f,.026f*unit,.026f*unit,iron);
    }
    bool pier=j%6==0;
    float h=pier?.94f:.37f, radius=pier?.145f:.053f;
    void Drum(float lo,float hi,float rad,Material m)=>Rod(p+up*lo,p+up*hi,rad*unit,m);
    Drum(.07f,h,radius,steel);
    Drum(h-.04f,h,radius*1.33f,brass);
    float cap=h+(pier?.42f:.156f);
    Drum(h,cap,radius,signal);
    Drum(cap,cap+.067f,radius*1.23f,brass);
    var center=p+up*((h+cap)*.5f)+face*(radius*1.22f);
    float diameter=(pier?3.3f:1.06f)*unit;
    Box(center.x,center.y,center.z,diameter,diameter,.002f,aura);
    if(!pier)continue;
    Drum(cap+.067f,cap+.19f,radius*.83f,steel);
    Drum(cap+.19f,cap+.52f,radius*.22f,brass);
    Drum(-.72f,-.08f,.23f,iron);
    Drum(-.79f,-.69f,.25f,brass);
    Drum(-1.43f,-.79f,.158f,steel);
    Drum(-1.52f,-1.41f,.19f,brass);
    if(j==0){
     Drum(-2.01f,-1.52f,.084f,iron);
     Drum(-2.14f,-2.01f,.062f,ember);
    }else Drum(-17,-1.52f,.13f,iron);
    for(int k=-1;k<=1;k+=2){
     var post=face*.105f+Vector3.right*(k*.114f*unit);
     Girder(p+post+up*h,p+post+up*cap,.029f*unit,.029f*unit,iron);
     if(j+k*3>=0&&j+k*3<=18)
      Girder(p-up*1.36f,Bay((j+k*3)/18f)-up*.17f,.09f*unit,.083f*unit,iron);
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
  // High suspended bundles break the straight edge of the distant vault.
  var crown=new Vector3(0,17.1f,-35.7f);
  Rod(crown-Vector3.right*2.29f,crown+Vector3.right*2.29f,.82f,iron);
  for(int j=-3;j<=3;j++){
   var collar=crown+Vector3.right*(j*.69f);
   Rod(collar-Vector3.right*.07f,collar+Vector3.right*.07f,.91f,brass);
  }
  void Seal(float a,float b,float r,Material m)=>Rod(crown+Vector3.forward*a,crown+Vector3.forward*b,r,m);
  Seal(.36f,.87f,1.35f,iron);
  Seal(.87f,.98f,1.21f,brass);
  Seal(.98f,1.04f,1.07f,steel);
  Seal(1.04f,1.08f,.64f,ember);
  Seal(1.08f,1.15f,.55f,black);
  for(int j=0;j<12;j++){
   var axis=Quaternion.AngleAxis(j*30,Vector3.forward)*Vector3.up;
   var start=crown+Vector3.forward*1.06f;
   Rod(start+axis*.77f,start+axis*.97f,.045f,brass);
  }
  foreach(int brace in new[]{-1,1})Rod(new Vector3(2*brace,16,-35.7f),new Vector3(2*brace,24,-35.7f),.34f,steel);
  foreach(int side in new[]{-1,1}){
   for(int k=0;k<3;k++){
    Vector3 Cable(float u)=>new Vector3(side*(17-15*u),16.6f+k*.49f-8*u*(1-u),-25-11*u+k*.3f);
    for(int j=0;j<20;j++){
     var a=Cable(j/20f);var b=Cable((j+1)/20f);
     Rod(a,b,.14f,iron);
     Rod(a,Vector3.Lerp(a,b,.16f),.18f,j%4==0?brass:steel);
     if(j%4==0&&k==0){
      Rod(a,a+Vector3.up*6,.059f,steel);
      Rod(a-Vector3.up*.28f,a+Vector3.up*1.33f,.21f,brass);
      Rod(a-Vector3.up*.52f,a-Vector3.up*.29f,.112f,ember);
     }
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

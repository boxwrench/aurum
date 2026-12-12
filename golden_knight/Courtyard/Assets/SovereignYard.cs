using UnityEngine;
using System.Collections.Generic;

public static partial class Yard {
 // Local coordinates share the lift center. The archive stays out of upper-world batches.
 static void Sovereign(Transform hero,GameObject wet){
  var lift=hero.gameObject.AddComponent<SovereignLift>();
  lift.court=root.gameObject;lift.rainFloor=wet;
  lift.relay=root.GetComponent<RelaySignal>();
  var saved=root;
  var old=batches;
  var home=new Vector3(0,0,SovereignLift.Landing);
  GameObject Section(string name,Vector3 p,System.Action build){
   var g=new GameObject(name);g.layer=8;
   root=g.transform;
   batches=new Dictionary<Material,List<CombineInstance>>();
   build();
   foreach(var pair in batches){
    var part=new GameObject(name+" trim");
    part.transform.SetParent(root,false);
    var mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
    mesh.CombineMeshes(pair.Value.ToArray());
    part.AddComponent<MeshFilter>().sharedMesh=mesh;
    var r=part.AddComponent<MeshRenderer>();r.sharedMaterial=pair.Key;
    if(p.y==-SovereignLift.Depth&&pair.Key.shader.name=="Foundry/Patina"){
     var mat=new Material(pair.Key);
     mat.shader=Resources.Load<Shader>("VaultMetal");
     mat.SetTexture("_Grain",grain);
     mat.SetVector("_Origin",p);
     r.sharedMaterial=mat;
    }
    r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   }
   root.position=p;g.SetActive(false);return g;
  }
  var sides=new[]{-1,1};
  lift.landing=Section("Return beacon",home+Vector3.forward*4.4f,()=>{
   Box(0,.012f,0,3.7f,.024f,3.3f,iron);
   for(int i=-6;i<=6;i++)Box(i*.27f,.029f,0,.022f,.01f,3.25f,steel);
   foreach(int s in sides){
    Box(1.8f*s,.04f,0,.076f,.035f,3.28f,glow);
    Box(1.91f*s,2,-1.37f,.32f,4,.52f,steel);
    Box(1.91f*s,2,-1.09f,.079f,3.95f,.08f,glow);

    for(int j=0;j<6;j++)Box(s*1.57f,.016f,3.9f+j*3,.075f,.025f,.75f,glow);
   }
   Box(0,4,-1.35f,4.26f,.35f,.51f,brass);
  });
  lift.threshold=Section("Lift portal",home,()=>{
   Box(0,-.17f,0,5.6f,.34f,5.7f,iron,true);
   Box(0,2.5f,-2.45f,6,5,.38f,black,true);
   foreach(int s in sides)Box(s*2.56f,2.5f,0,.34f,5,5.45f,steel,true);
   Box(0,4.54f,0,5.6f,.4f,5.7f,black,true);
  });
  lift.threshold.SetActive(true);
  for(int i=0;i<2;i++){
   int s=i*2-1;
   var leaf=Section("Arrival shutter",home,()=>{
    Box(0,2,0,2.02f,4,.23f,iron,true);
    for(int k=-2;k<=2;k++)Box(.37f*k,2,.13f,.27f,3.89f,.075f,steel);
    Box(-s*.93f,2,.21f,.068f,4,.085f,brass);
    for(int k=0;k<3;k++)
     Girder(new Vector3(-s*.92f,1.38f+k*.51f,.21f),new Vector3(s*.05f,1.85f+k*.51f,.21f),.064f,.09f,glow);
   });
   leaf.transform.SetParent(lift.threshold.transform,false);
   leaf.SetActive(true);
   lift.entrance[i]=leaf.transform;
  }
  lift.car=Section("Counterweight",home,()=>{
   Box(0,-.13f,1.4f,6.3f,.26f,7.55f,iron);
   Box(0,5,1.4f,6.3f,.34f,7.55f,black);
   foreach(int s in sides){
    Box(s*2.89f,2.4f,1.4f,.35f,4.8f,7.5f,steel);
    for(int j=0;j<6;j++){
     Box(s*2.67f,2.4f,j-1.6f,.21f,4.8f,.32f,brass);
     Box(s*2.54f,2.4f,j-1.6f,.07f,.86f,.097f,glow);
    }
    Box(1.98f*s,.013f,1,.06f,.023f,6,brass);
    Box(2.42f*s,2.4f,-1.9f,.36f,4.8f,.45f,iron);
    Box(2.42f*s,2.4f,-1.65f,.086f,4.8f,.076f,glow);
   }
   for(int k=-3;k<=7;k++)Box(0,.005f,k*.6f,4.8f,.014f,.035f,black);
  });
  for(int i=0;i<2;i++){
   int s=2*i-1;
   var door=Section("Lift grille",Vector3.zero,()=>{
    foreach(float y in new[]{.64f,4.46f})Box(0,y,0,3.12f,1.35f,.19f,iron);
    for(int j=-5;j<=5;j++)Box(j*.28f,2.56f,0,.071f,2.7f,.11f,steel);
    Box(-s*1.49f,2.5f,0,.14f,5,.25f,brass);
    Box(-s*1.49f,2.5f,.13f,.043f,4,.04f,glow);
    foreach(float y in new[]{1.29f,3.79f})Box(0,y,.09f,3.14f,.11f,.15f,brass);
   });
   door.transform.SetParent(lift.car.transform,false);
   door.SetActive(true);lift.doors[i]=door.transform;
  }
  lift.car.SetActive(true);
  lift.shaft=Section("Descent shaft",home,()=>{
   Box(0,-125,-7,20,280,.4f,black);
   for(int j=0;j<35;j++){
    float y=6-j*8;
    Box(0,y,-4,13,.68f,.76f,iron);
    Box(0,y+.32f,-3.55f,12,.079f,.09f,brass);
    foreach(int s in sides){
     if(j%4==0)Box(s*2.08f,y,-3.52f,1.42f,.25f,.11f,glow);
     Girder(new Vector3(s*4,y,-5),new Vector3(0,y-4,-5),.21f,.35f,steel);
     if(j%4==0)Box(s*1.44f,y+2,-5,.13f,3.3f,.16f,glow);
    }
   }
   foreach(int s in sides)
    for(int j=0;j<4;j++)Rod(new Vector3(s*(1+j*.7f),10,-5),new Vector3(s*(1+j*.7f),-263,-5),.19f,brass);
  });
  lift.lower=Section("Vanguard overlook",home-Vector3.up*SovereignLift.Depth,()=>{
   Box(0,-.26f,-3.8f,6.5f,.52f,14,iron,true);
   Box(0,6,6.25f,90,40,1,black,true);
   Box(0,2,5.92f,6.8f,4,.4f,steel,true);
   Box(0,1.9f,5.66f,3.4f,3.8f,.2f,black);
   var stop=new GameObject("Backstop");stop.layer=9;
   stop.transform.SetParent(root,false);
   var barrier=stop.AddComponent<BoxCollider>();
   barrier.center=new Vector3(0,1,2.1f);barrier.size=new Vector3(7,2,.2f);
   // A waist-high rail keeps the view down into the lower bridges open.
   var edge=root.gameObject.AddComponent<BoxCollider>();
   edge.center=new Vector3(0,.68f,-10.53f);edge.size=new Vector3(6.6f,1.36f,.22f);
   for(int i=-8;i<8;i++){
    Vector3 Arc(int n,float y)=>new Vector3(n*.39f,y,-10.61f+.009f*n*n);
    Rod(Arc(i,1.08f),Arc(i+1,1.08f),.064f,brass);
    Rod(Arc(i,.93f),Arc(i+1,.93f),.047f,steel);
    Rod(Arc(i,.18f),Arc(i+1,.18f),.071f,brass);
    if(i%3==0){
     Rod(Arc(i,0),Arc(i,1.2f),.097f,steel);
     Rod(Arc(i,1.02f),Arc(i,1.15f),.13f,brass);
    }
   }
   for(int k=-10;k<=2;k++)Box(0,.004f,k,6,.008f,.023f,black);
   for(int i=-3;i<=3;i++)Box(.21f*i,2.23f,5.52f,.077f,1.4f-.26f*Mathf.Abs(i),.086f,glow);
   foreach(int s in sides){
    Box(s*3,.54f,-4,.22f,1.15f,13.7f,iron,true);
    Box(s*3,1.15f,-4,.25f,.083f,13.7f,brass);
    Box(s*2.44f,.015f,-4,.072f,.03f,13.5f,brass);
    Box(s*2.14f,2,5.58f,.091f,4,.071f,glow);
    for(int k=-5;k<=0;k++){
     float z=k*2;
     Box(s*2.96f,.7f,z,.39f,1.4f,.35f,steel);
     Box(s*2.96f,1.4f,z,.47f,.11f,.4f,brass);
     Box(s*2.74f,.74f,z,.14f,.42f,.16f,brass);
     Box(s*2.17f,.02f,z,.06f,.036f,.28f,brass);
    }
    for(int j=0;j<3;j++){
     float x=s*(4.4f+4*j),z=-2-j*6;
     Rod(new Vector3(x,-16,z),new Vector3(x,19,z),1.04f,iron);
     for(int k=-4;k<=5;k++){
      float y=k*3.3f;
      Rod(new Vector3(x,y,z),new Vector3(x,y+.42f,z),1.36f,steel);
      Rod(new Vector3(x,y+.36f,z),new Vector3(x,y+.47f,z),1.43f,brass);
      Box(x-s*1.07f,y+1.46f,z,.16f,1.16f,.16f,glow);
     }
    }
    Box(30*s,0,-15,1,60,46,black);
    for(int k=0;k<5;k++){
     float x=s*(5.7f+k*4.9f),y=-4-k*2;
     Box(x,y,-11,1.1f,.68f,27,steel);
     for(int j=0;j<10;j++)Box(x,y+.41f,-j*2.4f,.76f,.19f,.15f,glow);
    }
   }
   Box(0,23,-14,74,.5f,41,black);
   Box(0,-20,-14,74,.5f,41,black);
   var eclipse=new Material(Resources.Load<Shader>("Archive"));
   eclipse.mainTexture=Texture2D.blackTexture;
   Box(0,1,-64,140,98,1,eclipse);
   Vanguard(lift);
   Processional();
   // Crown the transmission with a heavy truss and side towers.
   foreach(int s in sides){
    float x=17.8f*s;
    for(int j=-1;j<=1;j++){
     Rod(new Vector3(x+j*.54f,-18,-25),new Vector3(x+j*.54f,24,-25),.31f,iron);
     Rod(new Vector3(x+j*.54f,14.6f,-25),new Vector3(x+j*.54f,15.2f,-25),.4f,brass);
    }
    for(int k=0;k<5;k++){
     float y=-7+k*5;
     Box(x,y,-25,3.3f,.59f,3.3f,steel);
     Box(x,y+.32f,-25,3.31f,.11f,3.31f,brass);
     for(int j=-1;j<=1;j++)Box(x+s*1.18f,y+2+j*.65f,-24,.23f,.33f,.12f,glow);
    }
   }
   for(int k=-9;k<9;k++){
    float x=k*2;
    Girder(new Vector3(x,15,-25),new Vector3(x+1,16.8f,-25),.19f,.22f,steel);
    Girder(new Vector3(x+1,16.8f,-25),new Vector3(x+2,15,-25),.19f,.22f,steel);
    Box(x,14.9f,-24.63f,.44f,.41f,.58f,brass);
    Box(x,14.69f,-24.53f,.13f,.12f,.24f,glow);
   }
   foreach(float y in new[]{15f,16.91f}){
    Box(0,y,-25,37,.43f,.68f,iron);
    Box(0,y-.24f,-25,37,.084f,.69f,brass);
   }
   // The supplied painting is a distant archive projection, surrounded by physical steelwork.
   var picture=GameObject.CreatePrimitive(PrimitiveType.Quad);
   Object.Destroy(picture.GetComponent<Collider>());
   picture.name="The Schiltron Sovereign";
   picture.transform.SetParent(root,false);
   picture.transform.localPosition=new Vector3(2.5f,10.1f,-58);
   picture.transform.localScale=new Vector3(76,76*941f/1672f,1);
   lift.memory=Resources.Load<Texture2D>("Sovereign");
   lift.throne=picture.GetComponent<Renderer>().sharedMaterial=new Material(Resources.Load<Shader>("Archive")){mainTexture=Resources.Load<Texture2D>("Throne")};

  });
  root=saved;batches=old;
 }
}

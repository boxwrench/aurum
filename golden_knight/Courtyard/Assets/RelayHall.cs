using UnityEngine;

// Chapter 04 study. Reuse the courtyard material batches and blocker layer.
public static partial class Yard {
 static void RelayHall(Transform hero){
  Box(0,-.16f,22.5f,12,.32f,15,iron,true);
  Box(0,9,22.5f,12,.5f,15,black,true);
  Box(0,4.5f,30,12,9,.6f,basalt,true);
  Box(0,6,13.8f,3.6f,4,.4f,black,true);
  for(int j=-3;j<=3;j++)Box(.39f*j,4.3f,13.55f,.11f,.52f-.1f*Mathf.Abs(j),.1f,glow);
  foreach(int s in new[]{-1,1}){
   Box(1.77f*s,2,12.80f,.45f,4,2.4f,black,true);
   Box(1.49f*s,2,13.06f,.08f,3.9f,.1f,glow);
   Box(6*s,4.5f,22.5f,.5f,9,15,black,true);
   Box(1.61f*s,.006f,22,.055f,.012f,14,brass);
   Box(1.73f*s,.005f,22,.12f,.01f,14,black);
   for(int k=0;k<4;k++){
    float z=16.7f+3.7f*k;
    Box(4.99f*s,3.9f,z,1.32f,7.8f,1.1f,iron,true);
    for(int j=-2;j<=2;j++){
     float x=(4.31f+.035f*Mathf.Abs(j))*s;
     Rod(new Vector3(x,.25f,z+j*.19f),new Vector3(x,7.6f,z+j*.19f),.087f,steel);
    }
    foreach(float y in new[]{.25f,1.35f,5.7f,7.6f})
     Box(4.96f*s,y,z,1.64f,.15f,1.32f,brass);
    if(k==0||k==3)Lamp(4.05f*s,2.55f,z);
    if(s>0)Arch(0,z,4.55f,4.5f);
   }
   for(int k=0;k<12;k++){
    float h=7.5f-.34f*k;
    Box(s*(1.85f+k*.31f),h/2,29.26f,.24f,h,.51f,k%3==0?brass:steel);
   }
  }
  var signal=root.gameObject.AddComponent<RelaySignal>();
  signal.hero=hero;
  signal.carrier=new Material(glow);
  signal.paths=new[]{new Material(glow),new Material(glow)};
  for(int j=0;j<14;j++)Box(0,.002f,15.5f+j,8,.004f,.034f,black);

  // Ribbed service bays. The two consoles share a footprint and separate circuits.
  for(int i=0;i<2;i++){
   int s=2*i-1;
   var node=RelaySignal.Node(i);
   var feed=signal.paths[i];
   for(int j=0;j<3;j++){
    float z=18.55f+j*3.7f;
    for(int k=-3;k<=3;k++){
     float x=s*(5.28f-.07f*Mathf.Abs(k));
     Rod(new Vector3(x,0,z+k*.31f),new Vector3(x,6.6f-.34f*Mathf.Abs(k),z+k*.31f),.13f,k%2==0?steel:brass);
    }
    for(int h=0;h<3;h++)Box(s*5.1f,1+h*1.8f,z,.34f,.15f,2.48f,black);
    Box(s*5,4,z,.22f,3.5f,.07f,glow);
   }
   for(int k=0;k<4;k++){
    float z=16.7f+k*3.7f;
    Rod(new Vector3(4*s,4.6f,z),new Vector3(1.7f*s,8,z),.17f,brass);
    Rod(new Vector3(1.7f*s,8,z),new Vector3(0,8.4f,z),.17f,steel);
    for(int j=0;j<5;j++)Box(4.12f*s,.26f+.15f*j,z,.34f,.066f,.9f,steel);
   }
   float nx=node.x,nz=node.z;
   Box(nx,.66f,nz,1.1f,1.32f,.82f,black,true);
   foreach(int edge in new[]{-1,1}){
    Box(nx+edge*.49f,.78f,nz,.14f,1.56f,1,brass);
    Box(nx+edge*.49f,.72f,nz-.52f,.08f,1.15f,.05f,steel);
   }
   Box(nx,1.16f,nz-.42f,.84f,.62f,.08f,steel);
   Box(nx,1.16f,nz-.48f,.74f,.5f,.05f,black);
   for(int k=-2;k<=2;k++)Box(nx+k*.115f,1.16f,nz-.52f,.062f,.36f-.11f*Mathf.Abs(k),.04f,feed);
   for(int k=-3;k<=3;k++){
    Box(nx+k*.105f,.53f,nz-.43f,.056f,.55f,.085f,steel);
    Box(nx+k*.105f,.58f,nz-.48f,.015f,.3f,.02f,brass);
   }
   Box(nx,.105f,nz,1.34f,.21f,1.07f,steel);
   Box(nx,.23f,nz,1.21f,.045f,1,brass);
   // A raised indicator remains visible over the player's crest.
   Rod(node+Vector3.up*1.54f,node+Vector3.up*2.28f,.082f,brass);
   for(int k=0;k<6;k++){
    Vector3 Mark(int n)=>node+new Vector3(.26f*Mathf.Cos(n*Mathf.PI/3),2.5f+.26f*Mathf.Sin(n*Mathf.PI/3),0);
    Rod(Mark(k),Mark(k+1),.026f,feed);
   }
   Rod(node+Vector3.up*1.3f,node+Vector3.up*1.52f,.42f,steel);
   Rod(node+Vector3.up*1.52f,node+Vector3.up*1.56f,.35f,feed);
   // Ground traces converge at the foot of the dais.
   Box(nx,.013f,23.68f,.046f,.018f,3.4f,feed);
   Box(s*1.99f,.013f,25.38f,2.02f,.018f,.052f,feed);
   for(int k=0;k<18;k++)Box(s*1.9f,.009f,16+k*.5f,.16f,.013f,.06f,steel);
  }

  // A split hexagonal contact faces the aisle. Its bridge turns into
  // alignment before the eleven conduit lights feed the east console.
  Vector3 socket=RelaySignal.Junction+Vector3.up*1.24f;
  Box(4.59f,1.03f,socket.z,.68f,2.06f,1.32f,iron,true);
  for(int i=0;i<signal.links.Length;i++)signal.links[i]=new Material(glow);
  Vector3 Hex(int k,float r)=>socket+new Vector3(-.12f,r*Mathf.Cos(k*Mathf.PI/3),r*Mathf.Sin(k*Mathf.PI/3));
  for(int k=0;k<6;k++){
   Rod(Hex(k,.58f),Hex(k+1,.58f),.056f,brass);
   Rod(Hex(k,.43f),Hex(k+1,.43f),.03f,signal.links[0]);
  }
  foreach(int side in new[]{-1,1}){
   Box(4.05f,1.24f+side*.34f,socket.z,.16f,.21f,.16f,brass);
   Rod(socket+new Vector3(-.08f,side*.34f,0),socket+new Vector3(-.31f,side*.34f,0),.07f,signal.links[0]);
  }
  var contactBar=GameObject.CreatePrimitive(PrimitiveType.Cube);
  Object.Destroy(contactBar.GetComponent<Collider>());
  contactBar.name="East contact";
  signal.bridge=contactBar.transform;
  signal.bridge.SetParent(root,false);
  signal.bridge.localPosition=socket-Vector3.right*.29f;
  signal.bridge.localScale=new Vector3(.09f,.55f,.11f);
  signal.bridge.localRotation=Quaternion.Euler(65,0,0);
  contactBar.GetComponent<Renderer>().sharedMaterial=brass;
  Vector3 Feed(int i)=>i<=3?Vector3.Lerp(RelaySignal.Junction,RelaySignal.Bend,i/3f):
    Vector3.Lerp(RelaySignal.Bend,RelaySignal.Node(1)-Vector3.forward*.55f,(i-3)/8f);
  for(int i=1;i<signal.links.Length;i++){
   var a=Feed(i-1);var b=Feed(i);
   Rod(a,b,.062f,steel);
   Rod(Vector3.Lerp(a,b,.09f)+Vector3.up*.055f,Vector3.Lerp(a,b,.91f)+Vector3.up*.055f,.029f,signal.links[i]);
  }
  var altar=RelaySignal.Altar;
  Box(altar.x,.53f,altar.z,.88f,1.06f,.88f,black,true);
  foreach(float y in new[]{.09f,.23f,.94f,1.04f})
   Rod(altar+Vector3.up*(y-.045f),altar+Vector3.up*y,.67f,brass);
  Rod(altar+Vector3.up*1.04f,altar+Vector3.up*1.085f,.46f,steel);
  Rod(altar+Vector3.up*1.087f,altar+Vector3.up*1.11f,.27f,glow);
  // The altar repeats the seal as a fixed bronze socket.
  Vector3 Seal(float angle)=>altar+new Vector3(.31f*Mathf.Cos(angle),1.45f+.31f*Mathf.Sin(angle),.19f);
  for(int i=0;i<6;i++){
   Vector3 a=Seal(i*Mathf.PI/3),b=Seal((i+1)*Mathf.PI/3);
   Rod(a,b,.046f,brass);
   Rod(a-Vector3.forward*.044f,b-Vector3.forward*.044f,.009f,glow);
  }
  Box(altar.x,1.14f,altar.z+.19f,.41f,.15f,.18f,steel);
  foreach(int side in new[]{-1,1}){
   Box(altar.x+side*.38f,.55f,altar.z-.46f,.084f,.69f,.092f,brass);
   Vector3 foot=altar+new Vector3(side*.51f,1,.32f);
   Rod(foot,foot+Vector3.up*1.36f,.067f,steel);
   Rod(foot+Vector3.up*1.34f,foot+Vector3.up*1.44f,.081f,glow);
   Rod(foot+Vector3.up*1.44f,altar+new Vector3(0,2.68f,.32f),.049f,brass);
  }
  var center=new Vector3(0,2.96f,28.55f);
  // Build a recessed dial with overlapping radial plates, index marks and lock pins.
  Vector3 Radial(float a)=>new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
  void Ring(float r,float depth,float gauge,int count,Material finish){
   var origin=center-Vector3.forward*depth;
   for(int j=0;j<count;j++)
    Rod(origin+r*Radial(2*Mathf.PI*j/count),origin+r*Radial(2*Mathf.PI*(j+1)/count),gauge,finish);
  }
  Rod(center+Vector3.forward*.5f,center,3.42f,black);
  var machined=new Material(Resources.Load<Shader>("RelayOptics"));
  UpperWorks(signal,machined);
  signal.chase=new Material(Resources.Load<Shader>("Chase"));
  for(int k=0;k<96;k++){
   float a=k*360f/96;
   Piece(center+Radial(a*Mathf.Deg2Rad)*3.27f-Vector3.forward*.24f,
     new Vector3(.108f,.163f,.082f),Quaternion.AngleAxis(a,Vector3.forward),signal.chase);
  }
  Ring(3.39f,.04f,.15f,64,steel);
  Ring(3.17f,.14f,.052f,64,machined);
  Ring(2.82f,.2f,.11f,64,machined);
  Ring(2.56f,.27f,.038f,64,steel);
  // Two independently driven half-dials. Bake each to one moving mesh.
  for(int side=0;side<2;side++){
   var mat=signal.paths[side];
   int first=batches[mat].Count;
   for(int j=0;j<30;j++){
    float a=(side==0?90:270)+6*j;
    Vector3 Point(float degrees)=>center+2.56f*Radial(degrees*Mathf.Deg2Rad)-Vector3.forward*.36f;
    Rod(Point(a+.22f),Point(a+5.78f),.038f,mat);
    if(j%5==2)Piece(center+2.38f*Radial((a+3)*Mathf.Deg2Rad)-Vector3.forward*.36f,
      new Vector3(.29f,.085f,.09f),Quaternion.AngleAxis(a+3,Vector3.forward),mat);
   }
   var pieces=batches[mat].GetRange(first,batches[mat].Count-first);
   batches[mat].RemoveRange(first,pieces.Count);
   var dial=new GameObject("Relay sector "+side);
   dial.transform.SetParent(root);
   dial.transform.position=center;
   var local=pieces.ToArray();
   for(int j=0;j<local.Length;j++)local[j].transform=Matrix4x4.Translate(-center)*local[j].transform;
   var mesh=new Mesh();
   mesh.CombineMeshes(local);
   dial.AddComponent<MeshFilter>().sharedMesh=mesh;
   dial.AddComponent<MeshRenderer>().sharedMaterial=mat;
   signal.sectors[side]=dial.transform;
  }
  Ring(2.14f,.29f,.14f,48,steel);
  Ring(1.91f,.32f,.057f,48,machined);
  for(int j=0;j<60;j++){
   float a=j*Mathf.PI/30;
   Vector3 r=Radial(a);
   var q=Quaternion.AngleAxis(j*6,Vector3.forward);
   Piece(center+3*r-Vector3.forward*.18f,new Vector3(.28f,.27f,.19f),q,j%5==0?brass:iron);
   Piece(center+2.39f*r-Vector3.forward*.17f,new Vector3(.29f,.2f,.1f),q,j%5==0?brass:steel);
   if(j%5!=0)continue;
   Vector3 pin=center+3*r;
   Rod(pin,pin-Vector3.forward*.37f,.09f,steel);
   Piece(center+1.56f*r-Vector3.forward*.21f,new Vector3(.59f,.22f,.3f),q,brass);
  }
  Ring(1.58f,.53f,.11f,6,machined);
  Ring(1.37f,.54f,.065f,6,steel);
  Ring(1.15f,.57f,.04f,6,signal.carrier);
  Rod(center,center-Vector3.forward*.58f,.91f,black);
  Ring(.84f,.64f,.064f,64,machined);
  var lens=new Material(machined);
  lens.SetFloat("_LensMode",1);
  Piece(center-Vector3.forward*.66f,new Vector3(1.64f,1.64f,.02f),Quaternion.identity,lens);

  // Rounded tiers follow the dial. Three low blockers approximate the skirt.
  var basePoint=new Vector3(0,0,28.66f);
  var skirt=root.gameObject.AddComponent<BoxCollider>();
  skirt.center=basePoint+Vector3.up*.44f;skirt.size=new Vector3(2.32f,.88f,5.36f);
  foreach(int side in new[]{-1,1}){
   var wing=root.gameObject.AddComponent<BoxCollider>();
   wing.center=basePoint+Vector3.right*(side*1.88f)+Vector3.up*.4f;
   wing.size=new Vector3(1.46f,.8f,3.52f);
  }
  void Tier(float low,float high,float radius,Material mat){
   Rod(basePoint+Vector3.up*low,basePoint+Vector3.up*high,radius,mat);
  }
  Tier(0,.16f,2.68f,steel);Tier(.16f,.22f,2.61f,brass);Tier(.22f,.76f,2.51f,black);
  Tier(.76f,.82f,2.54f,machined);Tier(.82f,.92f,2.48f,steel);Tier(.92f,1,2.21f,black);
  Tier(1,1.05f,2.13f,machined);
  for(int j=-8;j<=8;j++){
   Quaternion q=Quaternion.Euler(0,j*10,0);
   Vector3 p=basePoint+q*Vector3.back*2.51f;
   Piece(p+Vector3.up*.49f,new Vector3(.34f,.46f,.088f),q,iron);
   Piece(p+Vector3.up*.49f+q*Vector3.back*.05f,new Vector3(.095f,.29f,.026f),q,j%2==0?signal.carrier:brass);
  }
  for(int s=-1;s<=1;s+=2){
   for(int j=0;j<3;j++){
    float x=(1.25f+j*.34f)*s;
    Rod(new Vector3(x,.9f,27.5f),new Vector3(x,1.86f-.25f*j,27.98f),.13f,brass);
   }
  }
 }
}

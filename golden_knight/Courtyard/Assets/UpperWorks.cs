using UnityEngine;

public static partial class Yard {
 // Box-section steel between two anchors, with a narrow flange for the highlights.
 static void Girder(Vector3 a,Vector3 b,float width,float depth,Material mat){
  Piece((a+b)*.5f,new Vector3(width,depth,(b-a).magnitude),Quaternion.LookRotation(b-a),mat);
 }
 static void UpperWorks(RelaySignal signal,Material polished){
  // Travelling bridge and trolley, parked off the Foundry's central sightline.
  foreach(int side in new[]{-1,1}){
   float x=side*11.7f;
   Box(x,10,0,.65f,.72f,29,iron);
   Box(x,10.4f,0,.27f,.12f,29,brass);
   for(int i=-2;i<=2;i++){
    float z=i*6;
    Girder(new Vector3(side*14.5f,6.8f,z),new Vector3(x,9.8f,z),.36f,.44f,steel);
    Box(x,9.54f,z,.87f,.24f,.85f,brass);
   }
   float rail=side*.95f-2;
   foreach(float y in new[]{9.1f,10.65f}){
    Box(0,y,rail,24,.24f,.36f,iron);
    Box(0,y-.13f,rail,24,.05f,.39f,brass);
   }
   for(int k=-8;k<8;k++){
    float t=k*1.5f;
    Girder(new Vector3(t,k%2==0?9.2f:10.6f,rail),new Vector3(t+1.5f,k%2==0?10.6f:9.2f,rail),.2f,.18f,steel);
    Box(t,9.1f,rail,.33f,.36f,.48f,steel);
    if(k%3==0)Box(t,8.89f,rail,.21f,.07f,.25f,glow);
    if(side>0)Box(t,9.27f,-2,.12f,.15f,1.9f,steel);
   }
   // High-tension lines dipping from the bridge down toward the gate.
   for(int lane=0;lane<2;lane++){
    Vector3 At(float t)=>new Vector3(side*(8-5*t),10-1.2f*t-(2.1f+lane*.49f)*4*t*(1-t),-1+12*t);
    for(int i=0;i<12;i++)Rod(At(i/12f),At((i+1)/12f),.049f,black);
   }
  }
  Box(-2,9.48f,-2,2.35f,.62f,2.36f,iron);
  Rod(new Vector3(-3,9,-2),new Vector3(-1,9,-2),.46f,steel);
  foreach(int side in new[]{-1,1}){
   float x=-2+.76f*side;
   Rod(new Vector3(x-.08f,9,-2),new Vector3(x+.08f,9,-2),.58f,brass);
   foreach(float z in new[]{-2.35f,-1.65f})
    Rod(new Vector3(x,9,z),new Vector3(-2+.36f*side,6.85f,z),.04f,black);
  }
  Box(-2,6.73f,-2,1.14f,.45f,1,steel);
  Box(-2,6.47f,-2,1.18f,.11f,1.05f,brass);
  Rod(new Vector3(-2,6.4f,-2),new Vector3(-2,6.19f,-2),.35f,glow);
  for(int i=0;i<8;i++){
   Vector3 Hook(float angle)=>new Vector3(-2+.31f*Mathf.Cos(angle),5.88f+.31f*Mathf.Sin(angle),-2);
   Rod(Hook(i*Mathf.PI/4),Hook((i+1)*Mathf.PI/4),.069f,brass);
  }

  // Anchor the overhead cables and crown the gateway with a fan of louvers.
  Box(0,8.8f,11.1f,6.8f,.42f,.61f,iron);
  for(int s=-1;s<=1;s+=2){
   Rod(new Vector3(s*3,6.74f,11),new Vector3(s*3,9.04f,11),.19f,steel);
   Box(s*3,8.78f,11,.59f,.72f,.9f,brass);
   Girder(new Vector3(s*3,8.8f,11),new Vector3(s*5.4f,11.7f,14),.34f,.47f,iron);
   // Staggered furnaces beyond the parapet keep the roofline open to rain.
   for(int j=0;j<5;j++){
    float x=17*s,z=-12+j*6,h=14+((j*5+s+1)%7);
    Box(x,8,z,3.8f,12,4,black);
    Rod(new Vector3(x,12,z),new Vector3(x,h+3,z),1.39f,iron);
    for(int k=0;k<3;k++)Rod(new Vector3(x,h+k,z),new Vector3(x,h+k+.21f,z),1.52f,k==1?brass:steel);
    for(int k=-2;k<=2;k++)Box(15.54f*s,12.7f,z+.52f*k,.1f,1.85f,.12f,glow);
   }
   for(int j=-2;j<=2;j++){
    float x=j*5.4f;
    Box(x,12,17*s,4.9f,5,3.4f,iron);
    for(int k=-2;k<=2;k++){
     float h=1.3f+.45f*(2-Mathf.Abs(k));
     Box(x+.59f*k,12.6f,15.23f*s,.23f,h,.22f,black);
     Box(x+.59f*k,12.6f,15.09f*s,.09f,h-.18f,.07f,glow);
    }
    for(int k=-1;k<=1;k++){
     float top=16+((j+2)*3+2*k+4)%6;
     Rod(new Vector3(x+k,14,17*s),new Vector3(x+k,top,17*s),.38f,steel);
     Rod(new Vector3(x+k,top-.46f,17*s),new Vector3(x+k,top-.16f,17*s),.46f,brass);
    }
   }
  }
  for(int j=-8;j<=8;j++){
   Quaternion q=Quaternion.AngleAxis(j*10,Vector3.forward);
   var p=new Vector3(0,5.25f,12.9f);
   Piece(p+q*Vector3.up*2.1f,new Vector3(.31f,1.68f,.35f),q,steel);
   Piece(p+q*Vector3.up*2.52f+Vector3.back*.18f,new Vector3(.088f,.61f,.05f),q,j%2==0?glow:brass);
  }

  // The upper gallery carries both record feeds to a suspended escapement.
  Vector3 hub=new Vector3(0,6.88f,22.25f);
  for(int i=0;i<2;i++){
   int s=2*i-1;
   var feed=signal.paths[i];
   Box(s*4.43f,5.22f,22.25f,1.7f,.24f,13.4f,iron);
   Box(s*3.56f,5.11f,22.25f,.11f,.14f,13.4f,brass);
   for(int j=0;j<=18;j++)
    Box(s*3.68f,5.75f,15.77f+j*.72f,.067f,.92f,.067f,steel);
   foreach(float y in new[]{5.62f,6.2f})Box(s*3.68f,y,22.25f,.076f,.066f,13.2f,brass);
   for(int bay=0;bay<3;bay++){
    float z=18.55f+bay*3.7f;
    Box(s*4.66f,7.34f,z,.45f,2.72f,2.46f,iron);
    for(int slit=-2;slit<=2;slit++){
     float length=1.68f-.21f*Mathf.Abs(slit);
     Box(s*4.4f,7.23f,z+slit*.39f,.14f,length+.19f,.31f,black);
     Box(s*4.31f,7.23f,z+slit*.39f,.06f,length,.097f,glow);
    }
    for(int k=0;k<3;k++){
     float x=s*(.65f+1.21f*k);
     Box(x,8.62f,z,1.11f,.16f,3.42f,iron);
     Box(x,8.51f,z,.92f,.08f,3.16f,black);
     Box(x,8.44f,z,.07f,.07f,3.21f,steel);
    }
    if(bay!=1){
     for(int j=-1;j<=1;j+=2){
      var a=new Vector3(3.62f*s,5.32f,z+j*1.68f);
      var b=new Vector3(0,8.34f,z);
      var m=Vector3.Lerp(a,b,.47f)+Vector3.up*.65f;
      Girder(a,m,.18f,.23f,steel);
      Girder(m,b,.18f,.22f,brass);
     }
    }
   }
   var cable=new[]{RelaySignal.Node(i)+Vector3.up*2.8f,
     new Vector3(s*4.17f,4.14f,hub.z+.29f),new Vector3(s*3.44f,6.44f,hub.z+.29f),
     new Vector3(s*2.06f,6.98f,hub.z+.29f)};
   signal.circuits[i]=cable;
   Rod(cable[0],cable[1],.043f,feed);
   var spark=new GameObject("Record pulse "+i);
   spark.transform.SetParent(root);
   spark.AddComponent<MeshFilter>().sharedMesh=pipe;
   spark.AddComponent<MeshRenderer>().sharedMaterial=glow;
   spark.transform.localScale=new Vector3(.18f,.17f,.18f);
   spark.SetActive(false);
   signal.sparks[i]=spark.transform;
   for(int lane=0;lane<3;lane++){
    float z=hub.z+.29f*lane;
    Vector3 a=new Vector3(s*4.17f,4.14f,z),b=new Vector3(s*3.44f,6.44f,z);
    Rod(a,b,lane==1?.051f:.099f,lane==1?feed:brass);
    Rod(b,new Vector3(s*2.06f,6.98f,z),lane==1?.051f:.099f,lane==1?feed:brass);
   }
  }
  // Horizontal concentric rings, cut index marks and a concentric red pilot.
  Vector3 Point(float r,float a,float y)=>hub+Quaternion.Euler(0,a,0)*Vector3.forward*r+Vector3.up*y;
  void Rim(float r,float y,float gauge,Material finish){
   for(int k=0;k<48;k++)Girder(Point(r,k*7.5f,y),Point(r,(k+1)*7.5f,y),gauge,gauge,finish);
  }
  Rod(hub+Vector3.up*.25f,hub+Vector3.up*.47f,2.19f,black);
  Rim(2.23f,.18f,.21f,polished);
  Rim(2.26f,0,.07f,brass);
  Rim(2.04f,-.046f,.051f,glow);
  Rim(1.45f,-.05f,.11f,polished);
  Rim(.81f,-.1f,.14f,brass);
  for(int k=0;k<12;k++){
   float angle=30*k;
   Rod(Point(2.15f,angle,.27f),Point(2.48f,angle,1.84f),.071f,steel);
   Girder(Point(.32f,angle,.11f),Point(2.25f,angle,.11f),.16f,.17f,brass);
   Piece(Point(2.24f,angle,.08f),new Vector3(.27f,.49f,.34f),Quaternion.Euler(0,angle,0),steel);
   Rod(Point(2.24f,angle,-.17f),Point(2.24f,angle,-.23f),.069f,polished);
  }
  Rod(hub+Vector3.up*.28f,hub-Vector3.up*.18f,.62f,polished);
  var glass=new Material(polished);
  glass.SetFloat("_LensMode",2);
  Rod(hub-Vector3.up*.18f,hub-Vector3.up*.32f,.49f,glass);
  Rim(.49f,-.34f,.045f,brass);
  for(int i=0;i<2;i++){
   var mat=signal.paths[i];
   int first=batches[mat].Count;
   float r=i==0?1.75f:1.12f;
   for(int k=0;k<48;k++){
    float a=7.5f*k;
    Piece(Point(r,a,-.072f),new Vector3(k%6==0?.12f:.046f,.062f,k%6==0?.39f:.15f),Quaternion.Euler(0,a,0),mat);
    if(k%12==0)Girder(Point(r-.18f,a+3,-.08f),Point(r+.17f,a+7,-.08f),.045f,.062f,mat);
   }
   var list=batches[mat];
   var pieces=list.GetRange(first,list.Count-first).ToArray();
   list.RemoveRange(first,pieces.Length);
   for(int j=0;j<pieces.Length;j++)pieces[j].transform=Matrix4x4.Translate(-hub)*pieces[j].transform;
   var dial=new GameObject("Ceiling feed "+i);
   dial.transform.SetParent(root);
   dial.transform.position=hub;
   var mesh=new Mesh();
   mesh.CombineMeshes(pieces);
   dial.AddComponent<MeshFilter>().sharedMesh=mesh;
   dial.AddComponent<MeshRenderer>().sharedMaterial=mat;
   signal.crowns[i]=dial.transform;
  }
 }
}

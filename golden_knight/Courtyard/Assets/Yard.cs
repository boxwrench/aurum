using UnityEngine;
using System.Collections.Generic;
public static partial class Yard {
 static Material basalt,iron,brass,glow,steel,black;
 static Transform root;
 static Texture2D grain;
 static Dictionary<Material,List<CombineInstance>> batches;
 static Mesh cube,pipe;
 static Material Finish(Color color,float metal,float gloss){
  var mat=new Material(metal==0?Shader.Find("Standard"):Resources.Load<Shader>("Patina"));if(metal>0)mat.SetTexture("_Grain",grain);mat.color=color;mat.SetFloat("_Metallic",metal);mat.SetFloat("_Glossiness",gloss);return mat;
 }
 static void Piece(Vector3 p,Vector3 size,Quaternion rot,Material mat,bool tube=false){
  if(!batches.ContainsKey(mat)) batches[mat]=new List<CombineInstance>();
  batches[mat].Add(new CombineInstance{mesh=tube?pipe:cube,transform=Matrix4x4.TRS(p,rot,size)});
 }
 static void Box(float x,float y,float z,float w,float h,float d,Material mat,bool solid=false){
  var p=new Vector3(x,y,z);var size=new Vector3(w,h,d);
  Piece(p,size,Quaternion.identity,mat);
  if(solid){var col=root.gameObject.AddComponent<BoxCollider>();col.center=p;col.size=size;}
 }
 static void Rod(Vector3 a,Vector3 b,float radius,Material mat){
  Piece((a+b)/2,new Vector3(radius*2,(a-b).magnitude*.5f,radius*2),Quaternion.FromToRotation(Vector3.up,b-a),mat,true);
 }
 static void Flare(Vector3 p,float w,float h,bool smoke=false){
  var o=GameObject.CreatePrimitive(PrimitiveType.Quad);o.name=smoke?"Steam":"Halo";o.GetComponent<Collider>().enabled=false;
  o.transform.parent=root;o.transform.position=p;o.transform.localScale=new Vector3(w,h,1);
  var mat=new Material(Resources.Load<Shader>("Vapor"));mat.SetFloat("_Mode",smoke?1:0);
  mat.SetTexture("_Grain",grain);mat.color=smoke?new Color(.43f,.52f,.6f,.42f):new Color(1,.48f,.14f,.55f);
  o.GetComponent<Renderer>().sharedMaterial=mat;
 }
 static void Lamp(float x,float y,float z){
  var p=new Vector3(x,y,z);
  Rod(p-Vector3.up*.38f,p+Vector3.up*.38f,.105f,glow);
  foreach(int s in new[]{-1,1}){
   Rod(p+Vector3.up*.37f*s,p+Vector3.up*.48f*s,.19f,brass);
   Box(x+s*.11f,y,z-.04f,.028f,.8f,.04f,black);
  }
  Flare(p-Vector3.forward*.16f,2.1f,2.8f);
  var l=new GameObject("Amber").AddComponent<Light>();l.transform.parent=root;l.transform.position=p-Vector3.forward*.34f;l.color=new Color(1,.46f,.15f);l.range=5.8f;l.intensity=3.8f;
 }
 static void Arch(float x,float z,float radius,float height){
  foreach(int s in new[]{-1,1}){
   Box(x+s*radius,height/2,z,.65f,height,1,basalt,true);
   for(int k=0;k<3;k++){
    var r=radius+.21f*k;var offset=z-.42f+k*.16f;
    var prev=new Vector3(x+s*r, height,offset);
    Rod(prev-Vector3.up*height,prev,.13f,k==1?brass:steel);
    for(int j=1;j<=10;j++){
     var t=j*Mathf.PI/30;
     var next=new Vector3(x+s*r*(2*Mathf.Cos(t)-1),height+2*r*Mathf.Sin(t),offset);
     Rod(prev,next,k==1?.08f:.18f,k==1?brass:steel);prev=next;
    }
   }
  }
 }
 static bool Fluted(Vector3 p){
  var asset=Resources.Load<GameObject>("FlutedColumn");
  if(!asset)return false;
  var parts=asset.GetComponentsInChildren<MeshFilter>();
  var finishes=new Dictionary<string,Material>{{"Iron",iron},{"Steel",steel},{"Black",black},{"Brass",brass}};
  var bounds=new Bounds();
  foreach(var part in parts){
   if(!finishes.Remove(part.name))return false;
   foreach(var v in part.sharedMesh.vertices)bounds.Encapsulate(part.transform.TransformPoint(v));
  }
  if(finishes.Count!=0||(bounds.size-new Vector3(2.16f,15,2.16f)).magnitude>.01f||bounds.min.y<-.001f){
   Debug.LogError("Column import mismatch "+bounds);return false;
  }
  foreach(var part in parts){
   var mat=part.name=="Iron"?iron:part.name=="Steel"?steel:part.name=="Black"?black:brass;
   batches[mat].Add(new CombineInstance{mesh=part.sharedMesh,transform=Matrix4x4.Translate(p)*part.transform.localToWorldMatrix});
  }
  Debug.Log("FLUTED_COLUMN "+bounds);
  return true;
 }
 static void Column(float x,float z){
  var p=new Vector3(x,0,z);
  var c=root.gameObject.AddComponent<CapsuleCollider>();c.center=p+Vector3.up*6;c.radius=1.08f;c.height=14;
  if(x==6 && z==-6 && System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-classicColumn")<0 && Fluted(p))return;
  Rod(p,p+Vector3.up*12,.79f,iron);
  for(int j=0;j<12;j++){
   var v=new Vector3(Mathf.Sin(j*Mathf.PI/6),0,Mathf.Cos(j*Mathf.PI/6));
   Rod(p+v*.79f,p+v*.79f+Vector3.up*11,.086f,steel);
   foreach(float y in new[]{.43f,1.32f,4.8f}){
    var a=p+Vector3.up*y+v*.94f;Rod(a,a+v*.07f,.05f,brass);
   }
  }
  foreach(float y in new[]{.15f,.43f,1.32f,4.8f,6,8,10}){
   Rod(p+Vector3.up*(y-.13f),p+Vector3.up*(y+.13f),.96f,black);
   foreach(int s in new[]{-1,1})Rod(p+Vector3.up*(y+s*.1f),p+Vector3.up*(y+s*.14f),.98f,brass);
  }
  Rod(p,p+Vector3.up*.27f,1.1f,steel);
  Rod(p+Vector3.up*11,p+Vector3.up*15,.38f,black);
 }
 static Mesh Primitive(PrimitiveType t){
  var o=GameObject.CreatePrimitive(t);var mesh=o.GetComponent<MeshFilter>().sharedMesh;o.SetActive(false);Object.Destroy(o);return mesh;
 }
 public static void Build(Camera cam,Transform player){
  root=new GameObject("Foundry court").transform;root.gameObject.layer=8;
  cube=Primitive(PrimitiveType.Cube);pipe=Primitive(PrimitiveType.Cylinder);
  batches=new Dictionary<Material,List<CombineInstance>>();grain=Storm.Grain();
  basalt=Finish(new Color(.125f,.148f,.17f),.2f,.46f);iron=Finish(new Color(.11f,.137f,.16f),.66f,.64f);
  black=Finish(new Color(.067f,.078f,.09f),.54f,.52f);steel=Finish(new Color(.235f,.26f,.29f),.62f,.72f);
  brass=Finish(new Color(.48f,.316f,.15f),.71f,.66f);glow=Finish(new Color(1,.76f,.35f),0,.4f);
  glow.EnableKeyword("_EMISSION");glow.SetColor("_EmissionColor",new Color(3,1.25f,.32f));
  RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=new Color(.105f,.145f,.185f);RenderSettings.fogDensity=.039f;
  RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.34f,.39f,.47f);
  var sun=new GameObject("Cold skylight").AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(39,-148,0);sun.color=new Color(.74f,.87f,1);sun.intensity=1.18f;sun.shadows=LightShadows.Soft;
  var fill=new GameObject("Rim").AddComponent<Light>();fill.type=LightType.Directional;fill.transform.rotation=Quaternion.Euler(26,55,0);fill.color=new Color(.77f,.85f,1);fill.intensity=.55f;
  var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Rain plates";floor.layer=9;
  floor.transform.position=Vector3.down*.15f;floor.transform.localScale=new Vector3(31,.3f,31);
  var wet=new Material(Resources.Load<Shader>("Wet"));wet.SetTexture("_Grain",grain);floor.GetComponent<Renderer>().sharedMaterial=wet;
  var weather=cam.gameObject.AddComponent<Storm>();weather.hero=player;weather.floor=wet;
  foreach(int s in new[]{-1,1}){
   Box(15*s,5,0,.5f,10,30,basalt,true);if(s<0){
    foreach(int wing in new[]{-1,1})Box(8.5f*wing,5,-15,13,10,.5f,basalt,true);
    Box(0,7,-15,4,6,.5f,basalt,true);
   }
   else{
    foreach(int side in new[]{-1,1})Box(8.3f*side,5,15,13.4f,10,.5f,basalt,true);
    Box(0,7,15,3.2f,6,.5f,basalt,true);
   }
   for(int z=-12;z<=12;z+=6){
    float x=s*(z==0?3.55f:6);
    Column(x,z);
    if(z==0||z==-6)Lamp(x,2.26f,z-1.09f);
    Box(s*14,7,z,1,14,1,black);
    for(int j=0;j<5;j++)Rod(new Vector3(14*s,5+j*.34f,z-3),new Vector3(14*s,5+j*.34f,z+3),.145f,iron);
   }
   for(int j=0;j<3;j++){
    float x=s*(8.5f+j*.61f),y=.64f+j*.79f;
    Rod(new Vector3(x,y,-14),new Vector3(x,y,14),.39f,iron);
    for(int z=-13;z<=13;z+=3){
     Rod(new Vector3(x,y,z-.12f),new Vector3(x,y,z+.12f),.47f,steel);
     Rod(new Vector3(x,y,z-.03f),new Vector3(x,y,z+.03f),.49f,brass);
    }
   }
   Box(9*s,.3f,0,2.7f,.6f,28,black,true);
   var barrier=root.gameObject.AddComponent<BoxCollider>();barrier.center=new Vector3(s*9,1.4f,0);barrier.size=new Vector3(2.45f,2.8f,28);
   for(int z=-11;z<13;z+=5){
    Box(9*s,1.42f,z,2.82f,2.7f,.33f,iron);
    Box(9*s,2.77f,z,2.96f,.13f,.47f,steel);
    for(int side=-1;side<=1;side+=2){
     float face=z+side*.2f;
     for(int tube=0;tube<3;tube++){
      var c=new Vector3(s*(8.5f+tube*.61f),.64f+.79f*tube,face);
      Rod(c,c+Vector3.forward*.065f*side,.54f,black);
      Rod(c,c+Vector3.forward*.08f*side,.47f,brass);
      Rod(c,c+Vector3.forward*.11f*side,.41f,iron);
     }
     for(int h=0;h<4;h++)Box(7.8f*s,.72f+h*.55f,face,.19f,.08f,.09f,brass);
    }
    Box(7.55f*s,1.68f,z,.1f,1.7f,.24f,black);
    Box(7.48f*s,1.76f,z,.07f,.42f,.085f,glow);
    Rod(new Vector3(8*s,2.7f,z),new Vector3(8*s,3.1f,z),.23f,iron);
    Flare(new Vector3(8*s,4.3f,z),3.7f,4,true);
   }
   for(int j=-2;j<=2;j++){
    if(j==0)continue;
    float x=5.4f*j;
    Box(x,7,s*14.52f,.83f,14,1,iron);
    for(int k=-1;k<=1;k++)Box(x+k*.22f,6,s*13.98f,.1f,12,.24f,steel);
    Box(x,8.8f,s*14,.99f,.34f,1.16f,brass);
    if(j!=0)Arch(x,s*13.3f,1.73f,4.5f);
   }
   for(int j=-9;j<=9;j++){
    Box(j*1.47f,8.5f,14.11f*s,.12f,1.35f,.21f,j%3==0?glow:steel);
    Rod(new Vector3(j*1.47f,9.4f,s*14.2f),new Vector3(j*1.47f,11+Mathf.Abs(j%4),s*14.2f),.14f,black);
   }
   for(int k=0;k<3;k++){
    Vector3 previous=new Vector3(s*3.55f,6.2f+.3f*k,0);
    for(int j=1;j<=18;j++){
     float t=j/18f;
     Vector3 next=new Vector3(s*(3.55f+2.45f*t),6.2f+.3f*k-(2.25f+k*.32f)*Mathf.Sin(Mathf.PI*t),6*t);
     Rod(previous,next,.045f+k*.014f,black);previous=next;
    }
   }
   for(int j=0;j<3;j++)Box(0,5.5f+.23f*j,s*14,30,.14f,.8f,iron);
   Lamp(s*2.6f,2.55f,10.3f);
   for(int j=0;j<4;j++){
    float x=s*(2.14f+j*.28f);Rod(new Vector3(x,0,11),new Vector3(x,9-j*.85f,11),.17f,steel);
   }
  }
  Arch(0,11,2.15f,3.1f);Arch(0,12.2f,1.78f,3);
  RelayHall(player);
  foreach(var pair in batches){
   var o=new GameObject("Masonry");o.transform.parent=root;
   var mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
   mesh.CombineMeshes(pair.Value.ToArray());o.AddComponent<MeshFilter>().sharedMesh=mesh;var rend=o.AddComponent<MeshRenderer>();rend.sharedMaterial=pair.Key;rend.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  }
  batches.Clear();
  Sovereign(player,floor);
 }
}

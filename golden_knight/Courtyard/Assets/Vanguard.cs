using UnityEngine;

public static partial class Yard {
 // The painting stays rigid at infinity. These nearer silhouettes occlude it from
 // different viewpoints. Keep a clear cone between the rail and the Sovereign.
 static void Vanguard(){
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
  // Segmented hoses echo the throne ribs in the near architecture.
  foreach(int side in new[]{-1,1}){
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
}

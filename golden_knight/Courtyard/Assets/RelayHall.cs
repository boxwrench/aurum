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
  for(int j=0;j<14;j++)Box(0,.002f,15.5f+j,8,.004f,.034f,black);
  // Offset annular ribs surround a suspended hex lock.
  Vector3 center=new Vector3(0,2.80f,28.62f);
  for(int k=0;k<5;k++){
   int n=k<3?48:6;
   float r=new[]{3.22f,2.94f,2.72f,2.29f,1.22f}[k];
   Vector3 Point(int j){
    float a=2*Mathf.PI*j/n;
    return center+new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),-.09f*k);
   }
   for(int j=0;j<n;j++){
    Rod(Point(j),Point(j+1),k==1?.055f:.12f,k==1||k==3?brass:steel);
    if(k==0&&j%2==0)Rod(Point(j),Point(j)+Vector3.back*.24f,.075f,brass);
   }
  }
  Box(0,.42f,27.45f,6,.84f,2.9f,black,true);
  Box(0,.87f,27.45f,6.14f,.12f,3.02f,brass);
  for(int j=-6;j<=6;j++){
   Box(j*.44f,.42f,25.95f,.36f,.7f,.12f,steel);
   Box(j*.44f,.52f,25.88f,.22f,.21f,.06f,black);
   Box(j*.44f,.52f,25.84f,.12f,.06f,.04f,brass);
  }
  var carrier=new Material(glow);
  var signal=root.gameObject.AddComponent<RelaySignal>();
  signal.hero=hero;signal.carrier=carrier;
  for(int j=-2;j<=2;j++)Box(.18f*j,2.80f,28,.085f,1.65f-.48f*Mathf.Abs(j),.1f,carrier);
 }
}

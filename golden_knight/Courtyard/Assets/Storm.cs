using UnityEngine;
[DefaultExecutionOrder(100)]
public class Storm:MonoBehaviour {
 public Material floor;
 public Transform hero;
 Camera source,mirror;
 RenderTexture image;
 Transform rain;
 public static Texture2D Grain(){
  const int n=256;
  var tex=new Texture2D(n,n,TextureFormat.RGBA32,true);
  var pixels=new Color32[n*n];var random=new System.Random(403);
  for(int i=0;i<n*n;i++){
   float x=i%n/256f,y=i/n/256f;
   float Noise(float k){
    float P(float a,float b)=>Mathf.PerlinNoise(18+a*k,18+b*k);
    return Mathf.Lerp(Mathf.Lerp(P(x,y),P(x-1,y),x),Mathf.Lerp(P(x,y-1),P(x-1,y-1),x),y);
   }
   pixels[i]=new Color(.7f*Noise(5)+.3f*Noise(17),Noise(24),(float)random.NextDouble());
  }
  tex.SetPixels32(pixels);tex.Apply();return tex;
 }
 void Start(){
  source=GetComponent<Camera>();
  mirror=new GameObject("Water reflection").AddComponent<Camera>();mirror.enabled=false;
  image=new RenderTexture(480,270,16);image.wrapMode=TextureWrapMode.Clamp;
  floor.mainTexture=image;
  rain=new GameObject("Downpour").transform;rain.gameObject.layer=9;
  var v=new Vector3[12000];var uv=new Vector2[v.Length];var c=new Color[v.Length];var tris=new int[v.Length/4*6];
  var rng=new System.Random(501);
  float R()=>(float)rng.NextDouble();
  for(int i=0;i<v.Length;i+=4){
   var center=new Vector3(22*R()-11,R(),22*R()-11);
   var shade=new Color(R(),R(),1);
   for(int j=0;j<4;j++){v[i+j]=center;c[i+j]=shade;uv[i+j]=new Vector2(j%2,j/2);}
   int k=i/4*6;tris[k]=i;tris[k+1]=i+2;tris[k+2]=i+1;tris[k+3]=i+1;tris[k+4]=i+2;tris[k+5]=i+3;
  }
  var mesh=new Mesh{vertices=v,colors=c,uv=uv,triangles=tris,bounds=new Bounds(Vector3.zero,Vector3.one*32)};
  rain.gameObject.AddComponent<MeshFilter>().mesh=mesh;rain.gameObject.AddComponent<MeshRenderer>().sharedMaterial=new Material(Resources.Load<Shader>("Downpour"));
  var sound=gameObject.AddComponent<AudioSource>();
  var clip=AudioClip.Create("Rain on steel",44100*6,2,44100,false);
  const int fade=4410;
  float[] samples=new float[(clip.samples+fade)*2];float low=0;
  for(int j=0;j<samples.Length;j++){
   low=low*.96f+(R()-.5f)*.04f;
   samples[j]=low+(R()-.5f)*.055f+.016f*Mathf.Sin(Mathf.PI*58*j/44100f);
  }
  // Wrap 100 ms of continuous noise across the boundary with equal-power gains.
  for(int j=0;j<fade*2;j++){
   float t=(j/2)*Mathf.PI*.5f/(fade-1);
   samples[j]=samples[j+clip.samples*2]*Mathf.Cos(t)+samples[j]*Mathf.Sin(t);
  }
  System.Array.Resize(ref samples,clip.samples*2);
  clip.SetData(samples,0);sound.clip=clip;sound.loop=true;sound.volume=.46f;sound.Play();
 }
 bool skipMirror;
 public void BenchmarkMode(string mode){
  skipMirror=mode=="noReflection";
  floor.mainTexture=skipMirror?Texture2D.blackTexture:(Texture)image;
  rain.gameObject.SetActive(mode!="noRain");
  foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
   if(r.name=="Steam")r.enabled=mode!="noSteam";
 }
 void LateUpdate(){
  rain.position=new Vector3(transform.position.x,0,transform.position.z);
  floor.SetVector("_HeroPos",hero.position);
  if(skipMirror||SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
  mirror.CopyFrom(source);mirror.enabled=false;mirror.targetTexture=image;
  mirror.cullingMask=~(1<<9);mirror.allowMSAA=false;
  var p=transform.position;p.y*=-1;
  mirror.transform.SetPositionAndRotation(p,Quaternion.LookRotation(Vector3.Reflect(transform.forward,Vector3.up),-Vector3.Reflect(transform.up,Vector3.up)));
  mirror.Render();
 }
 void OnDestroy(){if(image)image.Release();}
}

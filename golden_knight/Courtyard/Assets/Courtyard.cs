using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
public class Courtyard : MonoBehaviour {
 public GameObject model;
 public Texture2D weave;
 static readonly string[] metals={"Gold","Silver","Champagne","Gunmetal"};
 void FinishArmor(){
  foreach(var skin in knight.GetComponentsInChildren<SkinnedMeshRenderer>()){
   foreach(var mat in skin.materials){
    var name=mat.name.Replace(" (Instance)","");
    if(!mat.HasProperty("_Metallic"))continue;
    bool metal=System.Array.IndexOf(metals,name)>=0;
    mat.SetFloat("_Metallic",metal?.83f:.07f);
    mat.SetFloat("_Glossiness",metal?.73f:.29f);
    if(name=="Mantle"){mat.mainTexture=weave;mat.color=Color.white;}
    if(name=="Optic"||name=="Red falloff"){
     mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",Color.red*(name=="Optic"?4f:.6f));
    }
   }
  }
 }
 public AnimationClip idle, walk, run, draw;
 CharacterController motor;
 Transform knight,helm,armR;
 public const float March=.86f, Charge=1.92f;
 public bool DrawActive=>!free&&direction>=0;
 PivotMotion pivotMotion;
 float lead;
 Camera cam;
 float cameraReach=3.9f,travel;
 RelaySignal relay;
 SovereignLift lift;
 public bool CanBoard=>free&&!pivotMotion.Busy&&direction==0;
 PlayableGraph graph;
 AnimationMixerPlayable mix;
 float yaw,pitch=7,speed,clock,phase;
 int direction;
 bool free=true;
 FoundryBench bench;
 RelayKey key;
 public ChapterFilm Film {get;private set;}
 bool captured,focused,ignoreMouse;
 public bool HeldPose=>!free&&direction==0;
 public bool Connecting=>key!=null&&key.Playing;
 public void Connect()=>key.StartShot();
 void Capture(bool value){
  if(FoundryBench.Testing||RouteCheck.Active||Application.isBatchMode)return;
  captured=value;ignoreMouse=true;
  Cursor.lockState=value?CursorLockMode.Locked:CursorLockMode.None;
  Cursor.visible=!value;
 }
 void OnApplicationFocus(bool value){
  focused=value;
  if(!value)Capture(false);
 }
 void Start(){
  knight=Instantiate(model,transform).transform;
  knight.localPosition=Vector3.zero;
  knight.localRotation=Quaternion.identity;
  FinishArmor();
  foreach(var joint in knight.GetComponentsInChildren<Transform>()){
   if(joint.name=="Helm")helm=joint;
   if(joint.name=="Arm.R")armR=joint;
  }
  motor=gameObject.AddComponent<CharacterController>();
  motor.skinWidth=.025f;motor.height=1.86f;motor.radius=.38f;motor.center=Vector3.up*.94f;motor.stepOffset=.18f;
  var animator=knight.GetComponent<Animator>();if(!animator)animator=knight.gameObject.AddComponent<Animator>();animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
  animator.applyRootMotion=false;
  graph=PlayableGraph.Create("Aurum");
  mix=AnimationMixerPlayable.Create(graph,4);
  var output=AnimationPlayableOutput.Create(graph,"Pose",animator);output.SetSourcePlayable(mix);
  var clips=new[]{idle,walk,run,draw};
  for(int i=0;i<4;i++){
   var p=AnimationClipPlayable.Create(graph,clips[i]);graph.Connect(p,0,mix,i);p.SetSpeed(0);
  }
  pivotMotion=new PivotMotion(transform,knight);
  graph.Play();
  cam=Camera.main;
  if(!cam){cam=new GameObject("Orbit").AddComponent<Camera>();cam.tag="MainCamera";}
  cam.nearClipPlane=.05f;cam.fieldOfView=55;
  cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.073f,.104f,.148f);
  QualitySettings.shadowDistance=24;QualitySettings.antiAliasing=2;
  Yard.Build(cam,transform);
  relay=FindFirstObjectByType<RelaySignal>();
  lift=GetComponent<SovereignLift>();
  cam.gameObject.AddComponent<LorePalette>().Install(knight,weave);
  if(FoundryBench.Testing||RouteCheck.Active)Application.runInBackground=true;
  if(FoundryBench.Testing)bench=gameObject.AddComponent<FoundryBench>();
  key=new RelayKey(transform);
  Film=gameObject.AddComponent<ChapterFilm>();
  Film.Begin("open");
  focused=Application.isFocused;Capture(focused);
  if(RouteCheck.Active)gameObject.AddComponent<RouteCheck>();
 }
 void Update(){
  float dt=Time.deltaTime;
  AudioBoot.Controls();
  if(Input.GetKeyDown(KeyCode.H))Hints=!Hints;
  if(Input.GetKeyDown(KeyCode.Escape)){
   if(Film.Playing)Film.Stop();else if(lift.Reading)lift.Read();else Application.Quit();
  }
  if(focused&&Input.GetKeyDown(KeyCode.Tab))Capture(!captured);
  else if(focused&&!captured&&Input.GetMouseButtonDown(0))Capture(true);
  if(Film.Playing)return;
  lift.Tick(dt);
  if(RouteCheck.Active&&Time.time>2.98f)yaw=145;
  if(bench){yaw=bench.yaw;pitch=bench.pitch;}
  else if(!lift.Locked&&!Connecting&&captured&&!ignoreMouse&&Cursor.lockState==CursorLockMode.Locked){
   yaw+=Input.GetAxisRaw("Mouse X")*2.6f;
   pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2,-87,62);
  }
  ignoreMouse=false;
  if(lift.Calling){
   yaw=Mathf.MoveTowardsAngle(yaw,180,dt*135);
   pitch=Mathf.MoveTowards(pitch,-6,dt*75);
  }
  if(lift.Travelling){
   yaw=Mathf.MoveTowardsAngle(yaw,lift.FacingOut?0:180,dt*180);
   pitch=Mathf.MoveTowards(pitch,-6,dt*90);
  }
  if(!Connecting&&!lift.Locked&&(bench?bench.use:Input.GetKeyDown(KeyCode.E))&&!pivotMotion.Busy&&direction==0&&speed<.05f){direction=free?1:-1;free=false;}
  if(direction!=0){
   clock=Mathf.Clamp(clock+dt*direction,0,draw.length);
   if(clock<=0||clock>=draw.length){direction=0;free=clock<=0;}
  }
  Vector3 input=new Vector3((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),0,(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
  if(RouteCheck.Active)input=Time.time<2.8f?Vector3.forward:Vector3.zero;
  if(bench)input=bench.input;
  if(lift.Locked||Connecting){input=Vector3.zero;speed=0;}
  Vector3 move=Quaternion.Euler(0,yaw,0)*input.normalized;
  bool fast=bench?bench.fast:Input.GetKey(KeyCode.LeftShift)||RouteCheck.Active&&Time.time>1;
  float turn=free&&move.sqrMagnitude>.01f?Vector3.SignedAngle(transform.forward,move,Vector3.up):0;
  // The visor finds the bearing before the torso commits.
  float look=turn;
  bool scanning=relay&&free&&!pivotMotion.Busy&&speed<.025f&&input.sqrMagnitude<.01f;
  if(scanning)look=relay.StationBearing();
  lead=Mathf.MoveTowards(lead,Mathf.Clamp(look,-27,27),dt*(scanning?65:165));
  // Hold the current bearing while braking into an about-face.
  bool reverse=Mathf.Abs(turn)>=135;
  if(!pivotMotion.Busy&&speed<.025f&&Mathf.Abs(turn)>=65)pivotMotion.Begin(turn);
  bool planting=pivotMotion.Busy;
  if(planting)pivotMotion.Advance(dt);
  else if(!reverse&&Mathf.Abs(turn)>.01f)transform.Rotate(0,Mathf.Clamp(turn,-240*dt,240*dt),0);
  float goal=free&&!planting?move.magnitude*(fast?Charge:March)*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(28,105,Mathf.Abs(turn)))):0;
  speed=Mathf.MoveTowards(speed,goal,dt*(speed<goal?4.6f:7f));
  if(motor.enabled)motor.Move((transform.forward*speed-Vector3.up*3)*dt);
  float actual=motor.enabled?Vector3.ProjectOnPlane(motor.velocity,Vector3.up).magnitude:0;
  travel=actual;
  float r=Mathf.InverseLerp(March,Charge,actual),w=Mathf.Clamp01(actual/March);
  mix.SetInputWeight(0,free?1-w:0);mix.SetInputWeight(1,w-r);mix.SetInputWeight(2,r);mix.SetInputWeight(3,free?0:1);
  mix.GetInput(0).SetTime((Time.time*.55f)%idle.length);
  phase=(phase+dt*Mathf.Max(actual,March)/Mathf.Lerp(1.06f,1.28f,r))%1;
  mix.GetInput(1).SetTime(phase*walk.length);
  mix.GetInput(2).SetTime(phase*run.length);
  mix.GetInput(3).SetTime(clock);
 }
 void LateUpdate(){
  // Ease the shoulder into a lower rest only after the authored reach.
  float settle=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.78f,1,clock/draw.length));
  if(armR&&settle>0)armR.rotation=Quaternion.AngleAxis(17*settle,transform.right)*armR.rotation;
  pivotMotion.Pose(Time.deltaTime,free,travel);
  if(helm&&free)helm.rotation=Quaternion.AngleAxis(lead,Vector3.up)*helm.rotation;
  // Decouple sightline from boom below the old -8 degree limit. Lift above
  // the crest and shorten the arm so looking straight up shows the bay overhead.
  float sky=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-8,-80,pitch));
  float overlook=lift.Below&&!lift.Travelling?Mathf.SmoothStep(0,.89f,Mathf.InverseLerp(4,9,SovereignLift.Landing-transform.position.z)):0;
  var pivot=transform.position+Vector3.up*(1.28f+1.1f*sky+overlook);
  var rot=Quaternion.Euler(pitch,yaw,0);
  var back=Quaternion.Euler(Mathf.Max(-8,pitch)*(1-sky),yaw,0)*Vector3.back;
  float d=3.9f;
  if((!lift.Travelling||lift.FacingOut)&&Physics.SphereCast(pivot,.19f,back,out var hit,d,1<<8)) d=Mathf.Max(.3f,hit.distance-.07f);
  // Retract immediately for clearance. Ease back out after passing a jamb.
  if(!lift.Below&&transform.position.z< -14.4f)d=Mathf.Min(d,1.75f);
  cameraReach=Mathf.Min(d,cameraReach+6f*Time.deltaTime);
  cam.transform.SetPositionAndRotation(pivot+back*Mathf.Min(cameraReach,Mathf.Lerp(3.9f,.45f,sky)),rot);
  lift.FrameEye(cam);
  key.Pose(relay.HasKey,relay.Linked);
  bool skip=bench?bench.skip:Input.GetKeyDown(KeyCode.Space);
  if(key.Direct(cam,skip)&&!skip)Film.Begin("send");
 }
 public bool Hints {get;set;}=true;
 void OnGUI(){
  if(Film&&Film.Playing)return;
  if(lift)lift.Hud();
  AudioBoot.Indicator();
  if(Connecting||lift&&lift.Locked)return;
  if(!Hints||RouteCheck.Active||(bench&&!FoundryBench.Review&&!FoundryBench.Pace))return;
  Phosphor.Controls(HeldPose,captured);
 }
 void OnDestroy(){Capture(false);key?.Dispose();if(graph.IsValid())graph.Destroy();}
}

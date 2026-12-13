using UnityEngine;

// One visit to Aegis. The record survives a return to the courtyard, not a restart.
public sealed class RelaySignal : MonoBehaviour {
 public Transform hero;
 public Material carrier;
 public Material[] paths;
 public readonly Transform[] sparks=new Transform[2];
 public readonly Vector3[][] circuits=new Vector3[2][];
 public readonly Transform[] crowns=new Transform[2];
 public readonly Transform[] sectors=new Transform[2];
 readonly float[] turns=new float[2];
 public float Response {get;private set;}
 public int Records {get;private set;}
 public static readonly Vector3 Altar=new Vector3(3.06f,0,25.2f);
 public bool HasKey {get;private set;}
 public Material chase;
 public bool Linked {get;private set;}
 Courtyard player;
 string line;
 float until,activation;
 static readonly Color amber=new Color(1,.43f,.085f);
 static readonly Color crimson=new Color(1,.012f,.003f);
 public static Vector3 Node(int i)=>new Vector3(i==0?-3:3,0,22);
 int Nearby(){
  for(int i=0;i<2;i++)
   if((hero.position-Node(i)).sqrMagnitude<2.05f*2.05f)return i;
  if((hero.position-Altar).sqrMagnitude<1.72f*1.72f)return 3;
  return hero.position.z>24&&Mathf.Abs(hero.position.x)<1.8f?2:-1;
 }
 // A glance at an unread console never turns the body or the orbit camera.
 public float StationBearing(){
  int i=Nearby();
  if(i<0||i>1||(Records&(1<<i))!=0)return 0;
  Vector3 delta=Vector3.ProjectOnPlane(Node(i)-hero.position,Vector3.up);
  if(delta.sqrMagnitude<.04f||Vector3.Dot(hero.forward,delta)<=0)return 0;
  return Vector3.SignedAngle(hero.forward,delta,Vector3.up);
 }
 void Say(string message){line=message;until=Time.time+5.5f;LineVoice.Say(message);}
 public void Read(){
  int near=Nearby();
  if(near<0||Linked)return;
  if(near==3){
   if(HasKey)return;
   HasKey=true;
   Say("The seal is in the hilt. I can hear the line.");
   return;
  }
  if(near==2){
   if(Records!=3){Say("Two records feed this lock. I need both.");return;}
   if(!HasKey){Say("Imprint the hilt at the altar on the right.");return;}
   if(!player.CanBoard){Say("Stow with E and let the turn finish.");return;}
   Linked=true;activation=Time.time;
   player.Connect();
   Say("The line is open. Sending the fault record to Earth.");
  }else{
   Records|=1<<near;
   Say(near==0?"I called every Keep on the line. Only my own signal returned."
      :"One route still carries a signal. It leads into our past.");
  }
 }
 void Start(){
  player=hero.GetComponent<Courtyard>();
  if(!FoundryBench.Testing&&!RouteCheck.Active&&!player.Film.Playing)
   Say("This morning I counted only rain.");
 }
 static void Energize(Material m,Color color,float amount){
  m.color=color*Mathf.Min(1,amount);
  m.SetColor("_EmissionColor",color*amount);
 }
 void Update(){
  if(!player.Film.Playing&&Input.GetKeyDown(KeyCode.F))Read();
  float distance=Vector2.Distance(new Vector2(hero.position.x,hero.position.z),new Vector2(0,28));
  Response=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(4,11,distance));
  float pulse=.84f+.16f*Mathf.Cos(Time.time*2.5f);
  for(int i=0;i<2;i++){
   bool recovered=(Records&(1<<i))!=0;
   turns[i]=Mathf.MoveTowards(turns[i],recovered?1:0,Time.deltaTime*.75f);
   float spin=Mathf.SmoothStep(0,360,turns[i])+(Linked?Mathf.SmoothStep(0,180,(Time.time-activation)/2.2f):0);
   sectors[i].localRotation=Quaternion.AngleAxis(spin*(i==0?1:-1),Vector3.forward);
   // A single upward pulse on the first read. Re-reading cannot restart it.
   float progress=turns[i]*3;
   var spark=sparks[i];
   bool visible=progress>0&&progress<3;
   if(spark.gameObject.activeSelf!=visible)spark.gameObject.SetActive(visible);
   if(visible){
    int j=(int)progress;
    Vector3 a=circuits[i][j],b=circuits[i][j+1];
    spark.position=Vector3.Lerp(a,b,progress-j);
    spark.rotation=Quaternion.FromToRotation(Vector3.up,b-a);
   }
   // Each recovered circuit indexes its own overhead ring. They run together after contact.
   float travel=turns[i]*turns[i]*(3-2*turns[i])*75;
   if(Linked)travel+=12*(Time.time-activation);
   crowns[i].localRotation=Quaternion.AngleAxis(travel*(i==0?1:-1),Vector3.up);
   Energize(paths[i],recovered?crimson:amber,recovered?2.4f:.25f+.66f*pulse);
  }
  chase.SetFloat("_Running",Linked?1:Records==3?.65f:0);
  float power=Linked?3.8f+4*Mathf.Exp(-2*(Time.time-activation)):(Records==3?1.45f:.18f)*Response+.07f;
  Energize(carrier,crimson,power*pulse);
  Shader.SetGlobalFloat("_AegisPower",Mathf.Min(2.3f,power*pulse*.54f));
 }
 void OnDisable(){Shader.SetGlobalFloat("_AegisPower",0);}
 void OnGUI(){
  if(!player||player.Film.Playing||!player.Hints||(FoundryBench.Testing&&!FoundryBench.Relay)||RouteCheck.Active||Event.current.type!=EventType.Repaint)return;
  if(player.Connecting){Phosphor.Status("SEAL // SYNCHRONIZING","[SPACE] Skip");return;}
  bool outside=hero.position.z<12;
  bool reply=Linked&&Time.time>=until&&Time.time<until+6;
  if(outside&&!reply&&Time.time>=until)return;
  int near=Nearby();
  string task=Linked?"Return through the arch":
    outside?"Pass through the arch":Records==3?(HasKey?"Approach the central lock":"Find the right altar"):Records==0?"Read both amber stations":
    "Read the amber station";
  if(near>=0&&!Linked)
   task=near==3?(HasKey?task:"[F] Imprint hilt"):near==2?(Records==3?(HasKey?"[F] Connect seal":"Find the right altar"):Records==0?"Find the amber stations.":"One amber station left."):
    ((Records&(1<<near))!=0?task:(near==0?"[F] Read west record":"[F] Read east record"));
  Phosphor.Status("AEGIS://04   SYS.REC   ["+(Records==3?2:Records==0?0:1)+"/2]",task);
  if(Time.time<until||reply)
   Phosphor.Message(reply?"RX  //  EARTH.21C":"BX-77  //  LOCAL",reply?"We hear you. What do we need to build?":line,
                    reply?Time.time-until:Time.time-until+5.5f);
 }
}

using UnityEngine;

// One visit to Aegis. The record survives a return to the courtyard, not a restart.
public sealed class RelaySignal : MonoBehaviour {
 public Transform hero;
 public Material carrier;
 public Material[] paths;
 public readonly Transform[] sectors=new Transform[2];
 readonly float[] turns=new float[2];
 public float Response {get;private set;}
 public int Records {get;private set;}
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
  return hero.position.z>24&&Mathf.Abs(hero.position.x)<1.8f?2:-1;
 }
 void Say(string message){line=message;until=Time.time+5.5f;}
 public void Read(){
  int near=Nearby();
  if(near<0||Linked)return;
  if(near==2){
   if(Records!=3){Say("Two feeds reach this lock. I need the record from both.");return;}
   Linked=true;activation=Time.time;
   Say("I cannot send them the Citadel. I can send them what we learned.");
  }else{
   Records|=1<<near;
   Say(near==0?"I called every Keep on the line. Only my own signal returned."
      :"One route still carries a signal. It leads into our past.");
  }
 }
 void Start(){
  player=hero.GetComponent<Courtyard>();
  if(!FoundryBench.Testing&&!RouteCheck.Active)
   Say("At this hour, every Keep reported in. Today I counted only rain.");
 }
 static void Energize(Material m,Color color,float amount){
  m.color=color*Mathf.Min(1,amount);
  m.SetColor("_EmissionColor",color*amount);
 }
 void Update(){
  if(Input.GetKeyDown(KeyCode.F))Read();
  float distance=Vector2.Distance(new Vector2(hero.position.x,hero.position.z),new Vector2(0,28));
  Response=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(4,11,distance));
  float pulse=.84f+.16f*Mathf.Cos(Time.time*2.5f);
  for(int i=0;i<2;i++){
   bool recovered=(Records&(1<<i))!=0;
   turns[i]=Mathf.MoveTowards(turns[i],recovered?1:0,Time.deltaTime*.75f);
   float spin=Mathf.SmoothStep(0,360,turns[i])+(Linked?Mathf.SmoothStep(0,180,(Time.time-activation)/2.2f):0);
   sectors[i].localRotation=Quaternion.AngleAxis(spin*(i==0?1:-1),Vector3.forward);
   Energize(paths[i],recovered?crimson:amber,recovered?2.4f:.25f+.66f*pulse);
  }
  float power=Linked?3.8f+4*Mathf.Exp(-2*(Time.time-activation)):(Records==3?1.45f:.18f)*Response+.07f;
  Energize(carrier,crimson,power*pulse);
 }
 void OnGUI(){
  if(!player||!player.Hints||(FoundryBench.Testing&&!FoundryBench.Relay)||RouteCheck.Active||Event.current.type!=EventType.Repaint)return;
  bool outside=hero.position.z<12;
  bool reply=Linked&&Time.time>=until&&Time.time<until+6;
  if(outside&&!reply&&Time.time>=until)return;
  int near=Nearby();
  string task=Linked?"PATH OPEN    /    21ST CENTURY":
    outside?"Reach the relay beyond the arch":Records==3?"Approach the central lock":Records==0?"Read both amber stations":
    Records==1?"Read the eastern station":"Read the western station";
  if(near>=0&&!Linked)
   task=near==2?(Records==3?"F    Open the path to the past":"Lock sealed    /    Recover both records"):
    ((Records&(1<<near))!=0?task:(near==0?"F    Read the west record":"F    Read the east record"));
  var saved=GUI.matrix;var tint=GUI.color;
  float scale=Mathf.Min(Screen.width/740f,Screen.height/440f,1.45f);
  GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
  float w=Screen.width/scale,h=Screen.height/scale;
  void Panel(Rect box){
   GUI.color=new Color(.015f,.021f,.029f,.94f);GUI.DrawTexture(box,Texture2D.whiteTexture);
   GUI.color=Linked?new Color(1,.22f,.11f):new Color(.94f,.69f,.35f);
   GUI.DrawTexture(new Rect(box.x,box.y,3,box.height),Texture2D.whiteTexture);
  }
  Panel(new Rect(18,18,317,56));
  GUI.Label(new Rect(32,23,295,20),"04    /    AEGIS GOES QUIET      "+(Records==3?2:Records==0?0:1)+" / 2");
  GUI.color=Color.white;
  GUI.Label(new Rect(32,44,300,22),task);
  if(Time.time<until||reply){
   Panel(new Rect(w/2-302,h-112,604,42));
   GUI.color=Color.white;
   GUI.Label(new Rect(w/2-287,h-101,580,24),reply?"INCOMING    /    We hear you. What do we need to build?":"BX-77    /    "+line);
  }
  GUI.matrix=saved;GUI.color=tint;
 }
}

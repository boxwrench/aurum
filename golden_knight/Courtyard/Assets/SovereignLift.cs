using UnityEngine;

// The lift owns transit. The linked upper scene and its record bits survive the trip.
public sealed class SovereignLift : MonoBehaviour {
    public const float Depth=256, Landing=-12.65f;
    public GameObject court,rainFloor,landing,shaft,car,lower;
    public Transform[] doors=new Transform[2];
    public RelaySignal relay;
    public bool Travelling {get;private set;}
    public bool Below {get;private set;}
    public bool Reading {get;private set;}
    public bool Locked=>Travelling||Reading;
    public bool AtLift=>Mathf.Abs(transform.position.x)<1.72f&&transform.position.z<(Below?-10.5f:-11.05f)&&transform.position.z> -14.6f;
    public bool AtRail=>Below&&transform.position.z< -21;
    public bool InShaft=>!court.activeSelf;
    public float Height=>Mathf.Clamp01(-transform.position.y/Depth);
    public Texture2D memory;
    CharacterController motor;
    Courtyard player;
    Vector3 start;
    Quaternion facing;
    AudioSource winch,latch;
    AudioClip gate;
    float time;
    const float Close=1.4f,Travel=11,Open=2.3f;
    void Start(){
        player=GetComponent<Courtyard>();
        motor=GetComponent<CharacterController>();
        winch=car.AddComponent<AudioSource>();
        winch.playOnAwake=false;winch.loop=true;
        winch.clip=Resources.Load<AudioClip>("Audio/relay_body");
        winch.volume=0;
        latch=gameObject.AddComponent<AudioSource>();
        latch.playOnAwake=false;latch.pitch=.69f;latch.volume=.24f;
        gate=Resources.Load<AudioClip>("Audio/draw/stow");
    }
    void Gate(float width){
        for(int i=0;i<2;i++)doors[i].localPosition=new Vector3((2*i-1)*(1.56f+3.15f*width),0,-2.06f);
    }
    public void Read(){
        if(Travelling||!relay.Linked)return;
        if(Reading){Reading=false;return;}
        if(!player.CanBoard)return;
        if(AtRail){Reading=true;return;}
        if(!AtLift)return;
        start=transform.position;facing=transform.rotation;
        Travelling=true;time=0;
        motor.enabled=false;
        car.SetActive(true);Gate(1);
        winch.Play();latch.PlayOneShot(gate);
    }
    public void Tick(float dt){
        if(Input.GetKeyDown(KeyCode.F))Read();
        if(landing.activeSelf!=(relay.Linked&&!InShaft))landing.SetActive(relay.Linked&&!InShaft);
        if(!AtLift)arrived=false;
        if(!Travelling)return;
        float before=time;
        time+=dt;
        if(before<Close+Travel&&time>=Close+Travel)latch.PlayOneShot(gate);
        float seal=Mathf.SmoothStep(0,1,time/Close);
        float open=Mathf.SmoothStep(0,1,(time-Close-Travel)/Open);
        float t=Mathf.Clamp01((time-Close)/Travel);
        float progress=Mathf.SmoothStep(0,1,t);
        float y=-Depth*(Below?1-progress:progress);
        var center=new Vector3(0,y,Landing);
        transform.position=Vector3.Lerp(start,center+Vector3.up*.01f,seal);
        transform.rotation=Quaternion.Slerp(facing,Quaternion.Euler(0,180,0),seal);
        car.transform.position=center;
        Gate(1-seal+open);
        winch.volume=.23f*seal*(1-open);
        winch.pitch=.47f+.34f*Mathf.Sin(t*Mathf.PI);
        if(time>=Close&&time<Close+Travel){
            if(!shaft.activeSelf){
                court.SetActive(false);rainFloor.SetActive(false);landing.SetActive(false);
                lower.SetActive(false);shaft.SetActive(true);
            }
        }else if(time>=Close+Travel){
            shaft.SetActive(false);
            court.SetActive(Below);rainFloor.SetActive(Below);lower.SetActive(!Below);
        }
        if(time<Close+Travel+Open)return;
        Travelling=false;Below=!Below;arrived=Below;winch.Stop();car.SetActive(false);
        motor.enabled=true;
        Physics.SyncTransforms();
    }
    bool arrived;
    public void Hud(){
        if(Reading){ShowMemory();return;}
        if(!player.Hints||!relay.Linked||Event.current.type!=EventType.Repaint)return;
        if(Travelling){
            string label=Below?"ASCENT":"DESCENT";
            Phosphor.Status($"AEGIS // {label}   {Height*Depth:000} m",time>Close+Travel?"Interlock released":"Citadel shaft");
        }else if(Below){
            Phosphor.Status("ARCHIVE 02 // VANGUARD",arrived?"Walk to the rail":AtLift?"[F] Return to Foundry":AtRail?"[F] See the memory":"Approach the rail");
            if(AtLift)Phosphor.Message("AEGIS  //  MEMORY 02","THE SCHILTRON SOVEREIGN",2);
        }else if(transform.position.z<11){
            Phosphor.Status("PATH OPEN // LIFT ONLINE",AtLift?"[F] Descend":"Cross the rain court");
        }
    }
    void ShowMemory(){
        if(Event.current.type!=EventType.Repaint)return;
        GUI.depth=50;
        var area=new Rect(0,0,Screen.width,Screen.height);
        GUI.DrawTexture(area,Texture2D.blackTexture);
        GUI.DrawTexture(area,memory,ScaleMode.ScaleToFit);
        if(player.Hints)Phosphor.Status("THE SCHILTRON SOVEREIGN","[F] Leave memory");
    }
}

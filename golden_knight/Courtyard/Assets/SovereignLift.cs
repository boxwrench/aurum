using UnityEngine;

// The lift owns transit. The linked upper scene and its record bits survive the trip.
public sealed class SovereignLift : MonoBehaviour {
    public const float Depth=256, Landing=-17.1f;
    public GameObject threshold,court,rainFloor,landing,shaft,car,lower;
    public Transform[] entrance=new Transform[2];
    float aperture;
    bool disembarking;
    public bool EntranceOpen=>aperture>=.99f;
    public bool FacingOut=>Travelling&&Below&&time>=Close+Travel;
    public Transform[] doors=new Transform[2];
    public RelaySignal relay;
    public bool Travelling {get;private set;}
    public bool Below {get;private set;}
    public bool Reading {get;private set;}
    public bool Locked=>Travelling||Reading||Calling;
    public bool AtLift=>Mathf.Abs(transform.position.x)<1.72f&&transform.position.z<Landing+(Below?2.2f:.55f)&&transform.position.z>Landing-2.7f;
    public bool AtRail=>Below&&transform.position.z<Landing-8.35f;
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
    readonly Material[] galleries=new Material[6];
    readonly Material[] halos=new Material[6];
    readonly Material[] shafts=new Material[6];
    public readonly Transform[] Wheels=new Transform[6];
    public const float Stillness=.68f;
    float quiet;
    public float QuietTime=>quiet;
    readonly float[] delays={0,.72f,1.52f,2.51f,3.79f,6.1f};
    float elapsed;
    public int Replies {get;private set;}
    public bool Calling {get;private set;}
    AudioSource echo;
    // One source per gallery, so each strike's hall tail rings under the next instead of being cut.
    public readonly AudioSource[] Lamps=new AudioSource[6];
    public Material throne;
    public bool Watching {get;private set;}
    float scan;
    bool reversed;
    // Hold at the far edge before picking up the watcher in the foreground.
    void Scan(float dt){
        scan+=dt;
        float u=Mathf.SmoothStep(-1,1,(scan-.33f)/1.65f);
        u=Mathf.Lerp(u,-.28f,Mathf.SmoothStep(0,1,(scan-2.53f)/1.06f));
        float intensity=Mathf.SmoothStep(0,1,scan/.38f);
        if(scan>2.53f&&!reversed){
            reversed=true;
            echo.pitch=.52f;echo.panStereo=.22f;echo.Play();
        }
        if(scan>3.6f)intensity+=.66f*Mathf.Exp(-(scan-3.6f)*3);
        throne.SetVector("_Scanner",new Vector4(u,intensity,0,0));
        if(scan>=5.9f){Calling=false;Watching=true;}
    }
    public void FrameEye(Camera view){
        if(!Calling||scan<=0)return;
        float push=Mathf.SmoothStep(0,1,scan/1.62f)*(1-Mathf.SmoothStep(0,1,(scan-4.42f)/1.48f));
        var t=view.transform;
        Vector3 aim=lower.transform.TransformPoint(new Vector3(-11.54f,19.2f,-58));
        t.position+=Vector3.up*(.54f*push);
        t.rotation=Quaternion.Slerp(t.rotation,Quaternion.LookRotation(aim-t.position),push);
        view.fieldOfView=Mathf.Lerp(55,23,push);
    }
    public Material Gallery(int i,float offset,float width,out Material aura){
        var lamp=galleries[i]=new Material(Resources.Load<Shader>("Echo"));
        lamp.SetFloat("_Start",offset);
        lamp.SetFloat("_Width",width);
        aura=halos[i]=new Material(lamp){renderQueue=3001};
        aura.SetFloat("_Halo",1);
        aura.SetInt("_Dst",1);
        aura.SetInt("_Write",0);
        return lamp;
    }
    public Material Shaft(int i,Texture grain){
        var m=shafts[i]=new Material(Resources.Load<Shader>("SovereignMist"));
        m.SetTexture("_Grain",grain);
        m.SetFloat("_Seed",i*.237f);
        m.SetFloat("_Motion",DiagnosticScan.ReducedMotion?0:1);
        return m;
    }
    void Illuminate(int i,float age,float level){
        var state=new Vector4(age,level,0,0);
        galleries[i].SetVector("_Pulse",state);
        halos[i].SetVector("_Pulse",state);
        shafts[i].SetVector("_Pulse",state);
        // Opposed ratchets take up the load, overrun slightly, then seat.
        float turn=Mathf.SmoothStep(0,101,(age-.035f)/.94f)-Mathf.SmoothStep(0,5,(age-.975f)/.21f);
        Wheels[i].localRotation=Quaternion.AngleAxis(DiagnosticScan.ReducedMotion?0:(i%2==0?turn:-turn),Vector3.forward);
    }
    void Answer(float dt){
        if(elapsed>=7.4f){
            // Film playback suspends Tick. Let the chamber go still on return.
            if(quiet<Stillness){
                quiet=Mathf.Min(Stillness,quiet+dt);
                float level=1-.84f*Mathf.SmoothStep(0,1,quiet/.46f);
                for(int i=0;i<6;i++)Illuminate(i,elapsed+quiet-delays[i],level);
                return;
            }
            Scan(dt);
            return;
        }
        elapsed+=dt;
        while(Replies<6&&elapsed>=delays[Replies]){
            Lamps[Replies].Play();
            Replies++;
        }
        for(int i=0;i<Replies;i++){
            Illuminate(i,elapsed-delays[i],1);
        }
        if(elapsed>=7.4f)player.Film.Begin("end");
    }
    void OnDestroy(){
        if(throne)Destroy(throne);
        foreach(var m in shafts)if(m)Destroy(m);
        foreach(var m in halos)if(m)Destroy(m);
        foreach(var m in galleries)if(m)Destroy(m);
    }
    const float Close=.82f,Travel=2.6f,Open=1.45f;
    void Start(){
        echo=lower.AddComponent<AudioSource>();
        echo.playOnAwake=false;
        echo.clip=Resources.Load<AudioClip>("Audio/sovereign_lock");
        AudioLevels.Tag(echo,Bus.Signal,.54f);
        var strike=Resources.Load<AudioClip>("Audio/echo_lamp");
        for(int i=0;i<6;i++){
            var lamp=Lamps[i]=lower.AddComponent<AudioSource>();
            lamp.playOnAwake=false;lamp.clip=strike;
            lamp.panStereo=i%2==0?.48f:-.48f;
            lamp.pitch=1-.083f*i;
            AudioLevels.Tag(lamp,Bus.World,.6f);
        }
        Entry(0);Gate(0);
        player=GetComponent<Courtyard>();
        motor=GetComponent<CharacterController>();
        winch=car.AddComponent<AudioSource>();
        winch.playOnAwake=false;winch.loop=true;
        winch.clip=Resources.Load<AudioClip>("Audio/lift_run");
        winch.volume=0;
        latch=gameObject.AddComponent<AudioSource>();
        latch.playOnAwake=false;latch.pitch=.69f;latch.volume=.24f;
        gate=Resources.Load<AudioClip>("Audio/lift_gate");
    }
    void Entry(float fraction){
        aperture=fraction;
        for(int i=0;i<2;i++)entrance[i].localPosition=new Vector3((2*i-1)*(1.01f+2.13f*Mathf.SmoothStep(0,1,fraction)),0,2.51f);
    }
    void Gate(float width){
        for(int i=0;i<2;i++)doors[i].localPosition=new Vector3((2*i-1)*(1.56f+3.15f*width),0,-2.06f);
    }
    public void Read(){
        if(Travelling||!relay.Linked)return;
        if(Reading){Reading=false;return;}
        if(!player.CanBoard)return;
        if(AtRail){
            if(Calling)return;
            if(Replies==0)Calling=true;
            else Reading=true;
            return;
        }
        if(!AtLift||(!Below&&(!EntranceOpen||disembarking)))return;
        start=transform.position;facing=transform.rotation;
        Travelling=true;time=0;
        motor.enabled=false;
        car.SetActive(true);Gate(Below?1:0);
        winch.Play();latch.PlayOneShot(gate);
    }
    public void Tick(float dt){
        if(Input.GetKeyDown(KeyCode.F))Read();
        if(Calling&&Below&&!Travelling)Answer(dt);
        if(landing.activeSelf!=(relay.Linked&&!InShaft))landing.SetActive(relay.Linked&&!InShaft);
        if(!AtLift)arrived=false;
        if(!Travelling&&!Below){
            if(transform.position.z> -13.6f)disembarking=false;
            bool near=relay.Linked&&transform.position.z< -10.1f&&Mathf.Abs(transform.position.x)<4.2f;
            if(near&&aperture==0)latch.PlayOneShot(gate);
            Entry(Mathf.MoveTowards(aperture,near?1:0,dt/.86f));
            if(AtLift&&EntranceOpen&&!disembarking)Read();
        }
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
        Gate(Below?1-seal:open);
        Entry(Below?open:1-seal);
        if(FacingOut)transform.rotation=Quaternion.Euler(0,Mathf.Lerp(180,0,open),0);
        winch.volume=.23f*seal*(1-open);
        winch.pitch=.47f+.34f*Mathf.Sin(t*Mathf.PI);
        if(time>=Close&&time<Close+Travel){
            if(!shaft.activeSelf){
                threshold.SetActive(false);court.SetActive(false);rainFloor.SetActive(false);landing.SetActive(false);
                lower.SetActive(false);shaft.SetActive(true);
            }
        }else if(time>=Close+Travel){
            shaft.SetActive(false);
            threshold.SetActive(Below);court.SetActive(Below);rainFloor.SetActive(Below);lower.SetActive(!Below);
        }
        if(time<Close+Travel+Open)return;
        Travelling=false;Below=!Below;arrived=Below;disembarking=!Below;winch.Stop();car.SetActive(!Below);
        motor.enabled=true;
        Physics.SyncTransforms();
    }
    bool arrived;
    public void Hud(){
        if(Reading){ShowMemory();return;}
        if(!player.Hints||!relay.Linked||Event.current.type!=EventType.Repaint)return;
        if(Calling&&elapsed>=7.4f)return;
        if(Travelling){
            string label=Below?"ASCENT":"DESCENT";
            Phosphor.Status($"AEGIS // {label}   {Height*Depth:000} m",time>Close+Travel?"Interlock released":"Citadel shaft");
        }else if(Below){
            Phosphor.Status("ARCHIVE 02 // VANGUARD",arrived?"Walk to the rail":AtLift?"[F] Return to Foundry":AtRail?(Calling?$"Listening   {Replies} / 6":Replies==0?"[F] Call the six Keeps":"[F] See the memory"):"Approach the rail");
            if(AtRail&&Replies==6&&!Calling)Phosphor.Message("AEGIS  //  04","That last one wasn’t an echo.",2);
            if(AtLift)Phosphor.Message("AEGIS  //  MEMORY 02","THE SCHILTRON SOVEREIGN",2);
        }else if(transform.position.z<11){
            Phosphor.Status("PATH OPEN // LIFT ONLINE",disembarking?"Exit to the Foundry":aperture>0?"Walk into the lift":"Cross the rain court");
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

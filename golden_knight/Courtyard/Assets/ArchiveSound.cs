using System.Collections.Generic;
using UnityEngine;

// The Sovereign archive, 256 m down: room tone that fades in with depth as the lift falls, far structure
// settling in a long dark reverb, a rail-joint clack for every 12 m of shaft the car passes, and the red
// scanner's beam hum, which follows the beam: its brightness sets the level and its sweep sets the pan.
// Reads SovereignLift's public state and the scanner material only; the runtime owns the lift.
public sealed class ArchiveSound : MonoBehaviour {
    public const float Joint=12;           // metres of shaft between rail joints
    const float AirLevel=.5f,BeamLevel=.55f;
    public Courtyard hero;
    SovereignLift lift;
    AudioSource air,beam,clack;
    LeveledSource airLevel,beamLevel;
    AudioClip[] settles;
    AudioReverbZone vault;
    float nextSettle,rail,lastY;

    // Depth blend: the Foundry's beds give way to the archive in the lower half of the shaft.
    public static float Depth(float y)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(-120,-240,y));
    // Rail joints passed this frame; `rail` carries the distance since the last joint between frames.
    public static int Joints(ref float rail,float distance){
        rail+=Mathf.Abs(distance);
        int n=Mathf.FloorToInt(rail/Joint);
        rail-=n*Joint;
        return n;
    }
    // The beam's level and pan from the scanner material: x is the sweep (-1 left to 1 right), y the brightness.
    public static float BeamGain(Vector4 scanner,bool watching)=>BeamLevel*Mathf.Clamp(scanner.y,0,1.5f)*(watching?.5f:1);
    public static float BeamPan(Vector4 scanner)=>Mathf.Clamp(scanner.x*.85f,-.85f,.85f);

    static AudioClip Clip(string name){
        var c=Resources.Load<AudioClip>("Audio/"+name);
        if(!c)Debug.LogError("Missing audio clip Audio/"+name);
        return c;
    }
    AudioSource Loop(string name,out LeveledSource level){
        var s=new GameObject("Archive "+name).AddComponent<AudioSource>();
        s.transform.SetParent(transform,false);
        s.clip=Clip(name);s.loop=true;s.spatialBlend=0;
        level=AudioLevels.Tag(s,Bus.World,0);
        if(s.clip)s.time=Random.Range(0f,s.clip.length*.9f);
        s.Play();
        return s;
    }
    void Start(){
        lift=hero.GetComponent<SovereignLift>();
        if(!lift){enabled=false;return;}
        air=Loop("archive_air",out airLevel);
        beam=Loop("sovereign_scan",out beamLevel);
        clack=new GameObject("Archive rail").AddComponent<AudioSource>();
        clack.transform.SetParent(transform,false);
        clack.clip=Clip("lift_clack");clack.spatialBlend=0;
        AudioLevels.Tag(clack,Bus.World,.5f);
        settles=Resources.LoadAll<AudioClip>("Audio/archive");
        vault=new GameObject("Reverb archive").AddComponent<AudioReverbZone>();
        vault.transform.position=new Vector3(0,-SovereignLift.Depth+4,SovereignLift.Landing-12);
        vault.minDistance=40;vault.maxDistance=70;
        vault.reverbPreset=AudioReverbPreset.User;
        vault.room=-500;vault.roomHF=-1600;vault.decayTime=7.5f;vault.decayHFRatio=.4f;
        vault.reflections=-1200;vault.reverb=-100;vault.reverbDelay=.08f;vault.diffusion=100;vault.density=100;
        lastY=hero.transform.position.y;
        nextSettle=Time.time+Random.Range(3f,8f);
        if(FoundryBench.Descent)Application.logMessageReceived+=Watch;
    }
    void OnDestroy(){Application.logMessageReceived-=Watch;}
    void Update(){
        float y=hero.transform.position.y,deep=Depth(y);
        airLevel.Base=AirLevel*deep;
        if(lift.Travelling){
            int n=Joints(ref rail,y-lastY);
            float speed=Mathf.Abs(y-lastY)/Mathf.Max(Time.deltaTime,1e-4f);
            for(int i=0;i<n;i++)clack.PlayOneShot(clack.clip,Mathf.Clamp01(.25f+speed/80));
            Clacks+=n;
        }else rail=0;
        lastY=y;
        var scanner=lift.Below&&lift.throne?lift.throne.GetVector("_Scanner"):Vector4.zero;
        beamLevel.Base=hero.Film.Playing?0:BeamGain(scanner,lift.Watching);
        beam.panStereo=BeamPan(scanner);
        if(lift.Calling&&beamLevel.Base>0){
            BeamPeak=Mathf.Max(BeamPeak,beamLevel.Base);
            PanLow=Mathf.Min(PanLow,beam.panStereo);PanHigh=Mathf.Max(PanHigh,beam.panStereo);
        }
        if(lift.Calling&&scanner.y<=0&&beamLevel.Base>0)BeamEarly=true;
        if(deep>.9f&&!lift.Travelling&&!hero.Film.Playing&&settles.Length>0&&Time.time>=nextSettle){
            nextSettle=Time.time+Random.Range(5f,12f);
            var dir=Random.insideUnitCircle.normalized*Random.Range(15f,40f);
            var s=new GameObject("Archive settle").AddComponent<AudioSource>();
            s.transform.position=hero.transform.position+new Vector3(dir.x,Random.Range(0f,20f),dir.y);
            s.clip=settles[Random.Range(0,settles.Length)];
            AudioLevels.Tag(s,Bus.World,.6f);
            s.spatialBlend=.8f;s.minDistance=8;s.maxDistance=80;s.pitch=Random.Range(.9f,1.05f);s.dopplerLevel=0;
            s.Play();Destroy(s.gameObject,s.clip.length/s.pitch+.2f);
            Settles++;
        }
        if(lift.AtRail){
            AirAtRail=airLevel.Base;
            InVault|=Vector3.Distance(hero.transform.position,vault.transform.position)<vault.minDistance;
        }
        if(lift.Travelling&&!trip){trip=true;clacksAtStart=Clacks;}
        if(!lift.Travelling&&trip){trip=false;Trips.Add(Clacks-clacksAtStart);}
    }

    // Descent self-check: reported beside the bench's own result.
    public int Clacks,Settles;
    public float AirAtRail=-1,BeamPeak,PanLow,PanHigh;
    public bool InVault,BeamEarly;
    public readonly List<int> Trips=new List<int>();
    bool trip,reported;
    int clacksAtStart,failures;
    readonly List<string> lines=new List<string>();
    void Check(string name,bool ok){lines.Add($"ASSERT {name} {ok}");if(!ok)failures++;}
    void Watch(string message,string stack,LogType type){
        if(reported||!message.StartsWith("FOUNDRY_FAILURES"))return;
        reported=true;
        float r=0;
        bool joints=Joints(ref r,11.9f)==0&&Joints(ref r,.2f)==1&&Mathf.Abs(r-.1f)<1e-4f&&Joints(ref r,-36)==3;
        Check("one clack per 12 m of rail",joints);
        Check("archive fades in with depth",Depth(0)==0&&Depth(-100)==0&&Depth(-SovereignLift.Depth)==1&&Depth(-180)>.3f&&Depth(-180)<.7f);
        Check("beam follows the scanner",BeamPan(new Vector4(-1,1))<-.8f&&BeamPan(new Vector4(1,1))>.8f&&BeamGain(new Vector4(0,0),false)==0&&BeamGain(new Vector4(0,1),true)<BeamGain(new Vector4(0,1),false));
        var scape=Camera.main?Camera.main.GetComponent<Soundscape>():null;
        Check("archive room at the rail",AirAtRail>=AirLevel*.99f);
        Check("no Foundry pipe ticks below",scape&&scape.PipesBelow==0);
        Check("structure settles below",Settles>=1);
        Check("rail clacks each trip",Trips.Count>=2&&Trips.TrueForAll(n=>Mathf.Abs(n-SovereignLift.Depth/Joint)<=1.01f));
        Check("beam sweeps across",BeamPeak>.4f&&PanLow< -.6f&&PanHigh>.6f&&!BeamEarly);
        Check("overlook in the vault reverb",InVault);
        foreach(var l in lines)Debug.Log(l);
        Debug.Log($"ARCHIVE clacks={string.Join("/",Trips)} settles={Settles} airAtRail={AirAtRail:F2} beamPeak={BeamPeak:F2} pan={PanLow:F2}..{PanHigh:F2} pipesBelow={(scape?scape.PipesBelow:-1)}");
        Debug.Log("ARCHIVE_FAILURES "+failures);
    }
}

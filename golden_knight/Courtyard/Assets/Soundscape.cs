using System.Collections.Generic;
using UnityEngine;

// The place: the keep's low drone, rain that changes as BX-77 passes under the arch into the hall,
// steam and lamp hum where they are seen, distant pipe ticks, and long dark reverb in both spaces.
public sealed class Soundscape : MonoBehaviour {
    public Transform hero;
    public float ShelterWeight{get;private set;}
    public float Swell; // extra rain after the failed roll call; set by Poll, fades out over about 4 s
    public int PipesBelow; // Foundry pipe ticks are not heard in the archive; ArchiveSound has its own
    const float ArchStart=15f,HallThreshold=19.7f,RainLevel=.55f; // beds sit under the footfalls
    AudioSource keep,rainOpen,rainSheltered;
    LeveledSource keepLevel,openLevel,shelteredLevel;
    public AudioSource OpenRain=>rainOpen;
    AudioClip[] pipes;
    float nextTick;

    static AudioClip Clip(string name){
        var c=Resources.Load<AudioClip>("Audio/"+name);
        if(!c)Debug.LogError("Missing audio clip Audio/"+name);
        return c;
    }
    AudioSource Bed(string name,float volume){
        var s=new GameObject("Bed "+name).AddComponent<AudioSource>();
        s.transform.SetParent(transform,false);
        s.clip=Clip(name);s.loop=true;s.spatialBlend=0;
        AudioLevels.Tag(s,Bus.World,volume);
        s.time=Random.Range(0f,s.clip?s.clip.length*.9f:0);s.Play();
        return s;
    }
    static AudioSource Emitter(string name,Vector3 at,float volume,float max){
        var s=new GameObject("Emitter "+name).AddComponent<AudioSource>();
        s.transform.position=at;
        s.clip=Clip(name);s.loop=true;
        AudioLevels.Tag(s,Bus.World,volume);
        s.spatialBlend=1;s.rolloffMode=AudioRolloffMode.Logarithmic;s.minDistance=1;s.maxDistance=max;s.dopplerLevel=0;
        if(s.clip)s.time=Random.Range(0f,s.clip.length*.9f);
        s.Play();
        return s;
    }
    // Several quads make one vent or one lamp; place one source per cluster.
    static List<Vector3> Clusters(string objectName,float radius){
        var found=new List<Vector3>();
        foreach(var t in FindObjectsByType<Transform>(FindObjectsSortMode.None)){
            if(t.name!=objectName)continue;
            if(!found.Exists(p=>(p-t.position).sqrMagnitude<radius*radius))found.Add(t.position);
        }
        return found;
    }
    static void Reverb(string name,Vector3 at,float min,float max,float decay){
        var z=new GameObject("Reverb "+name).AddComponent<AudioReverbZone>();
        z.transform.position=at;z.minDistance=min;z.maxDistance=max;
        z.reverbPreset=AudioReverbPreset.User;
        z.room=-600;z.roomHF=-1200;z.decayTime=decay;z.decayHFRatio=.45f;
        z.reflections=-900;z.reverb=-200;z.reverbDelay=.04f;z.diffusion=100;z.density=100;
    }
    void Start(){
        keep=Bed("keep",.4f);
        rainOpen=Bed("rain_open",RainLevel);
        rainSheltered=Bed("rain_sheltered",0);
        keepLevel=keep.GetComponent<LeveledSource>();openLevel=rainOpen.GetComponent<LeveledSource>();shelteredLevel=rainSheltered.GetComponent<LeveledSource>();
        var steam=Clusters("Steam",1.5f);
        foreach(var p in steam)Emitter("steam",p,.7f,14);
        var lamps=Clusters("Amber",1f);
        foreach(var p in lamps)Emitter("lamp",p,.35f,9);
        pipes=Resources.LoadAll<AudioClip>("Audio/pipes");
        Reverb("courtyard",new Vector3(0,3,-2),16,20,4.2f);
        Reverb("hall",new Vector3(0,4,26),8,12,5.5f);
        nextTick=Time.time+Random.Range(2f,7f);
        Debug.Log($"SOUNDSCAPE emitters steam={steam.Count} lamp={lamps.Count} pipes={pipes.Length}");
    }
    void Update(){
        float z=hero?hero.position.z:0;
        ShelterWeight=Mathf.SmoothStep(0,1,Mathf.InverseLerp(ArchStart,HallThreshold,z));
        float surface=hero?Mathf.InverseLerp(-8,0,hero.position.y):1;
        Swell=Mathf.Max(0,Swell-Time.deltaTime*.35f/4);
        openLevel.Base=RainLevel*(1-ShelterWeight)*surface*(1+Swell);
        shelteredLevel.Base=RainLevel*ShelterWeight*surface*(1+Swell);
        float deep=hero?ArchiveSound.Depth(hero.position.y):0;
        keepLevel.Base=.4f*(1-.75f*deep);   // the Keep's drone recedes overhead
        if(hero&&pipes.Length>0&&Time.time>=nextTick&&deep>.5f){nextTick=Time.time+Random.Range(2f,7f);}
        if(hero&&pipes.Length>0&&Time.time>=nextTick){
            nextTick=Time.time+Random.Range(2f,7f);
            var dir=Random.insideUnitCircle.normalized*Random.Range(4f,12f);
            var at=hero.position+new Vector3(dir.x,Random.Range(1.5f,5f),dir.y);
            var s=new GameObject("Pipe tick").AddComponent<AudioSource>();
            if(deep>.5f)PipesBelow++;
            s.transform.position=at;s.clip=pipes[Random.Range(0,pipes.Length)];
            AudioLevels.Tag(s,Bus.World,.5f);
            s.spatialBlend=1;s.minDistance=2;s.maxDistance=20;s.pitch=Random.Range(.9f,1.08f);s.dopplerLevel=0;
            s.Play();Destroy(s.gameObject,s.clip.length+.2f);
        }
    }
}

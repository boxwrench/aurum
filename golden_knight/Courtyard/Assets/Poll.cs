using System.Collections;
using UnityEngine;

// The failed roll call. Early in a new session BX-77 polls the Keeps: six pings, each followed by open
// line where an answer should be. None comes. The rain rises a little in the space after.
// A session that already has progress (a restored checkpoint) skips it, as do scripted bench routes.
// The delay counts quiet time after the opening film, so the roll call never plays under it.
public sealed class Poll : MonoBehaviour {
    public int Pings;
    public bool Started,Done;
    public float StartedAt=-1,DoneAt=-1;
    const int Keeps=6;
    const float Delay=1.5f,PingLength=.18f,ListenLength=.55f;
    static void Voice(Transform root,AudioClip clip,double at){
        var s=new GameObject(clip.name).AddComponent<AudioSource>();
        s.transform.SetParent(root,false);
        s.clip=clip;s.spatialBlend=0;s.playOnAwake=false;
        AudioLevels.Tag(s,Bus.Signal,.8f);
        s.PlayScheduled(at);
    }
    public static bool ShouldPoll(int records,bool linked)=>records==0&&!linked;
    public static float Quiet(float quiet,bool filmPlaying,float dt)=>filmPlaying?0:quiet+dt;
    IEnumerator Start(){
        var court=FindFirstObjectByType<Courtyard>();
        yield return null; // let Courtyard.Start begin the opening film
        float quiet=0;
        while(quiet<Delay){quiet=Quiet(quiet,court&&court.Film&&court.Film.Playing,Time.deltaTime);yield return null;}
        var signal=FindFirstObjectByType<RelaySignal>();
        if(FoundryBench.Testing||(signal&&!ShouldPoll(signal.Records,signal.Linked))){Destroy(this);yield break;}
        var ping=Resources.Load<AudioClip>("Audio/poll_ping");
        var listen=Resources.Load<AudioClip>("Audio/poll_listen");
        if(!ping||!listen){Debug.LogError("Missing poll clips under Resources/Audio");yield break;}
        // Schedule the whole roll call on the audio clock so its rhythm is exact; frame-timed waits drift
        // by up to a frame per step.
        var root=new GameObject("Roll call").transform;root.SetParent(transform,false);
        double step=PingLength+ListenLength,start=AudioSettings.dspTime+.1;
        for(int i=0;i<Keeps;i++){
            Voice(root,ping,start+i*step);
            Voice(root,listen,start+i*step+PingLength);
        }
        while(AudioSettings.dspTime<start)yield return null;
        Started=true;StartedAt=Time.time;
        while(Pings<Keeps){
            Pings=Mathf.Min(Keeps,1+(int)((AudioSettings.dspTime-start)/step));
            yield return null;
        }
        while(AudioSettings.dspTime<start+Keeps*step)yield return null;
        Done=true;DoneAt=Time.time;
        Destroy(root.gameObject,1);
        var scape=FindFirstObjectByType<Soundscape>();
        if(scape)scape.Swell=.35f;
    }
}

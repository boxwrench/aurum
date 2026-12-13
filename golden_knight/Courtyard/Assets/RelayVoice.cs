using System;
using UnityEngine;

// BX-77's Hex-Lock reactor and the relay answering it, on the beat the relay glow shows.
// RelaySignal brightens with cos(2.5 t), so its peaks fall every 2π/2.5 s of game time. Each pulse is
// scheduled on the audio clock just before its peak; the relay's answer lands half a period later.
// Distance sets how loud the relay is. The story beats follow RelaySignal's public state: a record bit
// turning on voices that station once (repeat reads change nothing, so they stay silent), Linked turning on
// voices the opening, and the reply sounds when its text appears, 5.5 s later.
public sealed class RelayVoice : MonoBehaviour {
    public Transform hero;
    public double LastPeakError,MaxPeakError; // seconds between a scheduled pulse and the DSP time of its visual peak
    public int Pulses,Booms;
    // Audio checks only: every pulse's error, and those with no frame over 40 ms after the voice's last re-aim,
    // the only stretch a hitch can no longer be corrected in.
    public readonly System.Collections.Generic.List<double> PeakErrors=new System.Collections.Generic.List<double>(),SteadyErrors=new System.Collections.Generic.List<double>();
    float longestFrame;
    public float RelayGain=.08f,TerminalPeak;
    public int ReadSounds,OpenSounds,ReplySounds; // story beats voiced so far
    public float OpenedAt=-1,RepliedAt=-1;        // game time each was voiced
    const double Rate=2.5,Lookahead=.12; // > one frame + one mix buffer; shorter means less clock drift
    static readonly double Period=2*Math.PI/Rate;
    static readonly Vector3 HexLock=new Vector3(0,2.8f,28.62f),Terminal=new Vector3(0,1.2f,26.2f);
    readonly AudioSource[] reactor=new AudioSource[2],relay=new AudioSource[2];
    AudioSource boom,terminal;
    RelaySignal signal;
    int flip;
    double scheduledPeak=-1,scheduledDsp,scheduledRelay;
    AudioSource pendingReactor,pendingRelay,pendingBoom; // scheduled but not yet started: still re-aimable
    const double Guard=.025; // stop re-aiming a voice once it is within about one mix buffer of starting
    bool measured,awake,boomPending;
    double offset=double.NegativeInfinity,offsetAt;
    const float ReplyDelay=5.5f,ReplyLength=6f; // RelaySignal shows the reply 5.5 s after opening, for 6 s
    AudioClip clack,grind,data;
    AudioSource opening,lockGrind,reply;
    readonly AudioSource[] station=new AudioSource[2];
    readonly float[] stationEnds=new float[2];
    readonly CueLatch latch=new CueLatch();
    LeveledSource terminalLevel,replyLevel;
    readonly LeveledSource[] relayLevel=new LeveledSource[2],stationLevel=new LeveledSource[2];
    float replyAt=-1;

    // AudioSettings.dspTime only advances once per mix buffer (20 ms here), so a single reading can be a
    // whole buffer stale. dspTime - realtime never exceeds its true value; the running maximum, leaking
    // 1 ms per second to follow sound-card clock drift, recovers the true offset to well under a millisecond.
    double DspNow(){
        double r=Time.realtimeSinceStartupAsDouble,sample=AudioSettings.dspTime-r;
        offset-=(r-offsetAt)*.001;offsetAt=r;
        if(sample>offset)offset=sample;
        return r+offset;
    }
    static AudioSource Source(string name,string clip,Transform parent,Vector3 at,float blend,float min,float max){
        var s=new GameObject(name).AddComponent<AudioSource>();
        s.transform.SetParent(parent,false);s.transform.position=at;
        s.clip=Resources.Load<AudioClip>("Audio/"+clip);
        if(!s.clip)Debug.LogError("Missing audio clip Audio/"+clip);
        s.playOnAwake=false;s.spatialBlend=blend;s.rolloffMode=AudioRolloffMode.Logarithmic;
        s.minDistance=min;s.maxDistance=max;s.dopplerLevel=0;
        AudioLevels.Tag(s,Bus.Signal,1);
        return s;
    }
    void Start(){
        var place=new GameObject("Relay voice").transform;
        for(int i=0;i<2;i++){
            reactor[i]=Source("Reactor "+i,"reactor",hero,hero.position+Vector3.up*1.4f,.3f,2,30);
            reactor[i].GetComponent<LeveledSource>().Base=.35f; // felt under the footfalls, not over them
            relay[i]=Source("Relay "+i,"relay_body",place,HexLock,.85f,4,60);
            relayLevel[i]=relay[i].GetComponent<LeveledSource>();
        }
        boom=Source("Relay boom","relay_boom",place,HexLock,.85f,5,80);
        terminal=Source("Terminal","terminal",place,Terminal,1,1,10);
        terminalLevel=terminal.GetComponent<LeveledSource>();
        terminal.loop=true;terminalLevel.Base=0;terminal.Play();
        clack=Resources.Load<AudioClip>("Audio/draw/draw");
        grind=Resources.Load<AudioClip>("Audio/draw/stow");
        data=terminal.clip;
        for(int i=0;i<2;i++){
            station[i]=Source("Station "+i,"terminal",place,RelaySignal.Node(i)+Vector3.up*1.1f,1,1,12);
            station[i].loop=true;
            stationLevel[i]=station[i].GetComponent<LeveledSource>();
        }
        // The listener trails the avatar by 3.9 m. Keep the opening at full level
        // from the console, independently of booms already queued on the DSP clock.
        opening=Source("Lock release","relay_boom",place,HexLock,.85f,7.5f,80);
        lockGrind=Source("Lock grind","draw/stow",place,HexLock,.9f,6.5f,40);
        lockGrind.pitch=.7f; // the sectors are heavy; the switch grind an octave-ish down
        reply=Source("Reply","terminal",place,Terminal,.25f,2,30);
        replyLevel=reply.GetComponent<LeveledSource>();
    }
    void Story(){
        var (fresh,opened)=latch.Observe(signal.Records,signal.Linked);
        for(int i=0;i<2;i++){
            if((fresh&(1<<i))==0)continue;
            ReadSounds++;
            station[i].PlayOneShot(clack,1);
            stationLevel[i].Base=.7f;station[i].time=UnityEngine.Random.Range(0,data.length*.8f);station[i].Play();
            stationEnds[i]=Time.time+1.6f;
        }
        for(int i=0;i<2;i++)
            if(station[i].isPlaying&&stationEnds[i]>0){
                float left=stationEnds[i]-Time.time;
                stationLevel[i].Base=.7f*Mathf.Clamp01(left/.3f);
                if(left<=0){station[i].Stop();stationEnds[i]=0;}
            }
        if(opened){
            OpenSounds++;OpenedAt=Time.time;
            opening.PlayOneShot(opening.clip,1.45f);
            lockGrind.PlayOneShot(lockGrind.clip,1.3f);
            replyAt=Time.time+ReplyDelay;
        }
        if(replyAt>0&&Time.time>=replyAt){
            ReplySounds++;RepliedAt=Time.time;replyAt=-1;
            replyLevel.Base=.9f;reply.time=0;reply.Play();
            boom.PlayOneShot(boom.clip,.5f);
            LineVoice.Cue("earth");   // RelaySignal shows Earth's reply at this same moment
        }
        if(RepliedAt>0&&reply.isPlaying){
            float left=RepliedAt+ReplyLength-Time.time;
            replyLevel.Base=.9f*Mathf.Clamp01(left);
            if(left<=0)reply.Stop();
        }
    }
    void Update(){
        if(!signal)signal=FindFirstObjectByType<RelaySignal>();
        float response=signal?signal.Response:0;
        float dt=Time.deltaTime;
        bool linked=signal&&signal.Linked;
        // Once the path is open the relay never falls fully quiet again; at the opening it surges and settles.
        float floor=linked?.22f:.08f;
        float surge=linked&&OpenedAt>=0?.5f*Mathf.Exp(-2*(Time.time-OpenedAt)):0;
        RelayGain+=(Mathf.Min(1,floor+(1-floor)*response+surge)-RelayGain)*(1-Mathf.Exp(-dt/.5f));
        if(signal)Story();
        foreach(var l in relayLevel)l.Base=RelayGain;
        // The relay wakes once as BX-77 approaches; it can wake again after he has left it at rest.
        if(!awake&&response>.05f){awake=true;boomPending=true;}
        if(awake&&response<.01f)awake=false;
        float termTarget=response>.9f?.8f:0;
        terminalLevel.Base=Mathf.MoveTowards(terminalLevel.Base,termTarget,dt*.8f/1.5f);
        TerminalPeak=Mathf.Max(TerminalPeak,terminalLevel.Base);

        double dspNow=DspNow();
        double now=Time.timeAsDouble,peak=Math.Ceiling(now/Period)*Period;
        if(scheduledPeak>=0&&!measured&&now>=scheduledPeak){
            // The DSP time this frame stands for, minus how far past the peak the frame is.
            LastPeakError=Math.Abs(scheduledDsp-(dspNow-(now-scheduledPeak)));
            longestFrame=Mathf.Max(longestFrame,Time.unscaledDeltaTime);
            if(Pulses>1){
                MaxPeakError=Math.Max(MaxPeakError,LastPeakError);
                if(AudioBoot.Check){PeakErrors.Add(LastPeakError);if(longestFrame<.04f)SteadyErrors.Add(LastPeakError);}
            }
            measured=true;
        }
        // Re-aim voices that have not started yet. Game time can fall behind the audio clock when frames
        // hitch (always under the bench's fixed-step clock), so the peak's DSP time is predicted afresh each frame.
        if(scheduledPeak>=0){
            double reactorAt=dspNow+(scheduledPeak-now),relayAt=reactorAt+Period/2;
            if(pendingReactor&&scheduledDsp-dspNow>Guard){pendingReactor.SetScheduledStartTime(reactorAt);scheduledDsp=reactorAt;longestFrame=0;}
            else pendingReactor=null;
            if(pendingRelay&&scheduledRelay-dspNow>Guard){
                pendingRelay.SetScheduledStartTime(relayAt);
                if(pendingBoom)pendingBoom.SetScheduledStartTime(relayAt);
                scheduledRelay=relayAt;
            }else{pendingRelay=null;pendingBoom=null;}
        }
        if(!measured)longestFrame=Mathf.Max(longestFrame,Time.unscaledDeltaTime);
        if(peak>scheduledPeak+1e-6&&peak-now<Lookahead){
            double dsp=dspNow+(peak-now);longestFrame=0;
            reactor[flip].PlayScheduled(dsp);
            relay[flip].PlayScheduled(dsp+Period/2);
            pendingReactor=reactor[flip];pendingRelay=relay[flip];pendingBoom=null;
            long index=(long)Math.Round(peak/Period);
            if(boomPending||(response>.95f&&index%4==0)){boom.PlayScheduled(dsp+Period/2);pendingBoom=boom;boomPending=false;Booms++;}
            flip^=1;scheduledPeak=peak;scheduledDsp=dsp;scheduledRelay=dsp+Period/2;measured=false;Pulses++;
        }
    }
}

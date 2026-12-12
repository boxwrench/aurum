using System;
using UnityEngine;

// BX-77's Hex-Lock reactor and the relay answering it, on the beat the relay glow shows.
// RelaySignal brightens with cos(2.5 t), so its peaks fall every 2π/2.5 s of game time. Each pulse is
// scheduled on the audio clock just before its peak; the relay's answer lands half a period later.
public sealed class RelayVoice : MonoBehaviour {
    public Transform hero;
    public double LastPeakError,MaxPeakError; // seconds between a scheduled pulse and the DSP time of its visual peak
    public int Pulses,Booms;
    public float RelayGain=.08f,TerminalPeak;
    const double Rate=2.5,Lookahead=.3;
    static readonly double Period=2*Math.PI/Rate;
    static readonly Vector3 HexLock=new Vector3(0,2.8f,28.62f),Terminal=new Vector3(0,1.2f,26.2f);
    readonly AudioSource[] reactor=new AudioSource[2],relay=new AudioSource[2];
    AudioSource boom,terminal;
    RelaySignal signal;
    int flip;
    double scheduledPeak=-1,scheduledDsp;
    bool measured,awake,boomPending;
    double offset=double.NegativeInfinity,offsetAt;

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
        return s;
    }
    void Start(){
        var place=new GameObject("Relay voice").transform;
        for(int i=0;i<2;i++){
            reactor[i]=Source("Reactor "+i,"reactor",hero,hero.position+Vector3.up*1.4f,.3f,2,30);
            reactor[i].volume=.6f;
            relay[i]=Source("Relay "+i,"relay_body",place,HexLock,.85f,4,60);
        }
        boom=Source("Relay boom","relay_boom",place,HexLock,.85f,5,80);
        terminal=Source("Terminal","terminal",place,Terminal,1,1,10);
        terminal.loop=true;terminal.volume=0;terminal.Play();
    }
    void Update(){
        if(!signal)signal=FindFirstObjectByType<RelaySignal>();
        float response=signal?signal.Response:0;
        float dt=Time.deltaTime;
        RelayGain+=(.08f+.92f*response-RelayGain)*(1-Mathf.Exp(-dt/.5f));
        foreach(var s in relay)s.volume=RelayGain;
        // The relay wakes once as BX-77 approaches; it can wake again after he has left it at rest.
        if(!awake&&response>.05f){awake=true;boomPending=true;}
        if(awake&&response<.01f)awake=false;
        float termTarget=response>.9f?.8f:0;
        terminal.volume=Mathf.MoveTowards(terminal.volume,termTarget,dt*.8f/1.5f);
        TerminalPeak=Mathf.Max(TerminalPeak,terminal.volume);

        double dspNow=DspNow();
        double now=Time.timeAsDouble,peak=Math.Ceiling(now/Period)*Period;
        if(scheduledPeak>=0&&!measured&&now>=scheduledPeak){
            // The DSP time this frame stands for, minus how far past the peak the frame is.
            LastPeakError=Math.Abs(scheduledDsp-(dspNow-(now-scheduledPeak)));
            if(Pulses>1)MaxPeakError=Math.Max(MaxPeakError,LastPeakError);
            measured=true;
        }
        if(peak>scheduledPeak+1e-6&&peak-now<Lookahead){
            double dsp=dspNow+(peak-now);
            reactor[flip].PlayScheduled(dsp);
            relay[flip].PlayScheduled(dsp+Period/2);
            long index=(long)Math.Round(peak/Period);
            if(boomPending||(response>.95f&&index%4==0)){boom.PlayScheduled(dsp+Period/2);boomPending=false;Booms++;}
            flip^=1;scheduledPeak=peak;scheduledDsp=dsp;measured=false;Pulses++;
        }
    }
}

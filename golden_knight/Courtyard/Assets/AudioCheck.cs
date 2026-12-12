using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Automated listening. With -aurumRelay it rides along the relay route without driving it, judging the
// stretch from the hero's position, and reports when FoundryBench finishes. Without -aurumRelay it watches
// BX-77 stand at spawn for three seconds, then reports and quits.
public sealed class AudioCheck : MonoBehaviour {
    public Transform hero;
    int failures;
    bool reported;
    readonly List<string> lines=new List<string>();
    // route stretches, judged from the hero's z
    bool leftSpawn,reachedDais,returned;
    float spawnGain=-1,daisGain,endGain;
    // story beats as RelaySignal shows them, to compare with what was voiced
    RelaySignal signal;
    int lastRecords,recordEvents;
    float linkedSeen=-1;
    int readsAtLink=-1,opensBeforeLink;
    RelayVoice voice;
    Footfalls feet;
    float leftSpawnAt=-1,thresholdAt=-1;

    void Check(string name,bool result){
        lines.Add($"ASSERT {name} {result} at {(hero?hero.position:Vector3.zero)}");
        if(!result)failures++;
    }
    void OnEnable(){Application.logMessageReceived+=Watch;}
    void OnDisable(){Application.logMessageReceived-=Watch;}
    void Start(){
        // Render at a steady 30 fps so the bench's fixed-step game time keeps pace with the audio clock.
        if(!Application.isBatchMode)QualitySettings.vSyncCount=0; // no swap chain in batch mode; setting it crashes
        Application.targetFrameRate=30;
        if(!FoundryBench.Testing)StartCoroutine(Idle());
    }
    IEnumerator Idle(){
        yield return new WaitForSeconds(1);
        feet=FindFirstObjectByType<Footfalls>();
        int before=feet?feet.Steps:-1;
        yield return new WaitForSeconds(2);
        Check("footfalls present",feet);
        Check("idle silent",feet&&feet.Steps==before);
        Report();
        RouteCheck.Finish(failures==0?0:2);
    }
    void Update(){
        if(!hero)return;
        if(!voice)voice=FindFirstObjectByType<RelayVoice>();
        float z=hero.position.z;
        if(!leftSpawn&&Mathf.Abs(z-8)<.05f&&voice)spawnGain=voice.RelayGain;
        if(!feet)feet=FindFirstObjectByType<Footfalls>();
        if(!leftSpawn&&z>8.3f&&spawnGain>=0){leftSpawn=true;leftSpawnAt=Time.time;}
        if(leftSpawn&&thresholdAt<0&&z>19.6f)thresholdAt=Time.time;
        if(z>25.3f){reachedDais=true;if(voice)daisGain=Mathf.Max(daisGain,voice.RelayGain);}
        if(reachedDais&&z<11)returned=true;
        if(voice)endGain=voice.RelayGain;
        if(!signal)signal=FindFirstObjectByType<RelaySignal>();
        if(signal&&voice){
            if(signal.Records!=lastRecords){recordEvents+=System.Convert.ToString(signal.Records&~lastRecords,2).Replace("0","").Length;lastRecords=signal.Records;}
            if(!signal.Linked)opensBeforeLink=voice.OpenSounds;
            if(signal.Linked&&linkedSeen<0){linkedSeen=Time.time;readsAtLink=voice.ReadSounds;}
        }
    }
    void Watch(string message,string stack,LogType type){
        if(reported||!message.StartsWith("FOUNDRY_FAILURES"))return;
        reported=true;
        Check("reactor pulses scheduled",voice&&voice.Pulses>=5);
        Check("reactor on beat",voice&&voice.Pulses>=5&&voice.MaxPeakError<.010);
        Check("relay faint at spawn",spawnGain>.02f&&spawnGain<.15f);
        Check("relay full at dais",reachedDais&&daisGain>.9f);
        bool linked=signal&&signal.Linked;
        // Before the path opens the relay falls back to a whisper outside; after, the open link stays faintly audible.
        Check("relay recedes after return",returned&&endGain>.02f&&endGain<(linked?.3f:.15f));
        Check("open link heard outside",!linked||endGain>=.15f);
        Check("each record voiced once",voice&&recordEvents==2&&voice.ReadSounds==2&&readsAtLink==2);
        Check("lock silent until open",voice&&opensBeforeLink==0);
        Check("opening voiced once",voice&&linked&&voice.OpenSounds==1&&Mathf.Abs(voice.OpenedAt-linkedSeen)<=.05f);
        Check("reply on cue",voice&&voice.ReplySounds==1&&Mathf.Abs(voice.RepliedAt-voice.OpenedAt-5.5f)<=.05f);
        CheckSteps();
        if(voice)lines.Add($"RELAYVOICE pulses={voice.Pulses} maxPeakError={voice.MaxPeakError*1000:F2}ms booms={voice.Booms} terminalPeak={voice.TerminalPeak:F2} reads={voice.ReadSounds}/{recordEvents} opens={voice.OpenSounds} replyDelay={voice.RepliedAt-voice.OpenedAt:F2}s endGain={endGain:F2}");
        Report();
    }
    void Report(){
        foreach(var l in lines)Debug.Log(l);
        lines.Clear();
        Debug.Log("AUDIO_FAILURES "+failures);
    }
    // Footsteps on the walk from spawn to the hall threshold, then the turn before the return.
    void CheckSteps(){
        Check("footfalls present",feet);
        if(!feet)return;
        var walk=new List<int>();
        for(int i=0;i<feet.Steps;i++)
            if(feet.StepTimes[i]>=leftSpawnAt&&feet.StepTimes[i]<=thresholdAt&&feet.StepSpeeds[i]>.5f)walk.Add(i);
        int alternate=0,pairs=0;float shortest=99,longest=0;
        for(int k=1;k<walk.Count;k++){
            if(walk[k]!=walk[k-1]+1)continue;
            pairs++;
            if(feet.StepSides[walk[k]]!=feet.StepSides[walk[k-1]])alternate++;
            float gap=feet.StepTimes[walk[k]]-feet.StepTimes[walk[k-1]];
            shortest=Mathf.Min(shortest,gap);longest=Mathf.Max(longest,gap);
        }
        Check("steps while walking",walk.Count>=6);
        Check("step interval",pairs>0&&shortest>=.3f&&longest<=1.3f);
        Check("feet alternate",pairs>0&&alternate>=.8f*pairs);
        Check("turn steps",feet.TurnSteps>=1);
        lines.Add($"FOOTFALLS steps={feet.Steps} walking={walk.Count} interval={shortest:F2}-{longest:F2}s alternate={alternate}/{pairs} turn={feet.TurnSteps}");
    }
}

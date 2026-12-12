using System.Collections.Generic;
using UnityEngine;

// Automated listening for the relay route (-aurumRelay -aurumAudio). It never drives the route;
// it watches the hero's position to know which stretch it is on, then reports when FoundryBench finishes.
public sealed class AudioCheck : MonoBehaviour {
    public Transform hero;
    int failures;
    bool reported;
    readonly List<string> lines=new List<string>();
    // route stretches, judged from the hero's z
    bool leftSpawn,reachedDais,returned;
    float spawnGain=-1,daisGain,endGain;
    RelayVoice voice;

    void Check(string name,bool result){
        lines.Add($"ASSERT {name} {result} at {(hero?hero.position:Vector3.zero)}");
        if(!result)failures++;
    }
    void OnEnable(){Application.logMessageReceived+=Watch;}
    void OnDisable(){Application.logMessageReceived-=Watch;}
    void Start(){
        // Render at a steady 30 fps so the bench's fixed-step game time keeps pace with the audio clock.
        QualitySettings.vSyncCount=0;Application.targetFrameRate=30;
    }
    void Update(){
        if(!hero)return;
        if(!voice)voice=FindFirstObjectByType<RelayVoice>();
        float z=hero.position.z;
        if(!leftSpawn&&Mathf.Abs(z-8)<.05f&&voice)spawnGain=voice.RelayGain;
        if(!leftSpawn&&z>8.3f&&spawnGain>=0)leftSpawn=true;
        if(z>25.3f){reachedDais=true;if(voice)daisGain=Mathf.Max(daisGain,voice.RelayGain);}
        if(reachedDais&&z<11)returned=true;
        if(voice)endGain=voice.RelayGain;
    }
    void Watch(string message,string stack,LogType type){
        if(reported||!message.StartsWith("FOUNDRY_FAILURES"))return;
        reported=true;
        Check("reactor pulses scheduled",voice&&voice.Pulses>=5);
        Check("reactor on beat",voice&&voice.Pulses>=5&&voice.MaxPeakError<.010);
        Check("relay faint at spawn",spawnGain>.02f&&spawnGain<.15f);
        Check("relay full at dais",reachedDais&&daisGain>.9f);
        Check("relay quiet after return",returned&&endGain>.02f&&endGain<.15f);
        if(voice)lines.Add($"RELAYVOICE pulses={voice.Pulses} maxPeakError={voice.MaxPeakError*1000:F2}ms booms={voice.Booms} terminalPeak={voice.TerminalPeak:F2}");
        foreach(var l in lines)Debug.Log(l);
        Debug.Log("AUDIO_FAILURES "+failures);
    }
}

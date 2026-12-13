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
    // the listener's mix, the clocks and the shelter blend
    public const string Recording="/tmp/aurum-audio-route.wav";
    AudioRecorder recorder;
    Soundscape scape;
    double dspStart,gameStart;
    float spawnShelter=-1,hallShelter=-1;
    readonly System.Text.StringBuilder marks=new System.Text.StringBuilder();
    void Mark(string name){if(recorder)marks.Append(System.FormattableString.Invariant($"\"{name}\":{recorder.Seconds:F3},"));}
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
        // OnAudioFilterRead on an object that also holds an AudioSource filters that source, not the listener,
        // so isolate the test listener on a child without sources.
        var ears=FindFirstObjectByType<AudioListener>();
        var child=new GameObject("Test ears");child.transform.SetParent(ears.transform,false);
        ears.enabled=false;
        child.AddComponent<AudioListener>();
        recorder=child.AddComponent<AudioRecorder>();
        scape=FindFirstObjectByType<Soundscape>();
        dspStart=AudioSettings.dspTime;gameStart=Time.timeAsDouble;
        SelfTest();
        if(!FoundryBench.Testing)StartCoroutine(Idle());
    }
    // Decision logic that needs no scene: restored progress must stay silent.
    void SelfTest(){
        var latch=new CueLatch();
        Check("cue latch adopts restore",latch.Observe(3,true)==(0,false)&&latch.Observe(3,true)==(0,false));
        latch=new CueLatch();
        Check("cue latch partial restore",latch.Observe(1,false)==(0,false)&&latch.Observe(3,false)==(2,false)
            &&latch.Observe(3,true)==(0,true)&&latch.Observe(3,true)==(0,false));
        bool tapLatch,holdLatch,keepLatch;
        Check("scan input tap toggles",ScanInput.Next(false,true,false,.1f,out _)&&ScanInput.Next(false,false,true,.2f,out tapLatch)&&tapLatch);
        Check("scan input hold is momentary",ScanInput.Next(false,true,false,.5f,out _)&&!ScanInput.Next(false,false,true,.5f,out holdLatch)&&!holdLatch);
        Check("scan input hold while latched",ScanInput.Next(true,true,false,.5f,out _)&&ScanInput.Next(true,false,true,.5f,out keepLatch)&&keepLatch);
        Check("poll waits for opening film",Poll.Quiet(1.4f,true,.1f)==0&&Poll.Quiet(1.4f,false,.2f)>=1.5f);
        var press=new ScanInput.State();
        ScanInput.Step(ref press,true,true,false,1.0f);
        bool afterHitch=ScanInput.Step(ref press,false,false,true,1.3f);
        Check("scan tap after a hitch toggles",afterHitch&&press.Latched);
        Check("poll skipped with progress",!Poll.ShouldPoll(1,false)&&!Poll.ShouldPoll(0,true)&&Poll.ShouldPoll(0,false));
        Check("line waits out a film",!LineVoice.Ready(true,0,3)&&LineVoice.Ready(false,0,3)&&!LineVoice.Ready(false,0,LineVoice.Stale+.1f));
        Check("film fades a long line, not a closing word",LineVoice.Interrupt(true,true,2)&&!LineVoice.Interrupt(true,true,.2f)&&!LineVoice.Interrupt(false,true,2));
        Check("every message line has a clip",LineVoice.Lines>=7&&LineVoice.Clip("The seal is in the hilt. I can hear the line.")=="hilt"&&LineVoice.Clip("Stow with E and let the turn finish.")==null);
    }
    // Sources the runtime owner creates (SovereignLift's latch on the hero and winch on the counterweight).
    // They join a bus when the runtime calls AudioLevels.Tag; see docs/diagnostic-vision.md. A new untagged source fails.
    static readonly string[] RuntimeSources={"Aurum","Counterweight"};
    // A bus at zero silences exactly its own sources, loops and one-shots alike, and tests never save levels.
    IEnumerator LevelTest(){
        yield return new WaitForSeconds(1);
        int saved=PlayerPrefs.GetInt("Aurum.Level.Signal",-1);
        var all=FindObjectsByType<LeveledSource>(FindObjectsSortMode.None);
        // Volumes are applied in LateUpdate; compare after it has run.
        AudioLevels.Set(Bus.Signal,0);
        yield return null;yield return new WaitForEndOfFrame();
        bool signalSilent=true,signalCount=false;float world=0;
        foreach(var l in all){
            if(!l)continue;
            var src=l.GetComponent<AudioSource>();
            if(l.bus==Bus.Signal){signalCount=true;signalSilent&=src.volume==0;}
            if(l.bus==Bus.World)world+=src.volume;
        }
        AudioLevels.Set(Bus.Signal,1);
        yield return null;yield return new WaitForEndOfFrame();
        bool restored=true;
        foreach(var l in all)if(l&&l.bus==Bus.Signal)restored&=Mathf.Approximately(l.GetComponent<AudioSource>().volume,l.Base);
        Check("levels silence bus",signalCount&&signalSilent&&world>0&&restored);
        if(!(signalCount&&signalSilent&&world>0&&restored))lines.Add($"LEVELS signal={signalCount} silent={signalSilent} world={world:F2} restored={restored}");
        Check("levels not persisted in tests",PlayerPrefs.GetInt("Aurum.Level.Signal",-1)==saved);
        var untagged=new List<string>();
        foreach(var src in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            if(!src.GetComponent<LeveledSource>()&&src.name!="Test ears"&&src.gameObject!=Camera.main.gameObject&&System.Array.IndexOf(RuntimeSources,src.name)<0)untagged.Add(src.name);
        Check("every source has a bus",untagged.Count==0);
        if(untagged.Count>0)lines.Add("UNTAGGED "+string.Join(", ",untagged));
    }
    IEnumerator Idle(){
        yield return new WaitForSeconds(1);
        feet=FindFirstObjectByType<Footfalls>();
        int before=feet?feet.Steps:-1;
        yield return new WaitForSeconds(2);
        Check("footfalls present",feet);
        Check("idle silent",feet&&feet.Steps==before);
        // The roll call: six pings and their listening windows, starting about 1.5 s in.
        yield return new WaitForSeconds(4.5f);
        var poll=FindFirstObjectByType<Poll>();
        Check("poll plays once",poll&&poll.Started&&poll.Done&&poll.Pings==6&&poll.StartedAt<5
            &&Mathf.Abs(poll.DoneAt-poll.StartedAt-6*(.18f+.55f))<.1f);
        if(poll)lines.Add($"POLL pings={poll.Pings} started={poll.StartedAt:F2}s done={poll.DoneAt:F2}s");
        Report();
        RouteCheck.Finish(failures==0?0:2);
    }
    void Update(){
        if(!hero)return;
        if(!voice)voice=FindFirstObjectByType<RelayVoice>();
        float z=hero.position.z;
        if(!leftSpawn&&Mathf.Abs(z-8)<.35f&&voice)spawnGain=voice.RelayGain;
        if(!feet)feet=FindFirstObjectByType<Footfalls>();
        if(!leftSpawn&&Mathf.Abs(z-8)<.35f&&scape)spawnShelter=scape.ShelterWeight;
        if(!leftSpawn&&z>8.3f&&spawnGain>=0){leftSpawn=true;leftSpawnAt=Time.time;Mark("leftSpawn");}
        if(leftSpawn&&thresholdAt<0&&z>19.6f){thresholdAt=Time.time;Mark("threshold");StartCoroutine(ScanAt(0));}
        if(z>24&&scape)hallShelter=Mathf.Max(hallShelter,scape.ShelterWeight);
        if(z>25.3f){reachedDais=true;if(voice)daisGain=Mathf.Max(daisGain,voice.RelayGain);}
        if(reachedDais&&z<11)returned=true;
        if(voice)endGain=voice.RelayGain;
        if(!signal)signal=FindFirstObjectByType<RelaySignal>();
        if(signal&&voice){
            if(signal.Records!=lastRecords&&recordEvents<2)StartCoroutine(ScanAt(recordEvents+1));
            if(signal.Records!=lastRecords){recordEvents+=System.Convert.ToString(signal.Records&~lastRecords,2).Replace("0","").Length;lastRecords=signal.Records;}
            if(!signal.Linked)opensBeforeLink=voice.OpenSounds;
            if(signal.Linked&&linkedSeen<0){linkedSeen=Time.time;readsAtLink=voice.ReadSounds;Mark("linked");StartCoroutine(LevelTest());}
        }
    }
    void Watch(string message,string stack,LogType type){
        if(reported||!message.StartsWith("FOUNDRY_FAILURES"))return;
        reported=true;
        Check("reactor pulses scheduled",voice&&voice.Pulses>=5);
        // Typical pulses land within 5 ms of the glow's peak, and every pulse with steady frames after its last
        // re-aim within 10 ms. A long frame just before a peak (the bench's captures and window resize) can't be corrected,
        // because a voice that has started cannot be re-aimed; those pulses are counted, not judged.
        double median=1,steadyMax=1;int steady=0;
        if(voice&&voice.PeakErrors.Count>0){var e=new List<double>(voice.PeakErrors);e.Sort();median=e[e.Count/2];}
        if(voice&&voice.SteadyErrors.Count>0){steady=voice.SteadyErrors.Count;steadyMax=0;foreach(var e in voice.SteadyErrors)steadyMax=System.Math.Max(steadyMax,e);}
        Check("reactor on beat",voice&&voice.Pulses>=5&&median<.005&&steady>=.6f*voice.PeakErrors.Count&&steadyMax<.010);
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
        // The route reads both records, imprints the hilt and connects; Earth answers. Hints have no clips.
        var said=LineVoice.Spoken;
        bool once(string n)=>said.FindAll(x=>x==n).Count==1;
        Check("story lines voiced once",once("west")&&once("east")&&once("hilt")&&once("open_line")&&once("earth")&&once("fault")&&once("repair")&&said.Count==7);
        lines.Add("LINEVOICE "+string.Join(",",said));
        CheckSteps();
        CheckNeglect();
        CheckScanSounds();
        CheckFarSilence();
        CheckScanScreen();
        CheckMix();
        if(voice)lines.Add($"RELAYVOICE pulses={voice.Pulses} maxPeakError={voice.MaxPeakError*1000:F2}ms medianPeakError={median*1000:F2}ms steadyMax={steadyMax*1000:F2}ms steady={steady}/{(voice?voice.PeakErrors.Count:0)} booms={voice.Booms} terminalPeak={voice.TerminalPeak:F2} reads={voice.ReadSounds}/{recordEvents} opens={voice.OpenSounds} replyDelay={voice.RepliedAt-voice.OpenedAt:F2}s endGain={endGain:F2}");
        Report();
    }
    void Report(){
        foreach(var l in lines)Debug.Log(l);
        lines.Clear();
        Debug.Log("AUDIO_FAILURES "+failures);
    }
    // The audio device ran, the game and audio clocks kept pace, nothing clipped, the rain changed under the arch.
    void CheckMix(){
        double dsp=AudioSettings.dspTime-dspStart,game=Time.timeAsDouble-gameStart;
        Check("audio device live",AudioSettings.outputSampleRate>0&&recorder&&recorder.Callbacks>0);
        Check("clocks agree",game>1&&System.Math.Abs(dsp/game-1)<.05);
        Check("listener below full scale",recorder&&recorder.Callbacks>0&&recorder.Peak<.999f);
        float quietest=recorder?recorder.QuietestSecondDb(1):-180;
        Check("mix never silent",quietest>-60);
        Check("zone open at spawn",spawnShelter>=0&&spawnShelter<.05f);
        Check("zone sheltered in hall",hallShelter>.95f);
        Mark("end");
        bool written=recorder&&recorder.Write(Recording);
        if(written)System.IO.File.WriteAllText(System.IO.Path.ChangeExtension(Recording,".json"),"{"+marks.ToString().TrimEnd(',')+"}");
        Check("route recorded",written);
        lines.Add($"MIX rate={AudioSettings.outputSampleRate} callbacks={(recorder?recorder.Callbacks:0)} peak={(recorder?recorder.Peak:0):F3} dsp/game={dsp/System.Math.Max(game,1e-6):F3} seconds={(recorder?recorder.Seconds:0):F1} shelter={spawnShelter:F2}/{hallShelter:F2} quietestSecond={quietest:F1}dB");
    }
    // Diagnostic vision at three points: no records, one, then both read while the scan stays up.
    DiagnosticScan scan;
    IEnumerator ScanAt(int records){
        if(!scan)scan=FindFirstObjectByType<DiagnosticScan>();
        if(!scan){Check("diagnostic scan present",false);yield break;}
        if(records<2)scan.Set(true);
        yield return null;yield return new WaitForEndOfFrame();
        if(records==0)Check("scan shows two breaks",scan.Visible&&scan.Breaks==2&&scan.LiveFeeds==0);
        if(records==1)Check("scan shows one break",scan.Visible&&scan.Breaks==1&&scan.LiveFeeds==1);
        if(records==2)Check("scan updates while visible",scan.Visible&&scan.Breaks==0&&scan.LiveFeeds==2);
        for(int i=0;i<6;i++)yield return null; // let the screen treatment fade in
        yield return new WaitForEndOfFrame();
        RouteCheck.Capture(null,$"/tmp/aurum-scan-{records}.png");
        if(records==2){
            bool saved=DiagnosticScan.ReducedMotion;
            DiagnosticScan.ReducedMotion=true;
            yield return null;yield return new WaitForEndOfFrame();
            Check("reduced motion stills chevrons",scan.ChevronMotion==0);
            DiagnosticScan.ReducedMotion=saved;
        }
        if(records==1)yield break; // stays up through the second read
        for(int i=0;i<15;i++)yield return null;
        scan.Set(false);
    }
    // Far sounds must reach silence: Logarithmic rolloff holds its last level beyond maxDistance, which would
    // carry the courtyard's motor and crackles down to the archive 256 m below.
    void CheckFarSilence(){
        var far=new List<AudioSource>();
        var neglect=FindFirstObjectByType<Neglect>();if(neglect)far.AddRange(neglect.Emitters);
        if(!scan)scan=FindFirstObjectByType<DiagnosticScan>();if(scan)far.AddRange(scan.Emitters);
        bool ok=far.Count>=6;
        foreach(var s in far)ok&=s&&s.rolloffMode==AudioRolloffMode.Custom&&s.GetCustomCurve(AudioSourceCurveType.CustomRolloff).Evaluate(1)<.001f;
        Check("far sounds fall silent",ok);
    }
    // The screen treatment at 16:9: centre untouched, sides tinted more than top (radius in short-side units).
    void CheckScanScreen(){
        var m=new Material(Shader.Find("Hidden/Aurum/DiagnosticScreen"));m.SetFloat("_Amount",1);
        var src=RenderTexture.GetTemporary(320,180,0,RenderTextureFormat.ARGB32);
        var dst=RenderTexture.GetTemporary(320,180,0,RenderTextureFormat.ARGB32);
        Graphics.Blit(Texture2D.grayTexture,src);Graphics.Blit(src,dst,m);
        var was=RenderTexture.active;RenderTexture.active=dst;
        var t=new Texture2D(320,180,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,320,180),0,0);t.Apply();
        RenderTexture.active=was;RenderTexture.ReleaseTemporary(src);RenderTexture.ReleaseTemporary(dst);
        Color centre=t.GetPixel(160,90),side=t.GetPixel(256,90),top=t.GetPixel(160,144);
        float Ratio(Color c)=>c.g/Mathf.Max(c.r,.004f);
        Check("scan screen clears centre and tints sides",Mathf.Abs(centre.g-centre.r)<.02f&&Ratio(side)>Ratio(top)+.5f);
        lines.Add(System.FormattableString.Invariant($"SCANSCREEN centre={centre.r:F2},{centre.g:F2} side={Ratio(side):F2} top={Ratio(top):F2}"));
        Destroy(t);Destroy(m);
    }
    void CheckScanSounds(){
        if(!scan)scan=FindFirstObjectByType<DiagnosticScan>();
        Check("scan sounds once per toggle",scan&&scan.OnSounds==2&&scan.OffSounds==2);
        if(scan)lines.Add($"SCAN on={scan.OnSounds} off={scan.OffSounds} breaks={scan.Breaks} live={scan.LiveFeeds}");
    }
    // The failing lamp and the stalled motor in the courtyard.
    void CheckNeglect(){
        var n=FindFirstObjectByType<Neglect>();
        Check("failing lamp found",n&&n.Lamp&&Vector3.Distance(n.Lamp.transform.position,new Vector3(-6,2.26f,-7.43f))<.6f);
        Check("lamp crackles match dips",n&&n.Dips>0&&n.Crackles==n.Dips);
        Check("motor stalls",n&&n.Stalls>=1);
        if(n)lines.Add($"NEGLECT dips={n.Dips} crackles={n.Crackles} stalls={n.Stalls}");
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
        if(pairs>0)marks.Append(System.FormattableString.Invariant($"\"stepInterval\":{(shortest+longest)/2:F3},"));
        lines.Add($"FOOTFALLS steps={feet.Steps} walking={walk.Count} interval={shortest:F2}-{longest:F2}s alternate={alternate}/{pairs} turn={feet.TurnSteps}");
    }
}

using System;
using System.Collections;
using System.Linq;
using UnityEngine;

// Fixed views on a real graphics device, with a synchronized pixel read per frame.
// Results include the readback cost and never include window presentation.
public class FoundryBench : MonoBehaviour {
    public static readonly bool Active=Array.IndexOf(Environment.GetCommandLineArgs(),"-aurumBench")>=0;
    public static readonly bool Traverse=Array.IndexOf(Environment.GetCommandLineArgs(),"-aurumTraverse")>=0;
    public static readonly bool Review=Array.IndexOf(Environment.GetCommandLineArgs(),"-aurumReview")>=0;
    public static readonly bool Pace=Array.IndexOf(Environment.GetCommandLineArgs(),"-aurumPace")>=0;
    public static readonly bool Column=Array.IndexOf(Environment.GetCommandLineArgs(),"-aurumColumn")>=0;
    public static readonly bool March=Array.IndexOf(Environment.GetCommandLineArgs(),"-aurumMarch")>=0;
    public static readonly bool Relay=Array.IndexOf(Environment.GetCommandLineArgs(),"-aurumRelay")>=0;
    public static readonly bool Vault=Array.IndexOf(Environment.GetCommandLineArgs(),"-aurumVault")>=0;
    public static readonly bool Descent=Array.IndexOf(Environment.GetCommandLineArgs(),"-aurumDescent")>=0;
    public static bool Testing=>Descent||Vault||Relay||March||Column||Pace||Active||Traverse||Review;
    public Vector3 input;
    public float yaw,pitch=7;
    public bool use,skip;
    public bool fast=true;
    RenderTexture target;
    Camera cam;
    CharacterController motor;
    int failures;
    void Check(string name,bool result){
        Debug.Log($"ASSERT {name} {result} at {transform.position}");
        if(!result)failures++;
    }
    void Teleport(float x,float z,float facing){
        motor.enabled=false;
        transform.SetPositionAndRotation(new Vector3(x,.02f,z),Quaternion.Euler(0,facing,0));
        motor.enabled=true;
        yaw=facing;
        Physics.SyncTransforms();
    }
    IEnumerator Move(Vector3 value,int frames){
        input=value;
        for(int i=0;i<frames;i++)yield return null;
        input=Vector3.zero;
        for(int i=0;i<12;i++)yield return null;
    }
    IEnumerator Exercise(){
        yield return Move(Vector3.forward,310);
        Check("arrive at arch",transform.position.z>9&&transform.position.z<13);
        yield return Move(Vector3.back,342);
        Check("return from arch",transform.position.z< -9);
        Teleport(3.55f,-3,0);
        yield return Move(Vector3.forward,70);
        Check("column blocks",Mathf.Abs(transform.position.z+1.46f)<.12f);
        yield return Move(Vector3.left,48);
        yield return Move(Vector3.forward,80);
        Check("round column",transform.position.z>1);
        Teleport(6,-3,90);
        yield return Move(Vector3.forward,50);
        Check("pipe barrier",transform.position.x>7&&transform.position.x<7.34f);
        Teleport(0,-12,180);
        yield return Move(Vector3.forward,70);
        Check("outer wall",transform.position.z< -13&&transform.position.z> -14.5f);
        foreach(var position in new[]{new Vector3(6.8f,0,-3),new Vector3(1.45f,0,0),new Vector3(0,0,-13.5f),
                new Vector3(-.94f,0,13.5f),new Vector3(.94f,0,13.5f)}){
            Teleport(position.x,position.z,0);
            float min=4,max=0;int blocked=0;
            float lastReach=0,maxExtension=0;
            for(int i=0;i<72;i++){
                yaw=i*5;yield return null;yield return null;
                var pivot=transform.position+Vector3.up*1.28f;
                float distance=Vector3.Distance(cam.transform.position,pivot);
                if(i>0)maxExtension=Mathf.Max(maxExtension,distance-lastReach);
                lastReach=distance;
                min=Mathf.Min(min,distance);max=Mathf.Max(max,distance);
                if(Physics.Linecast(pivot,cam.transform.position,1<<8))blocked++;
            }
            Check($"camera release max={maxExtension:F3}",maxExtension<=.405f);
            Check($"orbit near {position} min={min:F2} max={max:F2}",blocked==0&&min<2&&max>3);
        }
        Teleport(0,-5,0);
        var prop=GetComponentsInChildren<Transform>().First(t=>t.name=="Prop");
        yield return Move(Vector3.zero,3);
        var held=prop.position;
        use=true;yield return null;use=false;
        yield return Move(Vector3.forward,75);
        Check("held pose",Vector3.Distance(prop.position,held)>.2f&&transform.position.z< -4.98f);
        use=true;yield return null;use=false;
        yield return Move(Vector3.zero,75);
        Check("pose restored",Vector3.Distance(prop.position,held)<.02f);
        yield return Move(Vector3.forward,36);
        Check("resume",transform.position.z> -3.5f);
        fast=false;
        Teleport(0,-8,0);
        yield return Move(Vector3.forward,90);
        Check("march distance",Mathf.Abs(transform.position.z+5.42f)<.1f);
        yield return Move(Vector3.right,50);
        Check("quarter turn",Vector3.Dot(transform.forward,Vector3.right)>.99f);
    }
    static readonly WaitForEndOfFrame End=new WaitForEndOfFrame();
    IEnumerator Profile(){
        if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null){Check("graphics device",false);yield break;}
        if(!Application.isBatchMode)QualitySettings.vSyncCount=0;
        target=new RenderTexture(2560,1440,24,RenderTextureFormat.ARGB32){antiAliasing=2};
        cam.targetTexture=target;
        var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
        var weather=cam.GetComponent<Storm>();
        Debug.Log($"BENCH_DEVICE {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceVersion} {target.width}x{target.height}");
        int station=0;
        foreach(float z in new[]{-10f,0f,8f}){
            Teleport(0,z,0);
            foreach(string mode in new[]{"full","noReflection","noRain","noSteam"}){
                weather.BenchmarkMode(mode);
                var samples=new double[120];
                double previous=0;
                for(int i=-24;i<samples.Length;i++){
                    yield return End;
                    if(Application.isBatchMode)cam.Render();
                    RenderTexture.active=target;
                    pixel.ReadPixels(new Rect(0,0,1,1),0,0,false);
                    RenderTexture.active=null;
                    double now=Time.realtimeSinceStartupAsDouble;
                    if(i>=0)samples[i]=(now-previous)*1000;
                    previous=now;
                }
                Array.Sort(samples);
                Debug.Log(FormattableString.Invariant($"BENCH_MS {station} {mode} {(.5*(samples[59]+samples[60])):F3} {samples[113]:F3}"));
                var preview=new Texture2D(16,16,TextureFormat.RGB24,false);
                RenderTexture.active=target;preview.ReadPixels(new Rect(1272,712,16,16),0,0);RenderTexture.active=null;
                var pixels=preview.GetPixels();
                Check("nonempty image",pixels.Any(c=>c!=pixels[0]));Destroy(preview);
                RouteCheck.Capture(target,"/tmp/foundry-"+station+"-"+mode+".png");
            }
            station++;
        }
        cam.targetTexture=null;target.Release();
    }
    IEnumerator ReviewDisplay(){
        var hero=GetComponent<Courtyard>();
        // Streaming Vorbis cannot use GetData. The offline asset check covers its loop seam.
        var clip=Resources.Load<AudioClip>("Audio/rain_open");
        var samples=new float[1024];
        float peak=0;
        for(int i=0;i<120&&peak<=.001f;i++){
            yield return null;
            var scape=cam.GetComponent<Soundscape>();
            var rain=scape?scape.OpenRain:null;
            if(!rain||!clip||rain.clip!=clip||!rain.isPlaying||!rain.loop||rain.volume<=0)continue;
            rain.GetOutputData(samples,0);
            foreach(float value in samples)peak=Mathf.Max(peak,Mathf.Abs(value));
        }
        Debug.Log($"RAIN_AUDIO rain_open peak={peak:F4}");
        Check("live open rain",peak<1&&peak>.001f);
        foreach(int width in new[]{960,720}){
            Screen.SetResolution(width,540,false);
            for(int i=0;i<8;i++)yield return End;
            Check("display "+width,Screen.width==width&&Screen.height==540);
            foreach(int angle in new[]{0,90,180,270}){
                hero.Hints=angle==0||angle==180;
                yaw=angle;
                for(int i=0;i<3;i++)yield return End;
                RouteCheck.Capture(null,$"/tmp/aurum-review-{width}-{angle}.png");
            }
        }
    }
    IEnumerator WalkTo(float x,float z){
        Vector3 target=new Vector3(x,0,z);
        for(int i=0;i<180;i++){
            Vector3 delta=Vector3.ProjectOnPlane(target-transform.position,Vector3.up);
            if(delta.magnitude<.38f)break;
            input=delta.normalized;
            yield return null;
        }
        input=Vector3.zero;
        for(int i=0;i<12;i++)yield return null;
        Check("waypoint "+target,Vector3.Distance(target,transform.position)<.55f);
    }
    IEnumerator RepairEast(RelaySignal signal){
        int records=signal.Records;
        bool walking=Descent||Relay;
        var scan=FindFirstObjectByType<DiagnosticScan>();
        signal.Read();
        Check("dead console refuses record",signal.Records==records&&!signal.Online);
        yield return null;
        if(Vault){
            Teleport(2.92f,18.55f,90);
            signal.Read();
            Check("untraced junction stays open",signal.East==RelaySignal.FeedState.Offline);
            Teleport(0,15,0);
            scan.Set(true);
            for(int i=0;i<12;i++)yield return End;
            Check("distant scan cannot diagnose",signal.East==RelaySignal.FeedState.Offline);
            Teleport(3,20.7f,0);
        }
        scan.Set(true);
        for(int i=0;i<12;i++)yield return End;
        Check("scan locates fault",signal.East==RelaySignal.FeedState.Traced);
        if(walking){
            yield return WalkTo(2.85f,18.55f);
            signal.Read();
            Check("junction needs seal",signal.East==RelaySignal.FeedState.Traced);
            yield return WalkTo(1.45f,20.7f);
            yield return WalkTo(1.45f,23.55f);
            yield return WalkTo(2.8f,24.12f);
        }else Teleport(2.8f,24.12f,0);
        signal.Read();
        Check("altar pickup",signal.HasKey&&!signal.Linked);
        signal.Read();
        if(walking){
            yield return WalkTo(1.45f,23.55f);
            yield return WalkTo(1.45f,20.7f);
            yield return WalkTo(2.92f,18.55f);
        }else Teleport(2.9f,18.55f,90);
        for(int i=0;i<32;i++)yield return End;
        bool capture=Vault&&Environment.GetEnvironmentVariable("AURUM_REPAIR")=="1";
        if(capture){
            yaw=41;pitch=16;
            for(int i=0;i<22;i++)yield return End;
            StudyFrame("repair-trace.png");
            scan.Set(false);
            for(int i=0;i<15;i++)yield return End;
        }
        signal.Read();
        Check("seal closes contact",signal.East==RelaySignal.FeedState.Closing);
        for(int i=0;i<88||(!signal.Online&&i<600);i++){
            if(i==24)signal.Read();
            yield return End;
            if(capture)StudyFrame($"repair-{i:D3}.png");
        }
        Check("power restored once without reading",signal.Online&&signal.Records==records&&signal.HasKey);
        signal.Read();
        Check("repeat preserves repair",signal.Online&&signal.Records==records);
        if(capture){
            scan.Set(true);
            for(int i=0;i<14;i++)yield return End;
            StudyFrame("repair-online.png");
        }
        if(!AudioBoot.Check)scan.Set(false);
        if(walking)yield return WalkTo(2.4f,20.7f);
        else Teleport(3,20.7f,0);
    }
    IEnumerator PresentKey(RelaySignal signal){
        var hero=GetComponent<Courtyard>();
        Check("repair preserves seal",signal.HasKey&&signal.Online&&!hero.DrawActive&&!signal.Linked);
        for(int i=0;i<34;i++)yield return null;
        signal.Read();
        Check("connection shot",hero.Connecting);
        if(Descent&&Array.IndexOf(Environment.GetCommandLineArgs(),"-skipKey")>=0){
            skip=true;
            yield return End;
            skip=false;
            Check("skip keeps link",signal.Linked&&!hero.Connecting);
        }
    }
    IEnumerator RelayRoute(){
        var signal=FindFirstObjectByType<RelaySignal>();
        bool westFirst=Array.IndexOf(Environment.GetCommandLineArgs(),"-westFirst")>=0;
        Debug.Log("RELAY_ORDER "+(westFirst?"west-east":"east-west"));
        Check("fresh scene",signal&&signal.Records==0&&!signal.Linked&&transform.position.z< -9);
        yield return Move(Vector3.forward,282);
        Check("spawn to approach",Mathf.Abs(transform.position.z-8)<.35f);
        for(int i=0;i<8;i++)yield return End;
        Check("dormant relay",signal&&signal.Response<.01f);
        if(!Application.isBatchMode)RouteCheck.Capture(null,"/tmp/aurum04-approach.png");
        yield return Move(Vector3.forward,185);
        Check("threshold crossed",transform.position.z>18&&Mathf.Abs(transform.position.y)<.09f);
        yield return End;
        if(!Application.isBatchMode)RouteCheck.Capture(null,"/tmp/aurum04-hall.png");
        signal.Read();
        Check("out of range",signal.Records==0);
        yield return Move(Vector3.forward,145);
        Check("relay active",signal&&signal.Response>.99f);
        Check("dais blocks",transform.position.z>25.3f&&transform.position.z<25.9f);
        yield return End;
        if(!Application.isBatchMode)RouteCheck.Capture(null,"/tmp/aurum04-core.png");
        signal.Read();
        Check("lock needs both records",!signal.Linked);
        yield return WalkTo(0,20.7f);
        int expected=0;
        foreach(int i in westFirst?new[]{0,1}:new[]{1,0}){
            yield return WalkTo(RelaySignal.Node(i).x*.8f,20.7f);
            if(i==1)yield return RepairEast(signal);
            signal.Read();
            expected|=1<<i;
            Check("record "+i,signal.Records==expected);
            yield return null;
            signal.Read();
            Check("repeat "+i,signal.Records==expected&&!signal.Linked);
            for(int j=0;j<45;j++)yield return End;
            if(!Application.isBatchMode)RouteCheck.Capture(null,"/tmp/aurum04-node"+i+".png");
            if(expected!=3){
                yield return WalkTo(0,20.7f);
                yield return WalkTo(0,25);
                signal.Read();
                Check("one record rejected",!signal.Linked&&signal.Records==expected);
                yield return WalkTo(0,20.7f);
            }
        }
        yield return WalkTo(0,20.7f);
        yield return WalkTo(0,25);
        yield return PresentKey(signal);
        Check("path open",signal.Linked);
        yield return null;
        signal.Read();
        Check("repeat activation",signal.Linked&&signal.Records==3);
        for(int i=0;i<75;i++)yield return End;
        if(!Application.isBatchMode)RouteCheck.Capture(null,"/tmp/aurum04-linked.png");
        for(int i=0;i<133;i++)yield return End;
        if(!Application.isBatchMode)RouteCheck.Capture(null,"/tmp/aurum04-answer.png");
        if(!Application.isBatchMode)Screen.SetResolution(720,540,false);
        for(int i=0;i<12;i++)yield return End;
        if(!Application.isBatchMode)RouteCheck.Capture(null,"/tmp/aurum04-compact.png");
        while(GetComponent<Courtyard>().Film.Playing)yield return null;
        yaw=180;
        yield return Move(Vector3.forward,213);
        Check("returned to Foundry",transform.position.z<14.9f&&transform.position.z>11);
        yield return Move(Vector3.forward,80);
        Check("clear of gate",transform.position.z<11&&Mathf.Abs(transform.position.y)<.09f);
        Check("link persists outside",signal.Linked&&signal.Response<.01f);
    }
    string studyDirectory;
    void StudyFrame(string name){
        if(Application.isBatchMode)cam.Render();
        RouteCheck.Capture(target,System.IO.Path.Combine(studyDirectory,name));
    }
    IEnumerator DescentStudy(){
        var lift=GetComponent<SovereignLift>();
        studyDirectory=Environment.GetEnvironmentVariable("AURUM_STUDY")??"/tmp";
        System.IO.Directory.CreateDirectory(studyDirectory);
        if(Application.isBatchMode){
            target=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32){antiAliasing=2};
            cam.targetTexture=target;
        }
        Teleport(0,-12,180);
        lift.Read();
        Teleport(0,-10,0);
        Check("lift locked",!lift.Travelling);
        yield return RelayRoute();
        yield return Move(Vector3.forward,220);
        yield return End;
        StudyFrame("descent-return.png");
        yield return Move(Vector3.forward,56);
        pitch=4;
        yield return End;
        StudyFrame("descent-beacon.png");
        Check("back across rain",transform.position.z< -9&&!lift.Travelling);
        input=Vector3.forward;
        int captured=0;
        bool film=Environment.GetEnvironmentVariable("AURUM_RIDE")=="1";
        for(int j=0;j<160&&!lift.Travelling;j++){
            yield return End;
            if(film)StudyFrame($"entry-{captured++:D3}.png");
            if(j==48)StudyFrame("descent-enter.png");
        }
        input=Vector3.zero;
        Check("entered open lift",lift.EntranceOpen&&transform.position.z< -16.45f);
        Check("boarding",lift.Travelling);
        lift.Read();
        Check("ignore double call",lift.Travelling);
        for(int frame=0;frame<160;frame++){
            pitch=Mathf.MoveTowards(pitch,-6,3);
            yield return End;
            if(film)StudyFrame($"entry-{captured++:D3}.png");
            if(frame==59||frame==110||frame==133)StudyFrame($"descent-{frame}.png");
            if(frame==59)Check("mid shaft",lift.InShaft&&transform.position.y< -20&&!motor.enabled);
        }
        Check("arrive at archive",lift.Below&&!lift.Travelling&&motor.enabled);
        StudyFrame("descent-landing.png");
        yield return Move(Vector3.forward,176);
        yield return End;
        StudyFrame("descent-rail.png");
        if(Environment.GetEnvironmentVariable("AURUM_RIDE")=="1"){
            for(int f=0;f<121;f++){
                yield return End;
                float dolly=Mathf.SmoothStep(-2,2,f/120f);
                cam.transform.position+=Vector3.right*dolly;
                cam.transform.LookAt(new Vector3(0,-SovereignLift.Depth+6,SovereignLift.Landing-45));
                StudyFrame($"parallax-{f:D3}.png");
            }
        }
        Check("safe rail",lift.AtRail&&transform.position.z>SovereignLift.Landing-10.55f);
        lift.Read();
        Check("call started",lift.Calling&&!lift.Reading);
        lift.Read();
        int stillFrames=0;
        for(int f=0;f<450&&lift.Calling;f++){
            while(GetComponent<Courtyard>().Film.Playing)yield return null;
            yield return End;
            if(lift.QuietTime>0&&lift.QuietTime<SovereignLift.Stillness&&lift.throne.GetVector("_Scanner").y==0)stillFrames++;
            if(Environment.GetEnvironmentVariable("AURUM_RIDE")=="1")StudyFrame($"echo-{f:D3}.png");
        }
        Check("still interval before scanner",stillFrames>=18);
        Check("six ratchets seated",lift.Wheels.Select((wheel,i)=>wheel&&Quaternion.Angle(wheel.localRotation,
            Quaternion.AngleAxis(DiagnosticScan.ReducedMotion?0:(i%2==0?96:-96),Vector3.forward))<.1f).All(ok=>ok));
        Check("six returns",!lift.Calling&&lift.Watching&&lift.Replies==6&&!lift.Reading);
        Check("gallery lamps strike on their own sources",System.Linq.Enumerable.All(lift.Lamps,l=>l&&l.clip&&l.clip.name=="echo_lamp")&&System.Linq.Enumerable.Count(System.Linq.Enumerable.Distinct(lift.Lamps))==6);
        while(GetComponent<Courtyard>().Film.Playing)yield return null;
        if(ChapterFilm.Test)Check("three films decoded",GetComponent<Courtyard>().Film.Seen==3&&GetComponent<Courtyard>().Film.Soundscapes==3);
        lift.Read();Check("memory",lift.Reading&&lift.memory&&lift.memory.width==1672&&lift.memory.height==941);
        yield return null;
        lift.Read();
        yield return Move(Vector3.back,212);
        Check("back at car",lift.AtLift);
        Check("aegis line voiced after the scanner",LineVoice.Spoken.FindAll(n=>n=="echo").Count==1);
        lift.Read();
        for(int j=0;j<166;j++)yield return null;
        yaw=0;
        Check("lift reopened",lift.EntranceOpen);
        yield return Move(Vector3.forward,134);
        Check("can exit to rain",transform.position.z> -13&&!lift.Travelling);
        Check("return link",!lift.Below&&transform.position.y>-.1f&&lift.relay.Linked&&lift.relay.Records==3&&motor.enabled);
    }
    IEnumerator VaultStudy(){
        Check("quiet default",Mathf.Approximately(AudioListener.volume,.325f));
        AudioBoot.Adjust(-1,false);
        Check("volume down",Mathf.Approximately(AudioListener.volume,.2925f));
        AudioBoot.Adjust(0,true);
        Check("mute",AudioListener.volume==0);
        AudioBoot.Adjust(0,true);
        Check("restore volume",Mathf.Approximately(AudioListener.volume,.2925f));
        AudioBoot.Adjust(1,false);
        Check("volume up",Mathf.Approximately(AudioListener.volume,.325f));
        studyDirectory=Environment.GetEnvironmentVariable("AURUM_STUDY")??"/tmp";
        System.IO.Directory.CreateDirectory(studyDirectory);
        if(Application.isBatchMode){
            target=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32){antiAliasing=2};
            cam.targetTexture=target;
        }
        IEnumerator View(string label,float x,float z,float angle,float tilt){
            Teleport(x,z,angle);
            pitch=tilt;
            for(int i=0;i<30;i++)yield return End;
            Check(label+" sightline",cam.transform.position.y>.23f&&Vector3.Angle(cam.transform.forward,Quaternion.Euler(tilt,angle,0)*Vector3.forward)<.1f);
            StudyFrame("vault-"+label+".png");
        }
        yield return View("arrival",0,-10,0,7);
        yaw=148;pitch=3;
        use=true;yield return null;use=false;
        for(int j=0;j<75;j++){
            yield return End;
            if(Environment.GetEnvironmentVariable("AURUM_KEY")=="1")StudyFrame($"gesture-{j:D3}.png");
        }
        StudyFrame("held-front.png");
        yaw=88;
        for(int j=0;j<20;j++)yield return End;
        StudyFrame("held-side.png");
        use=true;yield return null;use=false;
        for(int j=0;j<75;j++)yield return End;
        yield return View("bridge",0,-9,-9,-39);
        yield return View("arch",0,10,0,-34);
        yield return View("room",0,19,0,7);
        yield return View("gallery",0,17.2f,20,-32);
        yield return View("idle",0,21.8f,0,-87);
        yield return View("altar",1.64f,23.85f,23,0);
        var relay=FindFirstObjectByType<RelaySignal>();
        for(int i=0;i<2;i++){
            Teleport(RelaySignal.Node(i).x,20.7f,0);
            yield return null;
            if(i==1)yield return RepairEast(relay);
            relay.Read();
            bool pulsed=false;
            for(int j=0;j<48;j++){
                yield return End;
                pulsed|=relay.sparks[i].gameObject.activeSelf;
            }
            Check("single pulse "+i,pulsed&&!relay.sparks[i].gameObject.activeSelf);
            relay.Read();
            yield return End;
            Check("no repeat pulse "+i,!relay.sparks[i].gameObject.activeSelf);
            Check("ceiling index "+i,Quaternion.Angle(relay.crowns[i].localRotation,Quaternion.identity)>70);
            if(i==0)yield return View("single",0,21.8f,0,-87);
        }
        Teleport(0,25,0);
        yield return null;
        yield return PresentKey(relay);
        var start=relay.crowns[0].localEulerAngles.y;
        for(int frame=0;frame<97;frame++){
            yield return End;
            if(frame==3||frame==48||frame==87)StudyFrame($"key-{frame}.png");
            if(Environment.GetEnvironmentVariable("AURUM_KEY")=="1")StudyFrame($"keyshot-{frame:D3}.png");
        }
        Check("shot releases camera",!GetComponent<Courtyard>().Connecting);
        for(int frame=0;frame<90;frame++)yield return End;
        Check("connection complete",GetComponent<Courtyard>().CanBoard);
        Check("chase powered",relay.chase.GetFloat("_Running")==1);
        yield return View("chase",0,24.92f,0,-10);
        if(Environment.GetEnvironmentVariable("AURUM_KEY")=="1"){
            for(int j=0;j<120;j++){
                yield return End;
                StudyFrame($"chase-{j:D3}.png");
            }
        }
        yield return View("linked",0,21.8f,0,-87);
        Check("ceiling running",relay.Linked&&Mathf.DeltaAngle(start,relay.crowns[0].localEulerAngles.y)>8);
        yield return View("rise",0,18.8f,0,-38);
        if(Environment.GetEnvironmentVariable("AURUM_TILT")=="1"){
            for(int frame=0;frame<180;frame++){
                float t=Mathf.SmoothStep(0,1,Mathf.InverseLerp(15,134,frame));
                pitch=Mathf.Lerp(7,-58,t);
                yield return End;
                StudyFrame($"tilt-{frame:D3}.png");
            }
        }
    }
    IEnumerator MarchStudy(){
        studyDirectory=Environment.GetEnvironmentVariable("AURUM_STUDY")??"/tmp";
        System.IO.Directory.CreateDirectory(studyDirectory);
        if(Application.isBatchMode){
            target=new RenderTexture(800,600,24,RenderTextureFormat.ARGB32){antiAliasing=2};
            cam.targetTexture=target;
        }
        fast=false;
        Teleport(0,-7,0);
        cam.fieldOfView=43;
        var left=GetComponentsInChildren<Transform>().First(t=>t.name=="Boot.L");
        var right=GetComponentsInChildren<Transform>().First(t=>t.name=="Boot.R");
        var previous=Vector3.zero;
        Transform last=null;
        float peakLift=0,plantedDrift=0;
        var lastLeft=Vector3.zero;
        var lastRight=Vector3.zero;
        float slip=0;
        int samples=0;
        for(int frame=0;frame<180;frame++){
            yaw=Mathf.Lerp(150,65,Mathf.SmoothStep(0,1,frame/150f));
            var heading=frame<111?Vector3.forward:Vector3.right;
            input=frame<15||(frame>=100&&frame<111)||frame>=155?Vector3.zero:Quaternion.Euler(0,-yaw,0)*heading;
            yield return End;
            if(frame>=113&&frame<=123){
                peakLift=Mathf.Max(peakLift,Mathf.Abs(left.position.y-right.position.y));
                plantedDrift=Mathf.Max(plantedDrift,Mathf.Min(Vector3.Distance(lastLeft,left.position),Vector3.Distance(lastRight,right.position)));
            }
            lastLeft=left.position;
            lastRight=right.position;
            var planted=left.position.y<right.position.y?left:right;
            if(frame>=30&&frame<100&&planted==last&&Mathf.Abs(left.position.y-right.position.y)>.03f){
                slip+=Vector3.ProjectOnPlane(planted.position-previous,Vector3.up).magnitude;
                samples++;
            }
            last=planted;previous=planted.position;
            StudyFrame($"aurum-march-{frame:D3}.png");
        }
        Debug.Log($"PIVOT height={peakLift:F3} drift={plantedDrift:F4}");
        Check("pivot lifts boot",peakLift>.055f);
        Check("pivot support foot",plantedDrift<.004f);
        Debug.Log($"MARCH contactFrames={samples} meanSlipMM={1000*slip/Mathf.Max(samples,1):F3}");
        foreach(bool sprint in new[]{false,true}){
            fast=sprint;
            Teleport(0,-7,0);
            yaw=78;
            Vector3 origin=Vector3.zero;
            float drift=0,brake=0;
            for(int frame=0;frame<120;frame++){
                if(frame==36)origin=transform.position;
                var heading=frame<36?Vector3.forward:frame<96?Vector3.back:Vector3.zero;
                input=Quaternion.Euler(0,-yaw,0)*heading;
                yield return End;
                if(frame>=36){
                    drift=Mathf.Max(drift,Mathf.Abs(transform.position.x-origin.x));
                    brake=Mathf.Max(brake,transform.position.z-origin.z);
                }
                StudyFrame($"aurum-reverse-{(sprint?1:0)}-{frame:D3}.png");
            }
            Debug.Log($"REVERSE sprint={sprint} lateralMM={1000*drift:F2} stopMM={1000*brake:F2}");
            Check("reverse stays in lane",drift<.005f);
            Check("reverse braking distance",brake<(sprint?.28f:.06f));
            Check("reverse finishes",Vector3.Dot(transform.forward,Vector3.back)>.99f&&transform.position.z<origin.z);
        }
        // Approach an unread console in the forward hemisphere, then clear its cue.
        Teleport(-1.85f,20.65f,0);
        yaw=158;cam.fieldOfView=55;
        var helm=GetComponentsInChildren<Transform>().First(t=>t.name=="Helm");
        Quaternion startHead=Quaternion.identity,lookHead=Quaternion.identity;
        Vector3 cameraStart=Vector3.zero;
        for(int frame=0;frame<75;frame++){
            if(frame==39)FindFirstObjectByType<RelaySignal>().Read();
            yield return End;
            if(frame==1){startHead=helm.rotation;cameraStart=cam.transform.position;}
            if(frame==32)lookHead=helm.rotation;
            StudyFrame($"aurum-glance-{frame:D3}.png");
        }
        Check("visor notices station",Quaternion.Angle(startHead,lookHead)>15);
        Check("visor returns",Quaternion.Angle(startHead,helm.rotation)<10);
        Check("station leaves orbit alone",Vector3.Distance(cameraStart,cam.transform.position)<.02f&&transform.forward.z>.999f);
    }
    IEnumerator ColumnView(){
        Teleport(4.7f,-7.9f,18);
        for(int i=0;i<18;i++)yield return End;
        var mode=Array.IndexOf(Environment.GetCommandLineArgs(),"-classicColumn")>=0?"classic":"fluted";
        RouteCheck.Capture(null,"/tmp/aurum-column-"+mode+".png");
        Teleport(6,-9,0);
        yield return Move(Vector3.forward,60);
        Check("column module blocks",Mathf.Abs(transform.position.z+7.46f)<.12f);
    }
    IEnumerator WindowPacing(){
        if(Application.isBatchMode || cam.targetTexture!=null){
            Check("window required",false);
            yield break;
        }
        Debug.Log($"PACE_DEVICE {SystemInfo.graphicsDeviceName} {Screen.width}x{Screen.height} vsync={QualitySettings.vSyncCount}");
        IEnumerator Sample(string name,float z){
            Teleport(0,z,0);
            for(int i=0;i<30;i++)yield return End;
            var frames=new double[180];
            double previous=Time.realtimeSinceStartupAsDouble;
            for(int i=0;i<frames.Length;i++){
                yield return End;
                double now=Time.realtimeSinceStartupAsDouble;
                frames[i]=(now-previous)*1000;
                previous=now;
            }
            Array.Sort(frames);
            Debug.Log(FormattableString.Invariant($"PACE_MS view={name} z={z} median={.5*(frames[89]+frames[90]):F3} p95={frames[170]:F3} max={frames[179]:F3} over25={frames.Count(t=>t>25)}"));
            RouteCheck.Capture(null,$"/tmp/aurum-pace-{Screen.height}-{name}.png");
        }
        yield return Sample("spawn",-10);
        yield return Sample("columns",0);
        yield return Sample("arch",8);
        input=Vector3.forward;
        float deadline=Time.unscaledTime+4;
        while(transform.position.z<9 && Time.unscaledTime<deadline)yield return null;
        input=Vector3.zero;
        Check("real time gate approach",transform.position.z>=9);
        yield return new WaitForSecondsRealtime(1);
        var signal=FindFirstObjectByType<RelaySignal>();
        Check("unlinked baseline",signal&&signal.Records==0&&!signal.Linked);
        yield return Sample("hall",19.7f);
        yield return Sample("dais",25);
        foreach(int i in new[]{0,1}){
            Teleport(RelaySignal.Node(i).x,20.7f,0);
            if(i==1)yield return RepairEast(signal);
            signal.Read();
            yield return new WaitForSecondsRealtime(1.5f);
        }
        Teleport(0,25,0);
        yield return PresentKey(signal);
        Check("linked benchmark",signal.Linked);
        // Wait through the opening, reply and rotating sectors before timing.
        yield return new WaitForSecondsRealtime(12);
        yield return Sample("dais-linked",25);
        yield return Sample("hall-linked",19.7f);
    }
    IEnumerator Start(){
        if(!Pace)Time.captureFramerate=30;
        yield return null;
        cam=Camera.main;motor=GetComponent<CharacterController>();
        while(GetComponent<Courtyard>().Film.Playing)yield return null;
        if(Descent)yield return DescentStudy();else if(Vault)yield return VaultStudy();else if(Relay)yield return RelayRoute();else if(March)yield return MarchStudy();else if(Column)yield return ColumnView();else if(Pace)yield return WindowPacing();else if(Active)yield return Profile();else if(Review)yield return ReviewDisplay();else yield return Exercise();
        Debug.Log("FOUNDRY_FAILURES "+failures);
        RouteCheck.Finish(failures==0?0:2);
    }
}

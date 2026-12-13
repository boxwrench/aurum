using System.Collections.Generic;
using UnityEngine;

// V reads tap/hold into scan visibility: a tap (released within 0.35 s) toggles a latch; a hold shows the
// scan only while held, and a hold that starts with the latch on leaves it on.
public static class ScanInput {
    public const float TapLength=.35f;
    public struct State{public bool Latched;public float DownAt;}
    // One frame of V. Hold time is measured from the press's timestamp, so a hitch on the frame before the
    // press (the scan's first open compiles shaders) can't make a tap read as a hold.
    public static bool Step(ref State s,bool down,bool held,bool up,float now){
        if(down)s.DownAt=now;
        if(!held&&!up)return s.Latched;
        return Next(s.Latched,held,up,now-s.DownAt,out s.Latched);
    }
    public static bool Next(bool latched,bool held,bool up,float heldFor,out bool latchedOut){
        latchedOut=up&&heldFor<TapLength?!latched:latched;
        return latchedOut||(held&&!up);
    }
}

// A close scan identifies the broken supply. Each record feed
// is dashed until read. Only the broken east supply crackles. Once repaired, its chevrons reverse
// toward the console. Reading the record carries a travelling tone toward the lock.
// The lock ring lights one notch per live feed. Shape, motion and sound carry the meaning as well as colour.
public sealed class DiagnosticScan : MonoBehaviour {
    public bool Visible{get;private set;}
    public int Breaks,LiveFeeds,OnSounds,OffSounds;
    public float ChevronMotion=>flow[0]?flow[0].GetFloat("_Motion"):-1;
    public static bool ReducedMotion{
        get=>PlayerPrefs.GetInt("Aurum.ReducedMotion",0)!=0&&!AudioBoot.Automated||reducedOverride;
        set{reducedOverride=value&&AudioBoot.Automated;if(!AudioBoot.Automated){PlayerPrefs.SetInt("Aurum.ReducedMotion",value?1:0);PlayerPrefs.Save();}}
    }
    static bool reducedOverride;
    // Copied from RelayHall.cs:84-85 (floor conduits): station front -> turn by the dais -> centre.
    // Points every half metre, each laid 2 cm above whatever floor a short downward ray finds there.
    static readonly Vector3[][] paths=new Vector3[2][];
    static Vector3[] Path(int i){
        if(paths[i]!=null)return paths[i];
        float x=RelaySignal.Node(i).x;
        var corners=new[]{new Vector3(x,0,22.45f),new Vector3(x,0,25.38f),new Vector3(0,0,25.38f)};
        var dense=new List<Vector3>();
        for(int k=0;k+1<corners.Length;k++){
            int n=Mathf.Max(1,Mathf.CeilToInt(Vector3.Distance(corners[k],corners[k+1])/.5f));
            for(int j=0;j<n;j++)dense.Add(corners[k]+(corners[k+1]-corners[k])*j/n);
        }
        dense.Add(corners[corners.Length-1]);
        for(int j=0;j<dense.Count;j++){
            var p=dense[j];
            p.y=Mathf.Max(.045f,Physics.Raycast(new Vector3(p.x,.6f,p.z),Vector3.down,out var hit,1.2f)?hit.point.y+.03f:0); // clear of the conduit strip (top 2.2 cm)
            dense[j]=p;
        }
        return paths[i]=dense.ToArray();
    }
    static readonly Color Green=new Color(.25f,1,.45f);
    const float Speed=1.2f,Fade=.2f;
    RelaySignal signal;
    readonly Material[] flow=new Material[2];
    readonly GameObject[] feed=new GameObject[2],glyph=new GameObject[2],notch=new GameObject[2];
    GameObject ring,supply,restored;
    Material trace,powered;
    Courtyard hero;
    Material glyphMat,ringMat,screen;
    readonly LeveledSource[] tone=new LeveledSource[2];
    readonly float[] toneAt=new float[2],nextCrackle=new float[2];
    AudioSource ui;
    readonly AudioSource[] crackle=new AudioSource[2];
    public IEnumerable<AudioSource> Emitters{get{for(int i=0;i<2;i++){if(tone[i])yield return tone[i].GetComponent<AudioSource>();yield return crackle[i];}}}
    AudioClip on,off;
    ScanInput.State press;float amount;
    readonly List<GameObject> overlay=new List<GameObject>();

    // The lock ring stands on the lock's face, toward the hall, one notch per feed on its own side.
    static readonly Vector3 LockFace=new Vector3(0,2.8f,27);
    const float RingRadius=1.1f;
    static Mesh Strip(Vector3[] points,float width)=>Strip(points,width,Vector3.up);
    static Mesh Strip(Vector3[] points,float width,Vector3 normal){
        var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();float run=0;
        for(int k=0;k+1<points.Length;k++){
            Vector3 a=points[k],b=points[k+1],side=Vector3.Cross(normal,(b-a).normalized)*width*.5f;
            int o=v.Count;float len=Vector3.Distance(a,b);
            v.AddRange(new[]{a-side,a+side,b-side,b+side});
            uv.AddRange(new[]{new Vector2(run,0),new Vector2(run,1),new Vector2(run+len,0),new Vector2(run+len,1)});
            tri.AddRange(new[]{o,o+1,o+2,o+1,o+3,o+2});run+=len;
        }
        var m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);m.RecalculateBounds();return m;
    }
    // An upright band standing on a path: floor traces vanish at the camera's grazing angle, a band does not.
    static Mesh Ribbon(Vector3[] points,float height){
        var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();float run=0;
        for(int k=0;k+1<points.Length;k++){
            Vector3 a=points[k],b=points[k+1],up=Vector3.up*height;int o=v.Count;float len=Vector3.Distance(a,b);
            v.AddRange(new[]{a,a+up,b,b+up});
            uv.AddRange(new[]{new Vector2(run,0),new Vector2(run,1),new Vector2(run+len,0),new Vector2(run+len,1)});
            tri.AddRange(new[]{o,o+1,o+2,o+1,o+3,o+2});run+=len;
        }
        var m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);m.RecalculateBounds();return m;
    }
    GameObject Piece(string name,Mesh mesh,Material mat){
        var g=new GameObject(name);
        g.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=mat;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;
        overlay.Add(g);return g;
    }
    static Mesh Quad(float w,float h){
        var m=new Mesh();
        m.vertices=new[]{new Vector3(-w/2,-h/2),new Vector3(w/2,-h/2),new Vector3(-w/2,h/2),new Vector3(w/2,h/2)};
        m.uv=new[]{new Vector2(0,0),new Vector2(0,0),new Vector2(0,1),new Vector2(0,1)};
        m.triangles=new[]{0,2,1,1,2,3};m.RecalculateBounds();return m;
    }
    Material Mat(float mode){
        var m=new Material(Shader.Find("Aurum/DiagnosticFlow"));m.SetColor("_Color",Green);m.SetFloat("_Mode",mode);m.SetFloat("_Speed",Speed);return m;
    }
    AudioSource Voice(string name,string clip,Vector3 at,float blend,float volume,bool loop){
        var s=new GameObject(name).AddComponent<AudioSource>();
        s.transform.position=at;s.clip=Resources.Load<AudioClip>("Audio/"+clip);
        if(!s.clip)Debug.LogError("Missing audio clip Audio/"+clip);
        s.playOnAwake=false;s.loop=loop;s.spatialBlend=blend;s.dopplerLevel=0;
        AudioLevels.Fade(s,1.5f,20);
        AudioLevels.Tag(s,Bus.Scan,volume);
        return s;
    }
    void Start(){
        signal=FindFirstObjectByType<RelaySignal>();
        paths[0]=paths[1]=null; // fresh scene, fresh floor
        screen=new Material(Shader.Find("Hidden/Aurum/DiagnosticScreen"));
        for(int i=0;i<2;i++){
            flow[i]=Mat(0);
            feed[i]=Piece("Scan feed "+i,Strip(Path(i),.22f),flow[i]);
            Piece("Scan feed band "+i,Ribbon(Path(i),.18f),flow[i]);
            var s=Voice("Scan tone "+i,"scan_flow",Path(i)[0]+Vector3.up*.3f,1,.5f,true);
            tone[i]=s.GetComponent<LeveledSource>();tone[i].Base=0;s.Play();
            crackle[i]=Voice("Scan break "+i,"scan_break",RelaySignal.Node(i)+Vector3.up*2,1,.7f,false);
        }
        hero=signal.hero.GetComponent<Courtyard>();
        trace=Mat(1);
        trace.SetColor("_Color",new Color(1,.56f,.09f));
        var route=new[]{RelaySignal.Node(1)-Vector3.forward*.55f,RelaySignal.Bend,RelaySignal.Junction};
        for(int j=0;j<route.Length;j++)route[j].y=.1f;
        supply=Piece("East service line",Ribbon(route,.25f),trace);
        System.Array.Reverse(route);
        powered=Mat(1);
        restored=Piece("Restored east supply",Ribbon(route,.14f),powered);
        glyphMat=Mat(2);ringMat=Mat(0);
        var bar=Quad(.55f,.07f);
        for(int i=0;i<2;i++){
            glyph[i]=new GameObject("Scan break glyph "+i);overlay.Add(glyph[i]);
            glyph[i].transform.position=RelaySignal.Node(i)+Vector3.up*2;
            foreach(float angle in new[]{45f,-45f}){
                var g=Piece("bar",bar,glyphMat);g.transform.SetParent(glyph[i].transform,false);g.transform.localRotation=Quaternion.Euler(0,0,angle);
            }
        }
        var circle=new List<Vector3>();
        for(int k=0;k<=32;k++){float a=k/32f*Mathf.PI*2;circle.Add(LockFace+new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*RingRadius);}
        ring=Piece("Scan lock ring",Strip(circle.ToArray(),.06f,Vector3.back),ringMat);
        for(int i=0;i<2;i++){
            float s=i==0?-1:1; // feed 0 is the west station, on the left
            notch[i]=Piece("Scan lock notch "+i,Strip(new[]{LockFace+new Vector3(s*(RingRadius-.2f),0,-.01f),LockFace+new Vector3(s*(RingRadius+.35f),0,-.01f)},.18f,Vector3.back),Mat(1));
        }
        ui=Voice("Scan","scan_on",transform.position,0,.8f,false);
        on=ui.clip;off=Resources.Load<AudioClip>("Audio/scan_off");
        ApplyVisible();
    }
    public void Set(bool show){
        if(show==Visible)return;
        Visible=show;
        if(show){ui.PlayOneShot(on);OnSounds++;}else{ui.PlayOneShot(off);OffSounds++;}
        ApplyVisible();
    }
    bool Live(int i)=>signal&&(signal.Records&(1<<i))!=0;
    void ApplyVisible(){
        foreach(var g in overlay)g.SetActive(Visible);
        for(int i=0;i<2;i++)if(glyph[i])glyph[i].SetActive(Visible&&!Live(i));
    }
    void Update(){
        if(!signal)signal=FindFirstObjectByType<RelaySignal>();
        bool allowed=signal&&signal.isActiveAndEnabled&&!hero.Film.Playing&&!hero.Connecting&&!signal.Linked;
        if(!allowed&&Visible){Set(false);press=default;}
        if(allowed&&!AudioBoot.Automated){
            bool down=Input.GetKeyDown(KeyCode.V),held=Input.GetKey(KeyCode.V),up=Input.GetKeyUp(KeyCode.V);
            if(down||held||up)Set(ScanInput.Step(ref press,down,held,up,Time.unscaledTime));
        }
        if(Visible&&allowed)signal.Trace();
        bool broken=signal&&!signal.Online;
        supply.SetActive(Visible&&broken);
        restored.SetActive(Visible&&!broken);
        trace.SetFloat("_Motion",ReducedMotion?0:1);
        trace.SetFloat("_Fade",amount);
        powered.SetFloat("_Fade",amount);
        powered.SetFloat("_Motion",ReducedMotion?0:1);
        var origin=broken?RelaySignal.Junction+new Vector3(-.43f,1.93f,0):RelaySignal.Node(1)+Vector3.up*2;
        glyph[1].transform.position=crackle[1].transform.position=origin;
        Breaks=0;LiveFeeds=0;
        float motion=ReducedMotion?0:1;
        var cam=Camera.main?Camera.main.transform:null;
        for(int i=0;i<2;i++){
            bool live=Live(i);
            if(live)LiveFeeds++;else Breaks++;
            flow[i].SetFloat("_Mode",live?1:0);flow[i].SetFloat("_Motion",motion);
            notch[i].GetComponent<Renderer>().sharedMaterial.SetFloat("_Fade",live?1:.12f);
            notch[i].GetComponent<Renderer>().sharedMaterial.SetFloat("_Motion",motion);
            if(Visible){
                glyph[i].SetActive(!live);
                // Crossed contacts locate the fault. Parallel bars mark a readable archive.
                if(!live){
                    bool fault=i==1&&broken;
                    for(int j=0;j<2;j++){
                        var bar=glyph[i].transform.GetChild(j);
                        int side=2*j-1;
                        bar.localRotation=Quaternion.Euler(0,0,fault?side*45:0);
                        bar.localPosition=Vector3.up*(fault?0:side*.078f);
                    }
                }
                if(cam)glyph[i].transform.rotation=Quaternion.LookRotation(glyph[i].transform.position-cam.position);
            }
            // The tone rides the power from station to lock, then starts again.
            var path=Path(i);
            toneAt[i]=(toneAt[i]+Time.deltaTime*Speed)%PathLength(path);
            tone[i].transform.position=PointAt(path,toneAt[i])+Vector3.up*.3f;
            tone[i].Base=Visible&&live?.5f:0;
            if(Visible&&broken&&i==1&&Time.time>=nextCrackle[i]){crackle[i].PlayOneShot(crackle[i].clip);nextCrackle[i]=Time.time+Random.Range(1.5f,3f);}
        }
        glyphMat.SetFloat("_Motion",motion);
        foreach(var m in flow)m.SetFloat("_Fade",Mathf.Max(amount,.01f));
        amount=Mathf.MoveTowards(amount,Visible?1:0,Time.unscaledDeltaTime/Fade);
    }
    static float PathLength(Vector3[] p){float l=0;for(int k=0;k+1<p.Length;k++)l+=Vector3.Distance(p[k],p[k+1]);return l;}
    static Vector3 PointAt(Vector3[] p,float d){
        for(int k=0;k+1<p.Length;k++){float l=Vector3.Distance(p[k],p[k+1]);if(d<=l)return Vector3.Lerp(p[k],p[k+1],d/l);d-=l;}
        return p[p.Length-1];
    }
    void OnRenderImage(RenderTexture src,RenderTexture dst){
        if(amount<=0||!screen){Graphics.Blit(src,dst);return;}
        screen.SetFloat("_Amount",amount);Graphics.Blit(src,dst,screen);
    }
}

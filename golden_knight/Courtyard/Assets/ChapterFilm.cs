using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Video;

// The H3 soundscape and the optional narrator are separate WAV stems. Gameplay owns the story state,
// so missing media, a failed decoder and skipping all leave the route playable.
public sealed class ChapterFilm : MonoBehaviour {
    VideoPlayer screen;
    AudioSource voice,ambience;
    Coroutine loading;
    GUIStyle subtitle;
    string shot;
    float started;
    bool visible;
    public bool Playing=>shot!=null;
    public int Seen {get;private set;}
    public int Soundscapes {get;private set;}
    public static bool Test=>System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-aurumCinema")>=0;
    public static bool Enabled=>Test||(!FoundryBench.Testing&&!RouteCheck.Active&&!AudioBoot.Check);
    void Awake(){
        screen=gameObject.AddComponent<VideoPlayer>();
        screen.playOnAwake=false;
        screen.renderMode=VideoRenderMode.APIOnly;
        screen.audioOutputMode=VideoAudioOutputMode.None;
        screen.loopPointReached+=v=>Stop();
        screen.errorReceived+=(v,message)=>{Debug.LogWarning("Chapter film "+message);Stop();};
        AudioSource Stem(string label,Bus bus,float gain){
            var src=new GameObject(label).AddComponent<AudioSource>();
            src.transform.SetParent(transform,false);
            src.playOnAwake=false;
            AudioLevels.Tag(src,bus,gain);
            return src;
        }
        voice=Stem("Chapter narration",Bus.Signal,1);
        ambience=Stem("Chapter soundscape",Bus.World,.82f);
    }
    public void Begin(string name){
        if(!Enabled||Playing)return;
        var file=Path.Combine(Application.streamingAssetsPath,name+".webm");
        if(!File.Exists(file)){Debug.LogWarning("No chapter film "+name);return;}
        shot=name;visible=false;started=Time.realtimeSinceStartup;
        screen.url=file;
        loading=StartCoroutine(Prepare(file));
    }
    IEnumerator Prepare(string file){
        yield return LoadStem(ambience,Path.ChangeExtension(file,"fx.wav"));
        yield return LoadStem(voice,Path.ChangeExtension(file,"wav"));
        loading=null;
        screen.Play();
    }
    IEnumerator LoadStem(AudioSource stem,string wav){
        if(!File.Exists(wav))yield break;
        using(var request=UnityWebRequestMultimedia.GetAudioClip(new System.Uri(wav).AbsoluteUri,AudioType.WAV)){
            request.timeout=3;
            yield return request.SendWebRequest();
            if(request.result==UnityWebRequest.Result.Success)stem.clip=DownloadHandlerAudioClip.GetContent(request);
            else Debug.LogWarning("Chapter audio unavailable "+request.error);
        }
    }
    public void Stop(){
        if(!Playing)return;
        if(loading!=null){StopCoroutine(loading);loading=null;}
        Debug.Log("FILM ended "+shot+" frame "+screen.frame);
        shot=null;visible=false;
        screen.Stop();
        foreach(var stem in new[]{voice,ambience}){
            stem.Stop();
            if(stem.clip){Destroy(stem.clip);stem.clip=null;}
        }
    }
    void Update(){
        if(!Playing)return;
        if(Input.GetKeyDown(KeyCode.Space)||Time.realtimeSinceStartup-started>15){Stop();return;}
        if(loading==null&&!visible&&screen.texture&&screen.frame>=0){
            visible=true;Seen++;
            Debug.Log("FILM decoded "+shot+" ambience "+(ambience.clip!=null)+" narration "+(voice.clip!=null));
            if(ambience.clip){Soundscapes++;ambience.Play();}
            if(voice.clip)voice.Play();
        }
    }
    void OnGUI(){
        if(!Playing||Event.current.type!=EventType.Repaint)return;
        GUI.depth=-100;
        var area=new Rect(0,0,Screen.width,Screen.height);
        var saved=GUI.color;
        GUI.color=Color.white;
        GUI.DrawTexture(area,Texture2D.blackTexture);
        if(visible&&screen.texture){
            float t=(float)screen.time;
            float remaining=(float)screen.length-t;
            var fade=Mathf.SmoothStep(0,1,Mathf.Min(t/.32f,remaining/.55f));
            GUI.color=new Color(1,1,1,fade);
            GUI.DrawTexture(area,screen.texture,ScaleMode.ScaleToFit);
            if(t>.4f&&remaining>.52f&&GetComponent<Courtyard>().Hints){
                string caption=shot=="open"?"At this hour, six Keeps used to answer.":
                    shot=="send"?"Earth. This is Aegis. You still have time.":"Six echoes. All of them mine.";
                if(subtitle==null)subtitle=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter};
                subtitle.fontSize=Mathf.RoundToInt(Mathf.Min(Screen.height*.032f,Screen.width*.036f));
                subtitle.normal.textColor=Color.white;
                Rect line=new Rect(0,Screen.height*.862f,Screen.width,Screen.height*.08f);
                GUI.color=new Color(0,0,0,.87f);GUI.Label(line,caption,subtitle);
                line.y-=2;
                GUI.color=new Color(1,.96f,.87f,1);GUI.Label(line,caption,subtitle);
            }
        }
        GUI.color=saved;
    }
}

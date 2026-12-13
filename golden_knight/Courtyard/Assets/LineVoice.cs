using System.Collections.Generic;
using UnityEngine;

// Voices the green message-box lines that audio/narrator.py renders into Resources/Voice.
// RelaySignal.Say passes its text and RelayVoice cues Earth's reply; the Sovereign's line follows the scanner.
// Voice/lines.txt maps each clip to its on-screen text, so a hint with no clip stays silent. A repeat of the
// line already speaking is ignored, so a double press does not restart it.
// A line asked for during a film waits for the film to end (or is dropped once stale). A film that starts
// mid-line fades the line, unless only its closing word is left: the send film's own voice starts 0.5 s in.
public sealed class LineVoice : MonoBehaviour {
    public const float Stale=6,Finish=.4f,Fade=.12f;
    static Dictionary<string,string> byText;
    static string pending;
    static float askedAt;
    public static readonly List<string> Spoken=new List<string>();
    public Courtyard hero;
    SovereignLift lift;
    AudioSource source;
    LeveledSource level;
    bool watching,fading;
    float endsAt;   // on the game clock, which films and the message box also run on

    static Dictionary<string,string> Map(){
        if(byText!=null)return byText;
        byText=new Dictionary<string,string>();
        var manifest=Resources.Load<TextAsset>("Voice/lines");
        if(manifest)
            foreach(var row in manifest.text.Split('\n')){
                int tab=row.IndexOf('\t');
                if(tab>0)byText[row.Substring(tab+1).TrimEnd('\r')]=row.Substring(0,tab);
            }
        return byText;
    }
    public static int Lines=>Map().Count;
    public static string Clip(string text)=>Map().TryGetValue(text,out var name)?name:null;
    public static void Say(string text){var name=Clip(text);if(name!=null)Cue(name);}
    public static void Cue(string name){pending=name;askedAt=Time.time;}
    public static bool Ready(bool film,float asked,float now)=>!film&&now-asked<=Stale;
    public static bool Interrupt(bool film,bool playing,float remaining)=>film&&playing&&remaining>Finish;

    void Start(){
        source=gameObject.AddComponent<AudioSource>();
        source.playOnAwake=false;
        level=AudioLevels.Tag(source,Bus.Signal,1);
        lift=hero.GetComponent<SovereignLift>();
        watching=lift&&lift.Watching;   // a restored state starts quiet
    }
    void Update(){
        bool film=hero.Film.Playing;
        bool w=lift&&lift.Watching;
        if(w&&!watching)Cue("echo");
        watching=w;
        if(fading){
            level.Base=Mathf.MoveTowards(level.Base,0,Time.deltaTime/Fade);
            if(level.Base<=0){source.Stop();fading=false;level.Base=1;}
        }else if(Interrupt(film,source.isPlaying,endsAt-Time.time)){
            fading=true;
            Debug.Log($"LINEVOICE fade {source.clip.name} at {Time.time:F2}s, {endsAt-Time.time:F2}s left");
        }
        if(pending==null||fading)return;
        if(Time.time-askedAt>Stale){pending=null;return;}
        if(!Ready(film,askedAt,Time.time))return;
        // Pressing F again on a station re-shows its text; let the line that is already speaking carry on.
        if(source.isPlaying&&source.clip&&source.clip.name==pending){pending=null;return;}
        var clip=Resources.Load<AudioClip>("Voice/"+pending);
        if(clip){
            source.Stop();source.clip=clip;source.Play();
            endsAt=Time.time+clip.length;
            Spoken.Add(pending);
            Debug.Log($"LINEVOICE {pending} at {Time.time:F2}s, asked {askedAt:F2}s");
        }
        pending=null;
    }
}

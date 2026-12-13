using System.Collections;
using UnityEngine;

// Adds the Foundry audio components once Courtyard, Yard and RelayHall have built the scene.
// Lives beside the runtime scripts without editing them: the runtime owns the scene, audio only listens.
public static class AudioBoot {
    public static readonly bool Check=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-aurumAudio")>=0;
    const string LevelKey="Aurum.MasterPercent",MuteKey="Aurum.Muted";
    const float Ceiling=.65f; // Preserve headroom for overlapping impacts at 100%.
    static int level;
    static bool muted;
    static float visibleUntil;
    public static bool Automated=>Check||FoundryBench.Testing||RouteCheck.Active;
    static void Apply()=>AudioListener.volume=muted?0:Ceiling*level/100f;
    public static void Adjust(int steps,bool toggle){
        level=Mathf.Clamp(level+steps*5,0,100);
        if(toggle)muted=!muted;
        else if(steps!=0)muted=false;
        Apply();
        if(Automated)return;
        visibleUntil=Time.unscaledTime+2;
        PlayerPrefs.SetInt(LevelKey,level);
        PlayerPrefs.SetInt(MuteKey,muted?1:0);
        PlayerPrefs.Save();
    }
    public static void Controls(){
        if(Automated)return;
        if(Input.GetKeyDown(KeyCode.M))Adjust(0,true);
        else if(Input.GetKeyDown(KeyCode.Minus)||Input.GetKeyDown(KeyCode.KeypadMinus))Adjust(-1,false);
        else if(Input.GetKeyDown(KeyCode.Equals)||Input.GetKeyDown(KeyCode.KeypadPlus))Adjust(1,false);
    }
    public static void Indicator(){
        if(Time.unscaledTime<visibleUntil)Phosphor.Volume(muted?"MUTED":level+"%");
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin(){
        // Benchmarks always use the shipping default and never write user preferences.
        level=Automated?50:Mathf.Clamp(PlayerPrefs.GetInt(LevelKey,50),0,100);
        muted=!Automated&&PlayerPrefs.GetInt(MuteKey,0)!=0;
        visibleUntil=0;
        Apply();
        AudioLevels.Load();
        // Test runs keep going behind other windows; a player that loses focus otherwise stops updating.
        if(Check)Application.runInBackground=true;
        var runner=new GameObject("Audio boot").AddComponent<Runner>();
        Object.DontDestroyOnLoad(runner.gameObject);
    }
    class Runner : MonoBehaviour {
        IEnumerator Start(){
            Courtyard hero=null;Transform boot=null;
            while(true){
                hero=FindFirstObjectByType<Courtyard>();
                if(hero&&Camera.main&&GameObject.Find("Foundry court")){
                    foreach(var t in hero.GetComponentsInChildren<Transform>())if(t.name=="Boot.L")boot=t;
                    if(boot)break;
                }
                yield return null;
            }
            yield return null; // let RelayHall and Storm finish their Start
            var scape=Camera.main.gameObject.AddComponent<Soundscape>();
            scape.hero=hero.transform;
            hero.gameObject.AddComponent<RelayVoice>().hero=hero.transform;
            hero.gameObject.AddComponent<Footfalls>();
            hero.gameObject.AddComponent<LineVoice>().hero=hero;
            new GameObject("Archive sound").AddComponent<ArchiveSound>().hero=hero;
            Camera.main.gameObject.AddComponent<Poll>();
            new GameObject("Neglect").AddComponent<Neglect>();
            Camera.main.gameObject.AddComponent<DiagnosticScan>();
            if(Check)Camera.main.gameObject.AddComponent<AudioCheck>().hero=hero.transform;
            Destroy(gameObject);
        }
    }
}

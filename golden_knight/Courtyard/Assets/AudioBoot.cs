using System.Collections;
using UnityEngine;

// Adds the Foundry audio components once Courtyard, Yard and RelayHall have built the scene.
// Lives beside the runtime scripts without editing them: the runtime owns the scene, audio only listens.
public static class AudioBoot {
    public static readonly bool Check=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-aurumAudio")>=0;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin(){
        AudioListener.volume=.65f; // Leave headroom for overlapping steps, station reads and lock impacts.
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
            if(Check)Camera.main.gameObject.AddComponent<AudioCheck>().hero=hero.transform;
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public enum Bus{Steps,World,Signal,Scan}

// Four independent levels under AudioBoot's master volume: BX-77's steps, the place, the relay's signal
// and story beats, and the scan. A settings screen calls Set; levels persist as Aurum.Level.<Bus> (0-100).
// Automated runs always start at full level and never write preferences.
public static class AudioLevels {
    static readonly float[] level={1,1,1,1};
    public static float Level(Bus b)=>level[(int)b];
    public static void Set(Bus b,float level01){
        level[(int)b]=Mathf.Clamp01(level01);
        if(AudioBoot.Automated)return;
        PlayerPrefs.SetInt("Aurum.Level."+b,Mathf.RoundToInt(level[(int)b]*100));
        PlayerPrefs.Save();
    }
    public static void Load(){
        for(int i=0;i<level.Length;i++)
            level[i]=AudioBoot.Automated?1:Mathf.Clamp(PlayerPrefs.GetInt("Aurum.Level."+(Bus)i,100),0,100)/100f;
    }
    // Put a source on a bus. Scripts then set Base, never volume; one-shots scale with the source volume.
    public static LeveledSource Tag(AudioSource s,Bus b,float baseVolume){
        var l=s.gameObject.AddComponent<LeveledSource>();
        l.bus=b;l.Base=baseVolume;s.volume=baseVolume*Level(b);
        return l;
    }
}

public sealed class LeveledSource : MonoBehaviour {
    public Bus bus;
    public float Base;
    AudioSource source;
    void Awake(){source=GetComponent<AudioSource>();}
    void LateUpdate(){source.volume=Base*AudioLevels.Level(bus);}
}

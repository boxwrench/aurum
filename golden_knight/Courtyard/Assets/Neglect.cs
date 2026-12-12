using UnityEngine;

// What still runs in the Foundry, badly. One far-row lamp fails in bursts, with an arc crackle on every
// dip of its light; the arch lamps stay steady because they guide the player. A line motor at the side
// wall tries to turn over now and then, groans and dies.
public sealed class Neglect : MonoBehaviour {
    public int Dips,Crackles,Stalls;
    public Light Lamp;
    static readonly Vector3 FailingLamp=new Vector3(-6,2.26f,-7.43f),Motor=new Vector3(13.3f,1.2f,3);
    Renderer halo;
    float baseIntensity,nextBurst,nextStall,dipEnds=-1;
    int dipsLeft;
    AudioSource crackle,motor;
    public AudioSource[] Emitters=>new[]{crackle,motor};

    static AudioSource Emitter(string name,string clip,Vector3 at,float min,float max,float volume){
        var s=new GameObject(name).AddComponent<AudioSource>();
        s.transform.position=at;s.clip=Resources.Load<AudioClip>("Audio/"+clip);
        if(!s.clip)Debug.LogError("Missing audio clip Audio/"+clip);
        s.playOnAwake=false;s.spatialBlend=1;s.dopplerLevel=0;
        AudioLevels.Fade(s,min,max);
        AudioLevels.Tag(s,Bus.World,volume);
        return s;
    }
    void Start(){
        float best=float.MaxValue;
        foreach(var l in FindObjectsByType<Light>(FindObjectsSortMode.None)){
            if(l.name!="Amber")continue;
            float d=(l.transform.position-FailingLamp).sqrMagnitude;
            if(d<best){best=d;Lamp=l;}
        }
        if(Lamp){
            baseIntensity=Lamp.intensity;
            best=1;
            foreach(var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                if(r.name=="Halo"&&(r.transform.position-Lamp.transform.position).sqrMagnitude<best){best=(r.transform.position-Lamp.transform.position).sqrMagnitude;halo=r;}
            crackle=Emitter("Failing lamp","lamp_crackle",Lamp.transform.position,1,12,.6f);
        }
        motor=Emitter("Stalled motor","motor_stall",Motor,3,30,.85f);
        nextBurst=Time.time+Random.Range(3f,9f);
        nextStall=Time.time+Random.Range(25f,45f);
    }
    void Update(){
        if(Lamp){
            if(dipEnds>0&&Time.time>=dipEnds){
                Lamp.intensity=baseIntensity;if(halo)halo.enabled=true;dipEnds=-1;
                if(dipsLeft>0)nextBurst=Time.time+Random.Range(.03f,.18f); // the next dip in this burst
                else nextBurst=Time.time+Random.Range(3f,9f);
            }
            if(dipEnds<0&&Time.time>=nextBurst){
                if(dipsLeft==0)dipsLeft=Random.Range(2,6);
                dipsLeft--;Dips++;
                Lamp.intensity=baseIntensity*Random.Range(.15f,.4f);if(halo)halo.enabled=false;
                dipEnds=Time.time+Random.Range(.04f,.12f);
                crackle.pitch=Random.Range(.92f,1.1f);crackle.PlayOneShot(crackle.clip);Crackles++;
            }
        }
        if(Time.time>=nextStall){
            motor.PlayOneShot(motor.clip);Stalls++;
            nextStall=Time.time+Random.Range(25f,45f);
        }
    }
}

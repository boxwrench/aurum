using System.Collections.Generic;
using UnityEngine;

// The weight of every step. A footfall sounds on the frame a boot comes back down: its height above
// the actor root drops to its floor after lifting clear. The same rule catches walking, running and the
// planted steps of a turn in place, and stays silent while BX-77 stands still. Armour shifts every third
// step, when he stops and when he starts to turn; the blade's draw and stow follow the accepted Courtyard state.
[DefaultExecutionOrder(100)]
public sealed class Footfalls : MonoBehaviour {
    public int Steps,LeftSteps,TurnSteps;
    public readonly List<float> StepTimes=new List<float>(),StepSpeeds=new List<float>();
    public readonly List<int> StepSides=new List<int>(); // 0 = left, 1 = right
    public event System.Action<int> Stepped;
    const float Lift=.03f,Land=.012f,FloorLeak=.02f;
    readonly Transform[] boots=new Transform[2];
    readonly float[] floor=new float[2];
    readonly bool[] lifted=new bool[2];
    CharacterController motor;
    Courtyard player;
    AudioClip[] foot,armour;
    AudioClip draw,stow;
    readonly AudioSource[] pool=new AudioSource[6];
    int next,lastFoot=-1,lastArmour=-1;
    float lastYaw,turnUntil;
    bool moving,drawn,started;

    void Start(){
        foreach(var t in GetComponentsInChildren<Transform>()){
            if(t.name=="Boot.L")boots[0]=t;
            if(t.name=="Boot.R")boots[1]=t;
        }
        motor=GetComponent<CharacterController>();
        player=GetComponent<Courtyard>();
        foot=Resources.LoadAll<AudioClip>("Audio/foot");
        armour=Resources.LoadAll<AudioClip>("Audio/armour");
        draw=Resources.Load<AudioClip>("Audio/draw/draw");
        stow=Resources.Load<AudioClip>("Audio/draw/stow");
        if(foot.Length==0||armour.Length==0||!draw||!stow)Debug.LogError("Missing footfall, armour or draw clips under Resources/Audio");
        for(int i=0;i<pool.Length;i++){
            var s=new GameObject("Footfall "+i).AddComponent<AudioSource>();
            s.transform.SetParent(transform,false);
            s.playOnAwake=false;s.spatialBlend=1;s.rolloffMode=AudioRolloffMode.Logarithmic;
            s.minDistance=4;s.maxDistance=40;s.dopplerLevel=0; // mass carries: full weight out to the camera
            AudioLevels.Tag(s,Bus.Steps,1);
            pool[i]=s;
        }
        lastYaw=transform.eulerAngles.y;
    }
    static int Pick(AudioClip[] set,ref int last){
        int i=Random.Range(0,set.Length);
        if(set.Length>1&&i==last)i=(i+1+Random.Range(0,set.Length-1))%set.Length;
        return last=i;
    }
    void Play(AudioClip clip,Vector3 at,float volume,float pitch){
        if(!clip)return;
        var s=pool[next];next=(next+1)%pool.Length;
        s.transform.position=at;s.pitch=pitch;s.PlayOneShot(clip,volume);
    }
    void Shift(Vector3 at,float volume){
        if(armour.Length>0)Play(armour[Pick(armour,ref lastArmour)],at,volume,Random.Range(.97f,1.03f));
    }
    void LateUpdate(){
        float dt=Mathf.Max(Time.deltaTime,1e-4f);
        float speed=motor?Vector3.ProjectOnPlane(motor.velocity,Vector3.up).magnitude:0;
        float yaw=transform.eulerAngles.y;
        float yawRate=Mathf.Abs(Mathf.DeltaAngle(lastYaw,yaw))/dt;
        lastYaw=yaw;
        var chest=transform.position+Vector3.up*1.3f;
        if(yawRate>60&&speed<.05f){
            if(Time.time>turnUntil)Shift(chest,.8f);
            turnUntil=Time.time+.6f;
        }
        if(speed>.3f)moving=true;
        else if(moving&&speed<.05f){moving=false;Shift(chest,.9f);}
        if(player&&drawn!=player.DrawActive){drawn=player.DrawActive;Play(drawn?draw:stow,chest,1,1);}

        for(int i=0;i<2;i++){
            if(!boots[i])continue;
            float h=boots[i].position.y-transform.position.y;
            if(!started)floor[i]=h;
            floor[i]=Mathf.Min(floor[i]+FloorLeak*dt,h);
            if(h>floor[i]+Lift)lifted[i]=true;
            else if(lifted[i]&&h<floor[i]+Land){lifted[i]=false;Step(i,speed);}
        }
        started=true;
    }
    void Step(int side,float speed){
        bool turning=Time.time<turnUntil;
        Steps++;if(side==0)LeftSteps++;if(turning)TurnSteps++;
        if(AudioBoot.Check){StepTimes.Add(Time.time);StepSpeeds.Add(speed);StepSides.Add(side);}
        float pace=Mathf.Clamp01(speed/Courtyard.Charge);
        float volume=turning?.8f:Mathf.Lerp(.75f,1,pace);
        float pitch=Random.Range(.97f,1.03f)+(speed>Courtyard.March+.1f?.03f:0);
        Play(foot[Pick(foot,ref lastFoot)],boots[side].position,volume,pitch);
        if(Steps%3==2)Shift(transform.position+Vector3.up*1.3f,.55f*volume);
        Stepped?.Invoke(side);
    }
}

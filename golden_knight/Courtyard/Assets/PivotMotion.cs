using System.Linq;
using UnityEngine;

// Procedural overlay on the V7 rest pose. All leg targets are in world metres.
sealed class PivotMotion {
    readonly Transform root, pelvis, chest;
    float lean, previousSpeed, fabric;
    readonly Transform[] cape;
    readonly Leg[] legs;
    readonly float[] trail=new float[3];
    Quaternion start;
    float arc, elapsed, duration, section, lastYaw;
    int pairs;
    public bool Busy => elapsed < duration;

    sealed class Leg {
        readonly Transform thigh, shin, boot;
        readonly Vector3 rest;
        readonly Quaternion sole;
        public Leg(Transform root, Transform[] bones, string suffix){
            thigh=bones.First(t=>t.name=="Thigh"+suffix);
            shin=bones.First(t=>t.name=="Shin"+suffix);
            boot=bones.First(t=>t.name=="Boot"+suffix);
            rest=root.InverseTransformPoint(boot.position);
            sole=Quaternion.Inverse(root.rotation)*boot.rotation;
        }
        public float Side => Mathf.Sign(rest.x);
        public void Place(Transform root, Quaternion facing, float lift){
            Vector3 goal=root.position+facing*rest+Vector3.up*lift;
            Vector3 line=goal-thigh.position;
            float a=(shin.position-thigh.position).magnitude,b=(boot.position-shin.position).magnitude;
            float d=Mathf.Clamp(line.magnitude,Mathf.Abs(a-b)+.001f,a+b-.001f);
            float reach=(d*d+a*a-b*b)/(2*d);
            Vector3 pole=Vector3.ProjectOnPlane(root.forward+root.right*Side*.12f,line).normalized;
            Vector3 knee=thigh.position+line.normalized*reach+pole*Mathf.Sqrt(Mathf.Max(0,a*a-reach*reach));
            thigh.rotation=Quaternion.FromToRotation(shin.position-thigh.position,knee-thigh.position)*thigh.rotation;
            shin.rotation=Quaternion.FromToRotation(boot.position-shin.position,goal-shin.position)*shin.rotation;
            boot.rotation=facing*sole;
        }
    }

    public PivotMotion(Transform actor,Transform knight){
        root=actor;
        var bones=knight.GetComponentsInChildren<Transform>();
        chest=bones.First(t=>t.name=="Chest");
        pelvis=bones.First(t=>t.name=="Pelvis");
        cape=Enumerable.Range(0,3).Select(i=>bones.First(t=>t.name=="Cape"+i)).ToArray();
        legs=new[]{new Leg(root,bones,".L"),new Leg(root,bones,".R")};
        lastYaw=root.eulerAngles.y;
    }

    public void Begin(float turn){
        start=root.rotation;
        arc=turn;
        pairs=Mathf.Abs(turn)>110?2:1;
        elapsed=0;
        duration=.48f*pairs;
    }
    Quaternion Bearing(float u)=>Quaternion.AngleAxis(arc*u/pairs,Vector3.up)*start;
    public void Advance(float dt){
        elapsed=Mathf.Min(elapsed+dt,duration);
        section=elapsed/duration*pairs;
        root.rotation=Bearing(Mathf.Floor(section)+Mathf.SmoothStep(0,1,section%1));
    }
    public void Pose(float dt,bool free,float speed){
        float yaw=root.eulerAngles.y;
        float flow=Mathf.Clamp(Mathf.DeltaAngle(lastYaw,yaw)/Mathf.Max(.001f,dt),-300,300);
        lastYaw=yaw;
        if(!free){System.Array.Clear(trail,0,3);lean=previousSpeed=fabric=0;return;}
        // Pitch above the hips so weight transfer leaves the support foot alone.
        float acceleration=Mathf.Clamp((speed-previousSpeed)/Mathf.Max(dt,.001f),-7,5);
        previousSpeed=speed;
        float target=1.2f*speed+Mathf.Max(0,acceleration)*.55f;
        lean=Mathf.Lerp(lean,target,1-Mathf.Exp(-dt*(target>lean?12:6)));
        chest.rotation=Quaternion.AngleAxis(lean,root.right)*chest.rotation;
        fabric=Mathf.Lerp(fabric,speed*2,1-Mathf.Exp(-dt*4));
        cape[0].rotation=Quaternion.AngleAxis(fabric-lean,root.right)*cape[0].rotation;
        // Each lower link catches up slightly later than the one above it.
        for(int i=0;i<3;i++){
            trail[i]=Mathf.Lerp(trail[i],i==0?flow:trail[i-1],1-Mathf.Exp(-dt*12));
            cape[i].rotation=Quaternion.AngleAxis(-trail[i]*.018f,Vector3.up)*cape[i].rotation;
        }
        if(!Busy)return;
        float t=section%1;
        float load=Mathf.Sin(t*Mathf.PI*2);
        pelvis.position-=root.right*(Mathf.Sign(arc)*load*.034f)+Vector3.up*(Mathf.Abs(load)*.028f+Mathf.Sin(t*Mathf.PI)*.036f);
        foreach(var leg in legs){
            // Both soles rest through the transfer, even between sampled frames.
            float stride=Mathf.Clamp01((t-(leg.Side==Mathf.Sign(arc)?0:.55f))/.45f);
            leg.Place(root,Bearing(Mathf.Floor(section)+Mathf.SmoothStep(0,1,stride)),.079f*Mathf.Sin(Mathf.PI*stride));
        }
    }
}

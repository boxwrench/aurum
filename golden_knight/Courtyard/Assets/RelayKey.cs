using UnityEngine;
using System.Linq;
using System.Collections.Generic;

// One rigid, folding transponder on the original handoff socket.
sealed class RelayKey {
    readonly Transform hero,socket,body;
    readonly Material core;
    readonly Mesh mesh;
    readonly Material[] materials;
    float shot=-1;
    public bool Playing=>shot>=0;
    public RelayKey(Transform player,Transform model){
        hero=player;
        socket=model.GetComponentsInChildren<Transform>().First(t=>t.name=="Prop");
        body=new GameObject("BX-77 • Relay key").transform;
        body.SetParent(hero,false);
        Material Finish(Color c,float metal){
            var m=new Material(Resources.Load<Shader>("LoreCel"));
            m.color=c;m.SetFloat("_Metal",metal);return m;
        }
        core=Finish(Color.red,0);
        materials=new[]{Finish(new Color(.59f,.32f,.1f),.86f),Finish(new Color(.08f,.095f,.12f),.8f),core};
        var primitive=GameObject.CreatePrimitive(PrimitiveType.Cube);
        primitive.SetActive(false);
        var cube=primitive.GetComponent<MeshFilter>().sharedMesh;
        Object.Destroy(primitive);
        var groups=new List<CombineInstance>[3];
        for(int i=0;i<3;i++)groups[i]=new List<CombineInstance>();
        void Block(int i,float x,float y,float z,float w,float h,float d,float a=0){
            groups[i].Add(new CombineInstance{mesh=cube,transform=Matrix4x4.TRS(new Vector3(x,y,z),Quaternion.Euler(0,0,a),new Vector3(w,h,d))});
        }
        Block(1,0,0,0,.043f,.196f,.047f);
        foreach(int side in new[]{-1,1}){
            Block(0,0,side*.083f,0,.061f,.021f,.068f);
            Block(0,side*.034f,.11f,0,.028f,.085f,.045f,side*-26);
        }
        for(int i=0;i<6;i++){
            float a=60*i*Mathf.Deg2Rad;
            void Rim(int slot,float r,float width,float depth){
                Block(slot,r*Mathf.Cos(a),.212f+r*Mathf.Sin(a),0,width,r*1.18f,depth,i*60);
            }
            Rim(0,.085f,.021f,.056f);
            Rim(1,.069f,.012f,.049f);
            Rim(2,.059f,.009f,.04f);
        }
        for(int k=-1;k<=1;k++)Block(2,k*.021f,.212f,0,.009f,k==0?.084f:.052f,.016f);
        mesh=new Mesh();
        var chunks=groups.Select(g=>{var m=new Mesh();m.CombineMeshes(g.ToArray());return new CombineInstance{mesh=m};}).ToArray();
        mesh.CombineMeshes(chunks,false,false);
        foreach(var item in chunks)Object.Destroy(item.mesh);
        body.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        body.gameObject.AddComponent<MeshRenderer>().sharedMaterials=materials;
    }
    public void Pose(float progress,int records,bool linked){
        float opened=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.39f,.85f,progress));
        body.position=socket.position;
        body.rotation=hero.rotation*Quaternion.Euler(0,Mathf.Lerp(0,24,opened),0);
        body.localScale=new Vector3(.72f+.28f*opened,.36f+.64f*opened,.85f);
        core.color=linked?new Color(1,.009f,.001f):new Color(1,.35f,.025f);
        core.SetFloat("_Emit",linked?4:records==3?2:.4f);
    }
    public void StartShot(){shot=0;}
    public bool Direct(Camera cam,bool skip){
        if(!Playing)return false;
        shot+=Time.deltaTime;
        if(!skip&&shot<3.1f){
            float t=Mathf.SmoothStep(0,1,shot/1.82f);
            var subject=body.position+Vector3.up*.21f;
            Vector3 eye=subject+hero.right*(-.17f+.21f*t)+hero.forward*(.83f+.26f*t)+Vector3.up*(.12f+.07f*t);
            var aim=Vector3.Lerp(subject,hero.position+Vector3.up*1.43f,.42f+.32f*t);
            if(shot>=1.82f){
                float close=Mathf.SmoothStep(0,1,(shot-1.82f)/1.28f);
                eye=hero.position+new Vector3(.86f,1.52f,-.93f+.32f*close);
                aim=Vector3.Lerp(body.position+Vector3.up*.22f,new Vector3(0,2.96f,27.9f),.39f+.39f*close);
            }
            if(!Physics.Linecast(aim,eye,1<<8)){
                cam.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));
                return false;
            }
        }
        shot=-1;
        return true;
    }
    public void Dispose(){
        Object.Destroy(mesh);
        foreach(var m in materials)Object.Destroy(m);
    }
}

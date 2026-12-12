using UnityEngine;
using System.Linq;
using System.Collections.Generic;

// The altar tool has its own world-space pickup and never replaces the V7 accessory.
sealed class RelayKey {
    readonly Transform hero,body;
    readonly Material core;
    readonly Mesh mesh;
    readonly Material[] materials;
    float shot=-1;
    public bool Playing=>shot>=0;
    public RelayKey(Transform player){
        hero=player;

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
        // Open jaw above a recessed illuminated handle and a closed hexagonal ring.
        Block(0,0,0,0,.067f,.35f,.041f);
        Block(1,0,0,0,.048f,.29f,.046f);
        foreach(float y in new[]{-.14f,.14f}){
            Block(0,0,y,0,.077f,.041f,.053f);
            Block(1,0,y,0,.031f,.025f,.056f,45);
            Block(2,0,y,0,.012f,.012f,.058f,45);
        }
        Block(2,0,0,0,.011f,.235f,.049f);
        for(int k=-2;k<=2;k++)Block(1,0,k*.043f,0,.072f,.009f,.048f);
        foreach(int s in new[]{-1,1}){
            Block(0,s*.038f,.184f,0,.047f,.105f,.051f,-s*40);
            Block(0,s*.076f,.243f,0,.047f,.092f,.052f,-s*9);
            Block(1,s*.078f,.267f,0,.052f,.035f,.055f,-s*9);
            Block(2,s*.075f,.247f,0,.049f,.007f,.056f,-s*9);
        }
        for(int i=0;i<6;i++){
            float a=60*i*Mathf.Deg2Rad;
            void Rim(int slot,float r,float width,float depth){
                Block(slot,r*Mathf.Cos(a),-.222f+r*Mathf.Sin(a),0,width,r*1.18f,depth,i*60);
            }
            Rim(0,.078f,.027f,.056f);
            Rim(1,.062f,.012f,.049f);
            Rim(2,.052f,.009f,.04f);
        }
        mesh=new Mesh();
        var chunks=groups.Select(g=>{var m=new Mesh();m.CombineMeshes(g.ToArray());return new CombineInstance{mesh=m};}).ToArray();
        mesh.CombineMeshes(chunks,false,false);
        foreach(var item in chunks)Object.Destroy(item.mesh);
        body.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        body.gameObject.AddComponent<MeshRenderer>().sharedMaterials=materials;
    }
    float transfer;
    public void Pose(bool acquired,bool linked){
        transfer=Mathf.MoveTowards(transfer,acquired?1:0,Time.deltaTime*1.75f);
        var pedestal=RelaySignal.Altar+Vector3.up*(1.55f+.028f*Mathf.Sin(Time.time*2));
        var belt=hero.position+hero.right*.245f+hero.forward*.134f+Vector3.up*.9f;
        float u=Mathf.SmoothStep(0,1,transfer);
        var focus=hero.position+hero.right*.32f+hero.forward*.55f+Vector3.up*1.34f;
        body.position=Playing?focus:Vector3.Lerp(pedestal,belt,u)+Vector3.up*Mathf.Sin(u*Mathf.PI)*.27f;
        body.rotation=Playing?hero.rotation*Quaternion.Euler(0,-10,-14):
            Quaternion.Slerp(Quaternion.Euler(0,25,12),hero.rotation*Quaternion.Euler(0,56,-12),u);
        body.localScale=Vector3.one*(Playing?1.05f:Mathf.Lerp(1.37f,.6f,u));
        core.color=linked?new Color(1,.009f,.001f):new Color(1,.35f,.025f);
        core.SetFloat("_Emit",Playing?4:2);
        bool visible=!linked||Playing;
        if(body.gameObject.activeSelf!=visible)body.gameObject.SetActive(visible);
    }
    public void StartShot(){shot=0;}
    public bool Direct(Camera cam,bool skip){
        if(!Playing)return false;
        shot+=Time.deltaTime;
        if(!skip&&shot<3.1f){
            float t=Mathf.SmoothStep(0,1,shot/1.82f);
            var subject=body.position;
            Vector3 eye=subject+hero.right*(-.17f+.21f*t)+hero.forward*(.83f+.26f*t)+Vector3.up*(.12f+.07f*t);
            var aim=Vector3.Lerp(subject,hero.position+Vector3.up*1.43f,.42f+.32f*t);
            if(shot>=1.82f){
                float close=Mathf.SmoothStep(0,1,(shot-1.82f)/1.28f);
                eye=hero.position+new Vector3(.86f,1.52f,-.93f+.32f*close);
                aim=Vector3.Lerp(body.position,new Vector3(0,2.96f,27.9f),.39f+.39f*close);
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

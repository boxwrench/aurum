using UnityEngine;
using System.Linq;
using System.Collections.Generic;

// The relay imprint lives on the animated V7 accessory.
sealed class RelayKey {
    readonly Transform hero,body;
    readonly Material core;
    readonly Mesh mesh,skinCopy;
    readonly Material[] materials;
    float shot=-1;
    public bool Playing=>shot>=0;
    public RelayKey(Transform player){
        hero=player;

        var skin=hero.GetComponentsInChildren<SkinnedMeshRenderer>().First(r=>r.bones.Any(b=>b&&b.name=="Prop"));
        var bones=skin.bones;
        int socket=System.Array.FindIndex(bones,b=>b&&b.name=="Prop");
        // Local V7 bind axes. Remove the original solid cap on a private copy.
        var up=new Vector3(.235f,1,.722f).normalized;
        var normal=Vector3.Cross(new Vector3(1,0,.25f),up).normalized;
        skinCopy=Object.Instantiate(skin.sharedMesh);
        var bind=skinCopy.bindposes[socket];
        var weights=skinCopy.boneWeights;
        var vertices=skinCopy.vertices;
        bool Cap(int i)=>weights[i].boneIndex0==socket&&Vector3.Dot(bind.MultiplyPoint3x4(vertices[i]),up)>.00081f;
        for(int j=0;j<skinCopy.subMeshCount;j++){
            var faces=skinCopy.GetTriangles(j);
            var keep=new List<int>(faces.Length);
            for(int t=0;t<faces.Length;t+=3){
                if(Cap(faces[t])||Cap(faces[t+1])||Cap(faces[t+2]))continue;
                keep.Add(faces[t]);keep.Add(faces[t+1]);keep.Add(faces[t+2]);
            }
            skinCopy.SetTriangles(keep,j,false);
        }
        skin.sharedMesh=skinCopy;
        body=new GameObject("BX-77 • Keeper seal").transform;
        body.SetParent(bones[socket],false);
        body.localRotation=Quaternion.LookRotation(normal,up);
        body.localScale=Vector3.one/bones[socket].lossyScale.x;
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
        // Faceted bronze surround, dark bevel and inset signal.
        Block(0,0,.079f,0,.037f,.018f,.032f);
        for(int i=0;i<6;i++){
            float a=60*i*Mathf.Deg2Rad;
            void Rim(int slot,float r,float w,float d){
                Block(slot,r*Mathf.Cos(a),.113f+r*Mathf.Sin(a),0,w,r*1.16f,d,i*60);
            }
            Rim(0,.032f,.012f,.025f);
            Rim(1,.026f,.005f,.027f);
            Rim(2,.023f,.003f,.022f);
        }
        foreach(int side in new[]{-1,1}){
            Block(0,side*.048f,-.078f,0,.062f,.022f,.028f,-side*18);
            Block(0,side*.078f,-.101f,0,.025f,.047f,.027f,side*22);
            Block(1,side*.087f,-.124f,0,.026f,.018f,.029f,side*12);
            Block(0,side*.089f,-.133f,0,.025f,.006f,.031f,side*12);
            Block(2,side*.071f,-.089f,0,.009f,.009f,.03f,45);
        }
        mesh=new Mesh();
        var chunks=groups.Select(g=>{var m=new Mesh();m.CombineMeshes(g.ToArray());return new CombineInstance{mesh=m};}).ToArray();
        mesh.CombineMeshes(chunks,false,false);
        foreach(var item in chunks)Object.Destroy(item.mesh);
        body.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        body.gameObject.AddComponent<MeshRenderer>().sharedMaterials=materials;
    }
    public void Pose(bool acquired,bool linked){
        core.color=linked?new Color(.88f,.014f,.003f):new Color(.74f,.39f,.09f);
        core.SetFloat("_Emit",Playing?3:acquired?1:0);
    }
    public void StartShot(){shot=0;}
    public bool Direct(Camera cam,bool skip){
        if(!Playing)return false;
        shot+=Time.deltaTime;
        if(!skip&&shot<3.1f){
            float t=Mathf.SmoothStep(0,1,shot/1.82f);
            var subject=body.position+body.up*.063f;
            Vector3 eye=subject+hero.right*(-.36f-.12f*t)+hero.forward*(.39f+.28f*t)+Vector3.up*(.14f+.17f*t);
            var aim=Vector3.Lerp(subject,hero.position+Vector3.up*1.43f,.035f+.48f*t);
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
        Object.Destroy(skinCopy);
        foreach(var m in materials)Object.Destroy(m);
    }
}

using UnityEngine;
using System.Collections.Generic;

// Keep the Rain materials intact so an artist can compare the same pose with L.
[RequireComponent(typeof(Camera))]
public sealed class LorePalette : MonoBehaviour {
    readonly List<(Renderer renderer, Material[] rain, Material[] lore)> variants = new();
    readonly List<Material> created = new();
    Camera view;
    Transform hero, optic, helm;
    Material floor;
    Shader originalFloor, loreFloor;
    public bool Active => active;
    Color oldSky;
    Material post;
    bool active;
    static readonly Dictionary<string,Color> Colors = new(){
        {"Gold",new Color(.73f,.435f,.15f)}, {"Silver",new Color(.52f,.60f,.67f)},
        {"Champagne",new Color(.55f,.435f,.30f)}, {"Gunmetal",new Color(.065f,.09f,.115f)},
        {"Joint",new Color(.015f,.02f,.024f)}, {"Mantle",new Color(.026f,.034f,.047f)},
        {"Visor",new Color(.001f,.001f,.002f)}, {"Optic",Color.red},{"Red falloff",new Color(.4f,0,0)}
    };

    public void Install(Transform character,Texture2D weave){
        hero=character;view=GetComponent<Camera>();oldSky=view.backgroundColor;
        foreach(var bone in hero.GetComponentsInChildren<Transform>()){
            if(bone.name=="Optic")optic=bone;
            if(bone.name=="Helm")helm=bone;
        }
        floor=view.GetComponent<Storm>().floor;
        originalFloor=floor.shader;
        loreFloor=Resources.Load<Shader>("LorePlates");
        var shader=Resources.Load<Shader>("LoreCel");
        post=new Material(Resources.Load<Shader>("LoreGlow"));
        foreach(var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None)){
            bool armor=r.transform.IsChildOf(character);
            var original=r.sharedMaterials;
            var replacement=(Material[])original.Clone();
            bool changed=false;
            for(int j=0;j<original.Length;j++){
                var src=original[j];
                if(!src)continue;
                bool wall=src.shader.name=="Foundry/Patina";
                if(!armor&&!wall)continue;
                var name=src.name.Replace(" (Instance)","");
                var m=new Material(shader){name="Lore "+name};
                created.Add(m);changed=true;
                m.SetFloat("_Architecture",wall?1:0);
                if(wall){
                    m.color=Color.Lerp(new Color(.07f,.075f,.08f),src.color*.5f,.39f);
                }else{
                    m.color=Colors.TryGetValue(name,out var baseColor)?baseColor:src.color;
                    m.SetFloat("_Metal",src.HasProperty("_Metallic")?src.GetFloat("_Metallic"):0);
                    if(name=="Mantle"){m.mainTexture=weave;m.SetFloat("_Cloth",1);}
                    if(name=="Optic"||name=="Red falloff")m.SetFloat("_Emit",name=="Optic"?6:1.5f);
                }
                replacement[j]=m;
            }
            if(changed)variants.Add((r,original,replacement));
        }
        Apply(true);
    }
    public void Apply(bool enable){
        active=enable;
        if(active)view.depthTextureMode|=DepthTextureMode.DepthNormals;
        floor.shader=active?loreFloor:originalFloor;
        foreach(var item in variants)if(item.renderer)item.renderer.sharedMaterials=active?item.lore:item.rain;
        view.backgroundColor=active?new Color(.106f,.116f,.139f):oldSky;
        Debug.Log("Foundry palette: "+(active?"Lore v3":"Rain"));
    }
    void LateUpdate(){Shader.SetGlobalVector("_HeroPos",hero.position);}
    void Update(){if(Input.GetKeyDown(KeyCode.L))Apply(!active);}
    void OnRenderImage(RenderTexture source,RenderTexture destination){
        if(!active||!post){Graphics.Blit(source,destination);return;}
        Vector4 lens=Vector4.zero;
        if(optic&&helm){
            Vector3 screen=view.WorldToViewportPoint(optic.position);
            Vector3 facing=Vector3.ProjectOnPlane(optic.position-helm.position,Vector3.up).normalized;
            Vector3 toward=(view.transform.position-optic.position).normalized;
            if(screen.z>0 && Vector3.Dot(facing,toward)>.56f &&
                !Physics.Linecast(view.transform.position,optic.position,1<<8)){
                lens=new Vector4(screen.x,screen.y,Mathf.Clamp(4/screen.z,.8f,3),1);
            }
        }
        post.SetVector("_Lens",lens);
        // Line half-width in texels scales with height: about 1.4 px lines at 900p, like the lookdev frames.
        post.SetVector("_Ink",new Vector4(Mathf.Max(.6f,source.height/1440f*1.1f),.92f,7,26));
        int w=Mathf.Max(1,source.width/4),h=Mathf.Max(1,source.height/4);
        var a=RenderTexture.GetTemporary(w,h,0);var b=RenderTexture.GetTemporary(w,h,0);
        a.filterMode=b.filterMode=FilterMode.Bilinear;
        Graphics.Blit(source,a,post,0);
        Graphics.Blit(a,b,post,1);
        Graphics.Blit(b,a,post,1);
        post.SetTexture("_Bloom",a);
        Graphics.Blit(source,destination,post,2);
        RenderTexture.ReleaseTemporary(a);RenderTexture.ReleaseTemporary(b);
    }
    void OnDestroy(){foreach(var m in created)Destroy(m);if(post)Destroy(post);}
}

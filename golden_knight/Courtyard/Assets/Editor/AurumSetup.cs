using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;
using System;
using UnityEngine.SceneManagement;
public class AurumSetup : AssetPostprocessor {
 const string ScenePath="Assets/Foundry.unity";
 // Preserve the V7 source and its animation socket. The runtime supplies the relay key.
 public override uint GetVersion()=>2;
 void OnPostprocessModel(GameObject model){
  if(assetPath!="Assets/Knight/Aurum.fbx")return;
  foreach(var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>()){
   int socket=Array.FindIndex(skin.bones,b=>b&&b.name=="Prop");
   if(socket<0)continue;
   Mesh mesh=skin.sharedMesh;
   var weights=mesh.boneWeights;
   for(int j=0;j<mesh.subMeshCount;j++){
    var faces=mesh.GetTriangles(j);
    var kept=new System.Collections.Generic.List<int>();
    for(int t=0;t<faces.Length;t+=3){
     if(weights[faces[t]].boneIndex0==socket)continue;
     kept.Add(faces[t]);kept.Add(faces[t+1]);kept.Add(faces[t+2]);
    }
    mesh.SetTriangles(kept,j,false);
   }
  }
 }
 void OnPreprocessModel(){
  if(!assetPath.StartsWith("Assets/Knight/"))return;
  var m=(ModelImporter)assetImporter;
  m.animationType=ModelImporterAnimationType.Generic;m.importAnimation=true;
  m.optimizeGameObjects=false;m.importCameras=false;m.importLights=false;
 }
 [InitializeOnLoadMethod] static void Schedule(){
  if(!Application.isBatchMode) EditorApplication.delayCall+=()=>{
   if(!System.IO.File.Exists(ScenePath)&&!EditorApplication.isPlayingOrWillChangePlaymode&&SceneManager.GetActiveScene().path==""&&!SceneManager.GetActiveScene().isDirty)Create();
  };
 }
 static AnimationClip Clip(string path,string suffix){
  return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().First(a=>a.name.EndsWith(suffix,StringComparison.OrdinalIgnoreCase)&&!a.name.StartsWith("__preview__"));
 }
 static GameObject Check(string name,int expected){
  var path="Assets/Knight/"+name+".fbx";
  var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);
  var skin=model.GetComponentInChildren<SkinnedMeshRenderer>();
  if(!skin||skin.bones.Length<expected||!Clip(path,"Scan")||!Clip(path,"Draw"))throw new Exception("Incomplete import "+path);
  Debug.Log(name+" imported bones "+skin.bones.Length+" height "+skin.bounds.size.y);
  return model;
 }
 [MenuItem("Aurum/Create test scene")]
 public static void Create(){
  if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  Check("Baseline",21);
  const string file="Assets/Knight/Aurum.fbx";
  var model=Check("Aurum",39);
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var hero=new GameObject("Aurum").AddComponent<Courtyard>();hero.transform.position=new Vector3(0,0,-10);
  hero.weave=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Knight/Weave.png");
  hero.model=model;hero.idle=Clip(file,"Scan");hero.draw=Clip(file,"Draw");hero.walk=Clip(file,"Walk");hero.run=Clip(file,"Run");
  var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.gameObject.AddComponent<AudioListener>();
  EditorSceneManager.SaveScene(scene,ScenePath);
  EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
  Debug.Log("AURUM_SCENE_READY");
 }
}

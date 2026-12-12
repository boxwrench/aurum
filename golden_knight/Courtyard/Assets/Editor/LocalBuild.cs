using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
public static class LocalBuild {
 public static void Test(){
  EditorSceneManager.OpenScene("Assets/Foundry.unity");
  EditorApplication.EnterPlaymode();
 }
 public static void Linux(){
  PlayerSettings.companyName="Foundry";
  PlayerSettings.productName="Aurum";
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
  PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
  var r=BuildPipeline.BuildPlayer(new[]{"Assets/Foundry.unity"},"Build/Aurum.x86_64",BuildTarget.StandaloneLinux64,BuildOptions.None);
  Debug.Log("BUILD_RESULT "+r.summary.result);
  if(r.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}

using UnityEngine;
using System.Linq;
using System.Collections;
public class RouteCheck:MonoBehaviour{
 public static bool Active=>System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-aurumSmoke")>=0;
 static void Finish(int result){
 #if UNITY_EDITOR
 UnityEditor.EditorApplication.Exit(result);
 #else
 Application.Quit(result);
 #endif
 }
 IEnumerator Start(){
  Time.captureFramerate=30;
  yield return null;
  var all=GetComponentsInChildren<Transform>();
  Transform Bone(string n)=>all.First(t=>t.name==n);
  var foot=Bone("Boot.L");var eye=Bone("Optic");var head=Bone("Helm");
  Debug.Log($"POSE eye {eye.position} head {head.position} foot {foot.position} pelvis {Bone("Pelvis").position}");
  var prev=foot.position-transform.position;float delta=0;
  for(int i=0;i<102;i++){
   yield return null;
   delta=Mathf.Max(delta,Vector3.Distance(prev,foot.position-transform.position));
   #if !UNITY_EDITOR
   if(i==15||i==70||i==95){
    yield return new WaitForEndOfFrame();
    var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);tex.Apply();
    System.IO.File.WriteAllBytes("/tmp/aurum"+i+".png",tex.EncodeToPNG());
   }
   #endif
  }
  var ok=Camera.main.transform.position.z>transform.position.z&&delta>.12f&&transform.position.z> -6&&Mathf.Abs(transform.position.y)<.09f&&Vector3.Distance(Camera.main.transform.position,transform.position)<4.7f;
  Debug.Log($"PLAY_CHECK {ok} delta {delta} at {transform.position} camera {Camera.main.transform.position}");
  Finish(ok?0:2);
 }
}

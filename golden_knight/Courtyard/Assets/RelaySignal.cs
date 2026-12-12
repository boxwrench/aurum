using UnityEngine;

public sealed class RelaySignal : MonoBehaviour {
 public Transform hero;
 public Material carrier;
 public float Response {get;private set;}
 void Update(){
  float distance=Vector2.Distance(new Vector2(hero.position.x,hero.position.z),new Vector2(0,28));
  Response=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(4,11,distance));
  float pulse=.84f+.16f*Mathf.Cos(Time.time*2.5f);
  carrier.color=Color.Lerp(new Color(.22f,.03f,.016f),Color.red,Response);
  carrier.SetColor("_EmissionColor",new Color(1,.013f,.004f)*(.25f+Response*5*pulse));
 }
}

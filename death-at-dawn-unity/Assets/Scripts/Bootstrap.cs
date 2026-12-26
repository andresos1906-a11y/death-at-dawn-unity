
using UnityEngine;
public class Bootstrap : MonoBehaviour {
  Transform player; Camera cam; float yaw=0, pitch=12; float genProgress=0; bool repairing;
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
  static void Init(){ var g=new GameObject("Bootstrap"); g.AddComponent<Bootstrap>(); }
  Material Mat(Color c){ var m=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard")); m.color=c; return m; }
  GameObject Box(string n,Vector3 p,Vector3 s,Color c){ var o=GameObject.CreatePrimitive(PrimitiveType.Cube); o.name=n; o.transform.position=p; o.transform.localScale=s; o.GetComponent<Renderer>().material=Mat(c); return o; }
  void Start(){
    RenderSettings.fog=true; RenderSettings.fogColor=new Color(.05f,.03f,.06f); RenderSettings.fogDensity=.035f;
    var moon=new GameObject("Moon"); var dl=moon.AddComponent<Light>(); dl.type=LightType.Directional; dl.color=new Color(.7f,.75f,1f); dl.intensity=1.2f; dl.shadows=LightShadows.Soft; moon.transform.rotation=Quaternion.Euler(50,-30,0);
    Box("Ground",new Vector3(0,-.5f,0),new Vector3(60,1,60),new Color(.12f,.16f,.1f));
    for(int i=0;i<24;i++){ float a=i*15*Mathf.Deg2Rad; Box("Tree",new Vector3(Mathf.Cos(a)*24,3,Mathf.Sin(a)*24),new Vector3(.6f,6,.6f),new Color(.08f,.12f,.07f)); }
    Box("Wall",new Vector3(-6,1.5f,4),new Vector3(8,3,.4f),new Color(.35f,.18f,.12f));
    Box("Pallet",new Vector3(5,1,2),new Vector3(.3f,2,3),new Color(.5f,.35f,.18f));
    var gen=Box("Generator",new Vector3(0,.8f,6),new Vector3(1.8f,1.6f,1.2f),new Color(.85f,.65f,.15f));
    var gl=new GameObject("GenLight"); gl.transform.position=new Vector3(0,2.4f,6); var l=gl.AddComponent<Light>(); l.color=Color.yellow; l.range=8; l.intensity=2;
    player=new GameObject("Player").transform; player.position=new Vector3(0,1,-4);
    var body=GameObject.CreatePrimitive(PrimitiveType.Capsule); body.transform.SetParent(player,false); body.GetComponent<Renderer>().material=Mat(new Color(.2f,.25f,.6f));
    player.gameObject.AddComponent<CharacterController>();
    cam=Camera.main; if(cam==null){ var cg=new GameObject("Main Camera"); cg.tag="MainCamera"; cam=cg.AddComponent<Camera>(); }
    cam.fieldOfView=62;
  }
  void Update(){
    // Touch: left half joystick, right half camera. Keyboard for testing.
    Vector2 move=new Vector2(Input.GetAxis("Horizontal"),Input.GetAxis("Vertical"));
    foreach(var t in Input.touches){ if(t.position.x<Screen.width/2) move=new Vector2((t.position.x-Screen.width*.22f)/120f,(t.position.y-Screen.height*.25f)/120f);
      else if(t.phase==TouchPhase.Moved){ yaw+=t.deltaPosition.x*.25f; pitch=Mathf.Clamp(pitch-t.deltaPosition.y*.2f,-10,45);} }
    if(Input.GetMouseButton(1)){ yaw+=Input.GetAxis("Mouse X")*3; pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*3,-10,45); }
    move=Vector2.ClampMagnitude(move,1);
    var fwd=Quaternion.Euler(0,yaw,0)*Vector3.forward; var right=Quaternion.Euler(0,yaw,0)*Vector3.right;
    var cc=player.GetComponent<CharacterController>(); cc.Move((right*move.x+fwd*move.y)*4.2f*Time.deltaTime+Vector3.down*2*Time.deltaTime);
    if(move.sqrMagnitude>.05f) player.rotation=Quaternion.Slerp(player.rotation,Quaternion.LookRotation(right*move.x+fwd*move.y),Time.deltaTime*10);
    repairing=Vector3.Distance(player.position,new Vector3(0,1,6))<2.6f && (Input.GetKey(KeyCode.E)||Input.touchCount>=3);
    if(repairing) genProgress=Mathf.Min(100,genProgress+Time.deltaTime*12);
    var target=player.position+Vector3.up*1.7f; var offset=Quaternion.Euler(pitch,yaw,0)*new Vector3(0,0,-6);
    cam.transform.position=target+offset; cam.transform.LookAt(target);
  }
  void OnGUI(){ GUI.Label(new Rect(20,20,700,40),"DEATH AT DAWN Unity prototype — Generador: "+genProgress.ToString("0")+"%"+(repairing?" reparando":"  Acércate y mantén E / 3 dedos")); }
}

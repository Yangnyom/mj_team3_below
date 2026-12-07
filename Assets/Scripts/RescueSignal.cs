using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class RescueSignal : MonoBehaviour {
    PlayerMovement_drone player;
    DroneHP hp;
    TMP_Text prompt;
    GameObject panel;
    bool sending, cleared;
    void Start() {
        SetupSummit();
        player = FindFirstObjectByType<PlayerMovement_drone>(); if (player == null) { enabled=false; return; } hp = player.GetComponent<DroneHP>();
        var canvasObject = new GameObject("Rescue UI",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 100;
        var scaler = canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(640,360);
        prompt = Label(canvasObject.transform,"Rescue prompt",new Vector2(0,-135),new Vector2(600,45),17); prompt.gameObject.SetActive(false);
        panel = new GameObject("Game Clear Panel",typeof(RectTransform),typeof(Image)); panel.transform.SetParent(canvasObject.transform,false);
        var rect = panel.GetComponent<RectTransform>(); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(.04f,.05f,.08f,.94f);
        Label(panel.transform,"Game clear",new Vector2(0,45),new Vector2(600,75),42).text = "GAME CLEAR";
        Label(panel.transform,"Signal sent",new Vector2(0,-12),new Vector2(600,45),19).text = "DISTRESS SIGNAL TRANSMITTED";
        Label(panel.transform,"Return",new Vector2(0,-85),new Vector2(600,45),17).text = "Press ENTER to return to title";
        panel.SetActive(false);
    }
    void SetupSummit() {
        var sr=GetComponent<SpriteRenderer>(); sr.sprite=LoadArt("Tower",new Vector2(.5f,0)); sr.transform.localScale=Vector3.one; sr.sortingOrder=20;
        var tower=sr.sprite; if(tower!=null) { float scale=10.8f/tower.bounds.size.y; var child=new GameObject("Tower Artwork"); child.transform.SetParent(transform,false); child.transform.localPosition=new Vector3(0,GroundY()-transform.position.y,0); child.transform.localScale=Vector3.one*scale; var r=child.AddComponent<SpriteRenderer>(); r.sprite=tower; r.sortingOrder=20; sr.enabled=false; }
        Barrier("Summit_Rubble_1","LowBarrier",-23f,4.5f,6.0f);
        Barrier("Summit_Rubble_2","HighBarrier",-31f,8.5f,6.0f);
        Barrier("Summit_Rubble_3","LowBarrier",-39f,5.4f,6.0f);
        Spawn("Zyra",-26.5f,26.6f); Spawn("Voidgrub",-34.5f,35.5f); Spawn("Zyra",-42.5f,26.6f);
    }
    Sprite LoadArt(string name,Vector2 pivot) { var tex=Resources.Load<Texture2D>("DronePolish/"+name); if(tex==null)return null; tex.filterMode=FilterMode.Point; return Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),pivot,100); }
    float GroundY() { var platform=GameObject.Find("Summit_RockPlatform"); var c=platform!=null?platform.GetComponent<Collider2D>():null; return c!=null?c.bounds.max.y-.04f:25.235f; }
    void Barrier(string name,string art,float x,float h,float w) { var old=GameObject.Find(name); if(old!=null)old.SetActive(false); var go=new GameObject(name+" New"); go.transform.position=new Vector3(x,GroundY(),-1); var r=go.AddComponent<SpriteRenderer>(); r.sprite=LoadArt(art,new Vector2(.5f,0)); r.sortingOrder=10; if(r.sprite!=null)go.transform.localScale=new Vector3(w/r.sprite.bounds.size.x,h/r.sprite.bounds.size.y,1); var c=go.AddComponent<BoxCollider2D>(); if(r.sprite!=null){c.size=r.sprite.bounds.size;c.offset=r.sprite.bounds.center;} }
    void Spawn(string name,float x,float y) { var source=GameObject.Find(name); if(source==null)return; var enemy=Instantiate(source,new Vector3(x,y,-3),source.transform.rotation); enemy.name="Summit "+name; var patrol=enemy.GetComponent<EnemyPatrol>(); if(patrol!=null)patrol.patrolDistance=1.0f; }
    TMP_Text Label(Transform parent,string name,Vector2 pos,Vector2 size,float fontSize) {
        var go = new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)); go.transform.SetParent(parent,false);
        var rect = go.GetComponent<RectTransform>(); rect.anchoredPosition = pos; rect.sizeDelta = size;
        var label = go.GetComponent<TextMeshProUGUI>(); label.fontSize = fontSize; label.alignment = TextAlignmentOptions.Center; label.color = Color.white; label.raycastTarget = false; return label;
    }
    void Update() {
        if (cleared) { if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame) { Time.timeScale = 1; SceneManager.LoadScene("TitleScene", LoadSceneMode.Single); } return; }
        if (hp.IsGameOver) { prompt.gameObject.SetActive(false); return; }
        if (sending || Time.timeScale == 0) return;
        bool near = player.ReachedSummit && Vector2.Distance(player.transform.position,transform.position) < 3.5f;
        prompt.gameObject.SetActive(near);
        if (near) { prompt.text = "Press E to send distress signal"; if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) StartCoroutine(Send()); }
    }
    IEnumerator Send() {
        sending = true;
        for(float t=0;t<3;t+=Time.deltaTime) {
            if(hp.IsGameOver || Vector2.Distance(player.transform.position,transform.position)>3.5f) { sending=false; prompt.gameObject.SetActive(false); yield break; }
            prompt.text = "Transmitting... " + Mathf.FloorToInt(t/3*100) + "%"; yield return null;
        }
        sending=false; cleared=true; prompt.gameObject.SetActive(false); panel.SetActive(true); Time.timeScale=0;
    }
}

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
    TMP_Text Label(Transform parent,string name,Vector2 pos,Vector2 size,float fontSize) {
        var go = new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI)); go.transform.SetParent(parent,false);
        var rect = go.GetComponent<RectTransform>(); rect.anchoredPosition = pos; rect.sizeDelta = size;
        var label = go.GetComponent<TextMeshProUGUI>(); label.fontSize = fontSize; label.alignment = TextAlignmentOptions.Center; label.color = Color.white; label.raycastTarget = false; return label;
    }
    void Update() {
        if (cleared) { if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame) { Time.timeScale = 1; SceneManager.LoadScene("TitleScene"); } return; }
        if (hp.IsGameOver) { prompt.gameObject.SetActive(false); return; }
        if (sending || Time.timeScale == 0) return;
        bool near = player.ReachedSummit && Vector2.Distance(player.transform.position,transform.position + Vector3.up) < 3.5f;
        prompt.gameObject.SetActive(near);
        if (near) { prompt.text = "Press E to send distress signal"; if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) StartCoroutine(Send()); }
    }
    IEnumerator Send() {
        sending = true;
        for(float t=0;t<3;t+=Time.deltaTime) {
            if(hp.IsGameOver || Vector2.Distance(player.transform.position,transform.position+Vector3.up)>3.5f) { sending=false; prompt.gameObject.SetActive(false); yield break; }
            prompt.text = "Transmitting... " + Mathf.FloorToInt(t/3*100) + "%"; yield return null;
        }
        sending=false; cleared=true; prompt.gameObject.SetActive(false); panel.SetActive(true); Time.timeScale=0;
    }
}

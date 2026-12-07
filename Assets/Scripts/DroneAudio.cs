using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
public class DroneAudio : MonoBehaviour {
    static DroneAudio instance;
    AudioSource music, effects;
    readonly HashSet<Button> wiredButtons = new HashSet<Button>();
    void Update() { WireButtons(); }
    void WireButtons() {
        wiredButtons.RemoveWhere(button => button == null);
        foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None)) {
            if (wiredButtons.Add(button)) button.onClick.AddListener(Click);
        }
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot() {
        if (instance != null) return;
        var go = new GameObject("Drone Audio"); DontDestroyOnLoad(go);
        instance = go.AddComponent<DroneAudio>();
    }
    void Awake() { music = gameObject.AddComponent<AudioSource>(); effects = gameObject.AddComponent<AudioSource>(); effects.ignoreListenerPause=true; music.loop=true; music.volume=.30f; SceneManager.sceneLoaded += Loaded; }
    void OnDestroy() { SceneManager.sceneLoaded -= Loaded; }
    void Loaded(Scene scene, LoadSceneMode mode) { WireButtons(); music.Stop(); music.volume = scene.name == "GameScene" ? .20f : .30f; if(scene.name=="GameScene") { music.clip=Resources.Load<AudioClip>("DronePolish/GameAmbient"); if(music.clip) music.Play(); } else if(scene.name=="TitleScene") { music.clip=Resources.Load<AudioClip>("DronePolish/Title"); if(music.clip) music.Play(); } }
    public static void Click() { if(instance != null) instance.Play("Click",.25f); }
    public static void Shot() { if(instance != null && SceneManager.GetActiveScene().name == "GameScene" && Time.timeScale > 0f) instance.Play("Shot",.15f); }
    void Play(string name,float volume) { var clip=Resources.Load<AudioClip>("DronePolish/"+name); if(clip) effects.PlayOneShot(clip,volume); }
}

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
[InitializeOnLoad]
public static class TitlePlayStart {
    static TitlePlayStart() { EditorApplication.delayCall += Configure; }
    static void Configure() {
        var title = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/TitleScene.unity");
        if (title != null) EditorSceneManager.playModeStartScene = title;
    }
}

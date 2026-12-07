
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleController : MonoBehaviour
{
    public string Lobby = "Lobby";
    public string controlSceneName = "ControlScene";
    public string worldIntroSceneName = "WorldIntroScene";

    // 기존 PLAY 버튼 연결 유지
    public void GoToLobby()
    {
        SceneManager.LoadScene(worldIntroSceneName, LoadSceneMode.Single);
    }

    // CONTROL 버튼
    public void GoToControl()
    {
        SceneManager.LoadScene(controlSceneName, LoadSceneMode.Single);
    }

    // PLAY 버튼
    public void OnPlayButton()
    {
        SceneManager.LoadScene(worldIntroSceneName, LoadSceneMode.Single);
    }
}

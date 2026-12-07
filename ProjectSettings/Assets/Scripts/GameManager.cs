using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [Header("ȭ�� ������ ���̵� �г�")]
    public GameObject fadePanel;
    public float fadeDuration = 1.0f;
    public static bool hasBattery = false;

    void Start()
    {
        // ���� ���� ó�� ���۵� �� ���� ȭ�� �г� ����
        if (fadePanel != null)
            fadePanel.SetActive(false);
    }

    // ��� Ž�� ȭ���� ������ �� ȣ���ϴ� �Լ�
    public void StartDroneExploration()
    {
        StartCoroutine(FadeAndStartRoutine());
    }

    IEnumerator FadeAndStartRoutine()
    {
        if (fadePanel != null)
        {
            fadePanel.SetActive(true);
            Image panelImage = fadePanel.GetComponent<Image>();
            Color color = panelImage.color;
            float elapsedTime = 0f;

            // ȭ���� ������ ���������� ����
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                color.a = Mathf.Clamp01(elapsedTime / fadeDuration);
                panelImage.color = color;
                yield return null;
            }
        }

        // ���⿡ ��� Ž�� HUD�� ��� ���� �ý����� Ȱ��ȭ�ϴ� �ڵ带 ������ �˴ϴ�.
        Debug.Log("��� Ž�� ȭ�� ��ȯ �Ϸ�!");
    }
}


using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WorldIntroController : MonoBehaviour
{
    public Image backgroundImage;
    public TMP_Text subtitleText;
    public TMP_Text spacePromptText;

    public Sprite[] backgroundImages;
    public string[] subtitles;

    public float typingSpeed = 0.05f;
    public float skipHoldTime = 2f;

    private int currentIndex = 0;
    private bool isTyping = false;
    private bool canAdvance = false;
    private bool waitForSpaceRelease = false;

    private float spaceHoldTimer = 0f;

    void Start()
    {
        ShowScene();
    }

    void Update()
    {
        // 중복 입력 방지
        if (waitForSpaceRelease)
        {
            if (!Input.GetKey(KeyCode.Space))
                waitForSpaceRelease = false;

            return;
        }

        // 자막 출력 중
        if (isTyping)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                spaceHoldTimer += Time.unscaledDeltaTime;

                int progress = Mathf.Clamp(
                    (int)(spaceHoldTimer / skipHoldTime * 100),
                    0, 100
                );

                spacePromptText.text =
                    "건너뛰는 중... " + progress + "%";

                // 스페이스바 2초간 누르면 다음 장면
                if (spaceHoldTimer >= skipHoldTime)
                {
                    waitForSpaceRelease = true;
                    NextScene();
                }
            }
            else
            {
                spaceHoldTimer = 0f;

                spacePromptText.text =
                    "SPACE 2초간 누르면 건너뛰기";
            }
        }

        // 자막 출력 완료 후
        else if (canAdvance)
        {
            if (Input.GetKeyDown(KeyCode.Space) ||
                Input.GetMouseButtonDown(0))
            {
                waitForSpaceRelease =
                    Input.GetKey(KeyCode.Space);

                NextScene();
            }
        }
    }

    void ShowScene()
    {
        StopAllCoroutines();

        isTyping = true;
        canAdvance = false;
        spaceHoldTimer = 0f;

        backgroundImage.sprite =
            backgroundImages[currentIndex];

        // 기존 자막 초기화
        subtitleText.text = "";
        subtitleText.maxVisibleCharacters = int.MaxValue;

        spacePromptText.gameObject.SetActive(true);

        spacePromptText.text =
            "SPACE 2초간 누르면 건너뛰기";

        StartCoroutine(TypeSubtitle());
    }

    IEnumerator TypeSubtitle()
    {
        string fullText = subtitles[currentIndex];

        subtitleText.text = "";

        // 한 글자씩 자막 출력
        foreach (char letter in fullText)
        {
            subtitleText.text += letter;

            yield return new WaitForSecondsRealtime(
                Mathf.Max(0.01f, typingSpeed)
            );
        }

        isTyping = false;
        canAdvance = true;
        spaceHoldTimer = 0f;

        // 마지막 장면 안내 메시지
        if (currentIndex == backgroundImages.Length - 1)
        {
            spacePromptText.text =
                "SPACE를 눌러 로비로 이동";
        }
        else
        {
            spacePromptText.text =
                "SPACE를 눌러 계속하기";
        }
    }

    void NextScene()
    {
        StopAllCoroutines();

        // 다음 세계관 소개 장면으로 이동
        if (currentIndex < backgroundImages.Length - 1)
        {
            currentIndex++;
            ShowScene();
        }
        else
        {
            // 마지막 장면 종료 후 로비로 이동
            SceneManager.LoadScene("Lobby", LoadSceneMode.Single);
        }
    }
}

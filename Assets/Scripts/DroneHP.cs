
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class DroneHP : MonoBehaviour
{
    [Header("HP UI")]
    public Image[] hearts;
    public Sprite[] damageFrames;

    [Header("Damage Settings")]
    public float invincibleTime = 1f;
    public float frameTime = 0.08f;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;

    private int hp;
    private float nextHit;
    private bool isGameOver = false;
    public bool IsGameOver => isGameOver;

    void Start()
    {
        Time.timeScale = 1f;

        hp = hearts.Length;

        foreach (Image heart in hearts)
        {
            heart.sprite = damageFrames[0];
        }

        // 게임 시작 시 게임 오버 패널 숨기기
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    // 장애물 및 몬스터 태그 확인
    private bool IsDamageTarget(Collider2D other)
    {
        Transform target = other.transform;

        // 현재 오브젝트와 부모 오브젝트의 Tag까지 확인
        while (target != null)
        {
            if (target.CompareTag("Obstacle") ||
                target.CompareTag("Enemy"))
            {
                return true;
            }

            target = target.parent;
        }

        return false;
    }

    // Trigger 충돌
    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsDamageTarget(other))
            TakeDamage();
    }

    // 일반 충돌
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsDamageTarget(collision.collider))
            TakeDamage();
    }

    // Trigger에 계속 접촉할 경우
    void OnTriggerStay2D(Collider2D other)
    {
        if (IsDamageTarget(other))
            TakeDamage();
    }

    // 장애물에 계속 접촉할 경우
    void OnCollisionStay2D(Collision2D collision)
    {
        if (IsDamageTarget(collision.collider))
            TakeDamage();
    }

    // 체력 감소
    public void TakeDamage()
    {
        if (isGameOver || hp <= 0 ||
            Time.time < nextHit)
            return;

        nextHit = Time.time + invincibleTime;

        hp--;

        Debug.Log("Remaining HP: " + hp);

        bool lastHeart = hp == 0;

        if (lastHeart)
        {
            isGameOver = true;
        }

        StartCoroutine(
            BreakHeart(hearts[hp], lastHeart)
        );
    }

    // 하트 파괴 애니메이션
    IEnumerator BreakHeart(Image heart, bool lastHeart)
    {
        for (int i = 1; i < damageFrames.Length; i++)
        {
            heart.sprite = damageFrames[i];

            yield return new WaitForSecondsRealtime(frameTime);
        }

        // 마지막 하트 애니메이션 종료 후 게임 오버
        if (lastHeart)
        {
            GameOver();
        }
    }

    // 게임 오버
    void GameOver()
    {
        Debug.Log("GAME OVER");

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("GameOverPanel이 연결되지 않았습니다.");
        }

        // 게임 정지
        Time.timeScale = 0f;
    }

    // RETRY 버튼을 통한 게임 재시작
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}

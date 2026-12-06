
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class PlayerMovement_drone : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    [Header("이동")]
    public float moveSpeed = 5f;
    public float flySpeed = 5f;

    [Header("맵 제한")]
    public float minX = -13f;
    public float maxY = 12f;

    [Header("스프라이트")]
    public Sprite idleSprite;
    public Sprite moveSprite;

    [Header("총알")]
    public Sprite bulletSprite;
    public float bulletSpeed = 20f;

    [Header("피격 효과")]
    public Sprite impactSprite;
    public Sprite dispersalSprite;
    public float impactDuration = 0.15f;
    public float dispersalDuration = 0.25f;

   [Header("경고 텍스트")]
    public GameObject warningText;
    public TMP_Text warningTextComponent;
    private bool isShowingMessage = false;
    private float moveInput;
    
    [Header("절벽 등반")]
    public Transform cliffTopPoint;

    private bool nearCliff = false;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (warningText != null)
            warningText.SetActive(false);
    }

    void Update()
    {
        moveInput = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
                moveInput = -1f;

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
                moveInput = 1f;
        }

        float verticalVelocity = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed ||
                Keyboard.current.upArrowKey.isPressed)
            {
                verticalVelocity = flySpeed;
            }
            else if (Keyboard.current.sKey.isPressed ||
                     Keyboard.current.downArrowKey.isPressed)
            {
                verticalVelocity = -flySpeed;
            }
        }

        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed,
            verticalVelocity
        );

        if (moveInput != 0)
        {
            spriteRenderer.sprite = moveSprite;
            spriteRenderer.flipX = (moveInput < 0);
        }
        else
        {
            spriteRenderer.sprite = idleSprite;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }

        Vector3 pos = transform.position;

        if (pos.x < minX)
            pos.x = minX;

        if (pos.y > maxY)
            pos.y = maxY;

        transform.position = pos;
        if (nearCliff &&
            GameManager.hasBattery &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            maxY = 100f;
            minX = -100f;
            Camera.main.GetComponent<CameraFollow>().minX = -100f;
            transform.position = cliffTopPoint.position;

            Debug.Log("절벽 등반 완료");
        }
    }

    private IEnumerator ShowWarning()
    {
        if (warningText == null)
            yield break;

        isShowingMessage = true;

        TMP_Text textComponent = warningText.GetComponent<TMP_Text>();

        if (textComponent != null)
        {
            if (GameManager.hasBattery)
            {
                textComponent.text = "Press E to climb the cliff";
            }
            else
            {
                textComponent.text = "You cannot climb the cliff now";
            }
        }

        warningText.SetActive(true);

        yield return new WaitForSeconds(2f);

        warningText.SetActive(false);

        isShowingMessage = false;
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("BlockedArea"))
        {
            nearCliff = true;

            if (!isShowingMessage)
            {
                StartCoroutine(ShowWarning());
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("BlockedArea"))
        {
            nearCliff = false;
        }
    }

    private void Shoot()
    {
        if (bulletSprite == null) return;

        Vector3 mouseScreenPos =
            Mouse.current.position.ReadValue();
            

        Vector3 mouseWorldPos =
            Camera.main.ScreenToWorldPoint(mouseScreenPos);

        mouseWorldPos.z = 0f;

        Vector2 direction =
            (mouseWorldPos - transform.position).normalized;

        Vector3 spawnPos =
            transform.position + (Vector3)(direction * 1.2f);

        GameObject bullet = new GameObject("Bullet");
        bullet.transform.position = spawnPos;

        // 총알 크기를 기존의 절반으로 축소
        bullet.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        bullet.transform.rotation =
            Quaternion.Euler(0, 0, angle);

        SpriteRenderer sr =
            bullet.AddComponent<SpriteRenderer>();

        sr.sprite = bulletSprite;

        Rigidbody2D bulletRb =
            bullet.AddComponent<Rigidbody2D>();

        bulletRb.gravityScale = 0f;
        bulletRb.linearVelocity = direction * bulletSpeed;

        BoxCollider2D bulletCollider =
    bullet.AddComponent<BoxCollider2D>();

// 드론에 붙어 있는 모든 Collider와 총알의 충돌 무시
Collider2D[] playerColliders =
    GetComponentsInChildren<Collider2D>();

foreach (Collider2D playerCollider in playerColliders)
{
    Physics2D.IgnoreCollision(
        bulletCollider,
        playerCollider
    );
}

BulletController controller =
    bullet.AddComponent<BulletController>();

        controller.Initialize(
            impactSprite,
            dispersalSprite,
            impactDuration,
            dispersalDuration
        );
    }
}

public class BulletController : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Collider2D bulletCollider;

    private Sprite impactSprite;
    private Sprite dispersalSprite;

    private float impactDuration;
    private float dispersalDuration;

    private bool hasHit = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        bulletCollider = GetComponent<Collider2D>();
    }

    public void Initialize(
        Sprite impact,
        Sprite dispersal,
        float impactTime,
        float dispersalTime)
    {
        impactSprite = impact;
        dispersalSprite = dispersal;

        impactDuration = impactTime;
        dispersalDuration = dispersalTime;
    }

    
private void OnCollisionEnter2D(Collision2D collision)
{
    if (hasHit)
        return;

    // 플레이어와의 충돌은 무시
    if (collision.gameObject.CompareTag("Player"))
        return;
    Debug.Log("총알 충돌 대상: " + collision.gameObject.name);
    hasHit = true;

    // 적과 충돌했는지 확인
    EnemyHealth enemyHealth =
        collision.collider.GetComponentInParent<EnemyHealth>();

    // 적이라면 체력 1 감소
    if (enemyHealth != null)
    {
        enemyHealth.TakeDamage(1);
    }

    // 적이든 다른 오브젝트든 충돌 효과 실행
    StartCoroutine(PlayHitEffect());
}


    private IEnumerator PlayHitEffect()
    {
        // 총알의 움직임과 충돌을 정지
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (bulletCollider != null)
            bulletCollider.enabled = false;

        // 충돌 이미지
        if (spriteRenderer != null && impactSprite != null)
        {
            spriteRenderer.sprite = impactSprite;
            yield return new WaitForSeconds(impactDuration);
        }

        // 에너지 분산 이미지
        if (spriteRenderer != null && dispersalSprite != null)
        {
            spriteRenderer.sprite = dispersalSprite;
            yield return new WaitForSeconds(dispersalDuration);
        }

        Destroy(gameObject);
    }

    private void OnBecameInvisible()
    {
        if (!hasHit)
            Destroy(gameObject);
    }
}

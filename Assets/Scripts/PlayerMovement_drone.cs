
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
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
    private bool climbing;
    AudioSource flightAudio;
    SpriteRenderer flightVisual, glow;
    SpriteRenderer[] ripples = new SpriteRenderer[3];
    float hoverClock;
    SpriteRenderer boost; Sprite[] boostFrames = new Sprite[4]; Vector3 lastFlightPosition;
    float verticalInput;
    SpriteRenderer MakeVisual(string name, Sprite sprite, int order) {
        var obj = new GameObject(name); obj.transform.SetParent(transform, false);
        var sr = obj.AddComponent<SpriteRenderer>(); sr.sprite = sprite;
        sr.sortingLayerID = spriteRenderer.sortingLayerID; sr.sortingOrder = order;
        var shader = Shader.Find("Sprites/Default");
        if (shader != null) sr.material = new Material(shader);
        return sr;
    }
    Sprite EffectSprite(string name) {
        var tex = Resources.Load<Texture2D>("DronePolish/" + name);
        if (tex == null) return null;
        tex.filterMode = FilterMode.Point;
        return Sprite.Create(tex, new Rect(0,0,tex.width,tex.height), new Vector2(.5f,.5f), 100f);
    }
    void UpdateFlight(bool flying) {
        bool alive = GetComponent<DroneHP>() == null || !GetComponent<DroneHP>().IsGameOver;
        bool active = Time.timeScale > 0f && alive && gameObject.scene.name == "GameScene";
        if (flightAudio != null) {
            if (active) { flightAudio.pitch = flying ? (GameManager.hasBattery ? 1.25f : 1.12f) : .85f; if (!flightAudio.isPlaying && flightAudio.clip != null) flightAudio.Play(); }
            else if (flightAudio.isPlaying) flightAudio.Stop();
        }
        if (flightVisual == null) return;
        if (!alive) { if(boost != null) boost.enabled=false; glow.enabled = false; foreach(var r in ripples) r.enabled = false; return; }
        if (!active) return;
        float power = (GameManager.hasBattery ? 1.35f : 1f) * (climbing || verticalInput > 0 ? 1.4f : flying ? 1.15f : 1f);
        hoverClock += Time.deltaTime * power;
        float bob = Mathf.Sin(hoverClock * 5f) * .055f;
        flightVisual.sprite = spriteRenderer.sprite;
        flightVisual.flipX = spriteRenderer.flipX;
        flightVisual.transform.localPosition = new Vector3(0,bob,0);
        flightVisual.transform.localRotation = Quaternion.identity;
        Vector2 direction = climbing ? (Vector2)(transform.position-lastFlightPosition) : new Vector2(moveInput*moveSpeed,verticalInput);
        lastFlightPosition=transform.position;
        if(boost != null) { boost.enabled=direction.sqrMagnitude>.00001f; if(boost.enabled) { direction.Normalize(); boost.sprite=boostFrames[Mathf.FloorToInt(hoverClock*18)%4]; boost.transform.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg); boost.transform.localPosition=(Vector3)(-direction*.55f)+new Vector3(0,bob,0); boost.transform.localScale=new Vector3(1.4f*power,1.1f,1); } }
        glow.transform.localPosition = new Vector3(0,-.24f+bob,0);
        glow.transform.localScale = new Vector3(.85f*power, (.65f+.12f*Mathf.Sin(hoverClock*24f))*power,1);
        glow.color = new Color(.55f,.9f,1f,.85f);
        for(int i=0;i<ripples.Length;i++) {
            float t = Mathf.Repeat(hoverClock*1.5f+i/3f,1f);
            var r = ripples[i];
            r.transform.localPosition = new Vector3(0,-.29f-.10f*t+bob,0);
            float size = Mathf.Lerp(.55f,1.65f,t)*power;
            r.transform.localScale = new Vector3(size,size,1);
            r.color = new Color(.55f,.9f,1f,(1f-t)*.95f);
        }
    }
    void OnDisable() { if(flightAudio != null) flightAudio.Stop(); }

    public bool ReachedSummit { get; private set; }


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameManager.hasBattery = false;
        spriteRenderer = GetComponent<SpriteRenderer>();
        flightAudio = gameObject.AddComponent<AudioSource>(); flightAudio.loop=true; flightAudio.volume=.15f; flightAudio.playOnAwake=false;
        flightAudio.clip=Resources.Load<AudioClip>("DronePolish/Flight");
        rb.gravityScale = 0f; rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        if (gameObject.scene.name == "GameScene") {
            flightVisual = MakeVisual("Drone Hover Body", idleSprite != null ? idleSprite : spriteRenderer.sprite, 105);
            flightVisual.transform.localScale = new Vector3(1.2f,1.2f,1f);
            for(int i=0;i<4;i++) boostFrames[i]=EffectSprite("Boost"+i);
            boost=MakeVisual("Directional Boost",boostFrames[0],102); boost.enabled=false; lastFlightPosition=transform.position;
            glow = MakeVisual("Thruster Glow", EffectSprite("ThrusterGlow"), 103);
            var ring = EffectSprite("EnergyRing");
            for(int i=0;i<ripples.Length;i++) ripples[i] = MakeVisual("Energy Ripple " + i, ring, 104);
            spriteRenderer.enabled = false;
            // Floor tiles use a flat top instead of irregular sprite physics shapes.
            foreach (var tile in FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None)) {
                if (tile.gameObject.scene != gameObject.scene || !tile.enabled) continue;
                var bounds = tile.bounds;
                if (bounds.size.x < 2f || bounds.size.y <= 0f) continue;
                var floor = new GameObject("Flat floor collision");
                floor.transform.position = new Vector3(bounds.center.x, bounds.center.y, 0);
                var box = floor.AddComponent<BoxCollider2D>(); box.size = bounds.size;
                tile.enabled = false;
            }
            var decor = GameObject.Find("objects");
            if (decor != null) {
                //foreach(var c in decor.GetComponentsInChildren<Collider2D>(true)) c.enabled = false;
                foreach(var r in decor.GetComponentsInChildren<SpriteRenderer>(true)) { r.sortingLayerID = 0; r.sortingOrder = -10; }
            }
        }

        if (warningText != null)
            warningText.SetActive(false);
    }

    void Update()
    {
        if (gameObject.scene.name != "GameScene") return;
        if (Time.timeScale == 0f || (GetComponent<DroneHP>() != null && GetComponent<DroneHP>().IsGameOver)) { UpdateFlight(false); return; }
        if (climbing) { UpdateFlight(true); return; }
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
                verticalVelocity = flySpeed * (GameManager.hasBattery ? 1.35f : 1f);
            }
            else if (Keyboard.current.sKey.isPressed ||
                     Keyboard.current.downArrowKey.isPressed)
            {
                verticalVelocity = -flySpeed;
            }
        }

        verticalInput = verticalVelocity;

        if (moveInput != 0)
        {
            spriteRenderer.sprite = moveSprite;
            spriteRenderer.flipX = (moveInput < 0);
        }
        else
        {
            spriteRenderer.sprite = idleSprite;
        }

        UpdateFlight(moveInput != 0 || verticalVelocity != 0);

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }

        Vector3 pos = transform.position;

        if (pos.x < minX)
            pos.x = minX;

        if (ReachedSummit && pos.x > -16f) pos.x = -16f;
        // Summit ground contact is handled by the platform collider, not a fixed height clamp.
        if (pos.y > maxY)
            pos.y = maxY;

        if (pos != transform.position) rb.position = pos;
        if (!ReachedSummit && transform.position.x < -8f && transform.position.y < 5f && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (GameManager.hasBattery && cliffTopPoint != null) StartCoroutine(Climb());
            else if (!isShowingMessage) StartCoroutine(ShowWarning());
        }
    }

    void FixedUpdate() {
        if (rb == null || climbing || Time.timeScale <= 0f || gameObject.scene.name != "GameScene") return;
        var hp = GetComponent<DroneHP>();
        if (hp != null && hp.IsGameOver) { rb.linearVelocity = Vector2.zero; return; }
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, verticalInput);
    }

    public void ShowUpgradeMessage() {
        if (warningText == null) return;
        StopAllCoroutines(); StartCoroutine(UpgradeNotice());
    }
    IEnumerator UpgradeNotice() {
        isShowingMessage = true;
        var label = warningText.GetComponent<TMP_Text>();
        

        if (label != null)
{
    label.text =  "Return to the cliff.";
    label.color = Color.green;
}
        warningText.SetActive(true); yield return new WaitForSeconds(3f);
        warningText.SetActive(false); isShowingMessage = false;
    }
    IEnumerator Climb() {
        climbing = true; rb.linearVelocity = Vector2.zero; rb.simulated = false;
        if (warningText != null) warningText.SetActive(false);
        var cameraFollow = Camera.main.GetComponent<CameraFollow>();
        if (cameraFollow != null) cameraFollow.minX = -100f;
        Vector3 start = transform.position;
        Vector3 top = new Vector3(start.x, cliffTopPoint.position.y, start.z);
        Vector3 end = new Vector3(cliffTopPoint.position.x, top.y, start.z);
        foreach (Vector3 target in new [] {top,end}) {
            while (Vector3.Distance(transform.position,target) > .05f) {
                transform.position = Vector3.MoveTowards(transform.position,target,10f*Time.deltaTime); yield return null;
            }
        }
        minX = -57f; maxY = 39f; ReachedSummit = true;
        rb.position = transform.position; rb.simulated = true; climbing = false;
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
            textComponent.text = "Press E";
            textComponent.color = Color.green;
            }
        else
            {
            textComponent.text = "Need battery";
            textComponent.color = Color.red;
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
        if (SceneManager.GetActiveScene().name != "GameScene" || gameObject.scene.name != "GameScene" || Time.timeScale <= 0f || climbing || bulletSprite == null || Mouse.current == null || Camera.main == null) return;
        var health = GetComponent<DroneHP>();
        if (health != null && health.IsGameOver) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        DroneAudio.Shot();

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
        sr.sortingLayerID = spriteRenderer.sortingLayerID;
        sr.sortingOrder = 120;

        Rigidbody2D bulletRb =
            bullet.AddComponent<Rigidbody2D>();

        bulletRb.gravityScale = 0f;
        bulletRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        bulletRb.linearVelocity = direction * bulletSpeed;

        BoxCollider2D bulletCollider =
    bullet.AddComponent<BoxCollider2D>();
        bulletCollider.isTrigger = true;
        Destroy(bullet, 5f);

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

    
private void OnTriggerEnter2D(Collider2D other)
{
    if (hasHit)
        return;

    EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();
    if (enemyHealth == null) return;
    hasHit = true;
    enemyHealth.TakeDamage(1);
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

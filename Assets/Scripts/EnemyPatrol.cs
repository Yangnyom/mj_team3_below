using UnityEngine;
public class EnemyPatrol : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float patrolDistance = 3f;
    public float bobHeight = 0.45f;
    private Vector2 startPos;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool flying;
    private float elapsed;
    private int direction = 1;
    void Start() {
        startPos = transform.position;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        flying = GetComponent<EnemyBugMoving>() != null;
    }
    void FixedUpdate() {
        elapsed += Time.fixedDeltaTime;
        Vector2 pos = rb != null ? rb.position : (Vector2)transform.position;
        float x = Mathf.Clamp(pos.x + direction * moveSpeed * Time.fixedDeltaTime, startPos.x-patrolDistance, startPos.x+patrolDistance);
        if (x >= startPos.x+patrolDistance) direction = -1;
        if (x <= startPos.x-patrolDistance) direction = 1;
        if (flying) {
            Vector2 next = new Vector2(x, startPos.y + Mathf.Sin(elapsed*2f)*bobHeight);
            if (rb != null) rb.MovePosition(next); else transform.position = new Vector3(next.x,next.y,transform.position.z);
        } else if (rb != null) { if (gameObject.name.StartsWith("Summit ")) rb.MovePosition(new Vector2(x, pos.y + rb.linearVelocity.y * Time.fixedDeltaTime)); else rb.linearVelocity = new Vector2(direction*moveSpeed,rb.linearVelocity.y); }
        else transform.position = new Vector3(x,transform.position.y,transform.position.z);
        if (sr != null) sr.flipX = direction > 0;
    }
}

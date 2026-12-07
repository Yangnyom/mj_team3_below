using UnityEngine;
using System.Collections;
public class EnemyRangedAttack : MonoBehaviour
{
    public float detectionRange = 8f;
    public float cooldown = 3.5f;
    public float windup = 0.65f;
    public float projectileSpeed = 5f;
    private Transform player;
    private float nextShot;
    private bool preparing;
    private Sprite projectile;
    private SpriteRenderer sr;
    private GameObject warning;
    void Start() {
        sr = GetComponent<SpriteRenderer>();
        bool bug = GetComponent<EnemyBugMoving>() != null;
        Texture2D tex = Resources.Load<Texture2D>("EnemyProjectiles/" + (bug ? "VoidEnergy" : "ZyraThorn"));
        if (tex != null) { tex.filterMode = FilterMode.Point; projectile = Sprite.Create(tex,new Rect(0,0,tex.width,tex.height),new Vector2(.5f,.5f),40f); }
        nextShot = Time.time + Random.Range(0.5f,1.5f);
    }
    void Update() {
        if (player == null) { var p = GameObject.FindGameObjectWithTag("Player"); if (p != null) player = p.transform; }
        if (player == null || projectile == null || preparing || Time.time < nextShot) return;
        if (Vector2.Distance(transform.position,player.position) <= detectionRange) StartCoroutine(Fire());
    }
    IEnumerator Fire() {
        preparing = true;
        Vector2 aim = ((Vector2)player.position-(Vector2)transform.position).normalized;
        warning = new GameObject("Attack warning");
        warning.transform.SetParent(transform,false);
        warning.transform.localPosition = new Vector3(0,1.3f,-0.1f);
        var mark = warning.AddComponent<SpriteRenderer>();
        mark.sprite = projectile; mark.color = new Color(1f,.8f,.15f,.9f);
        mark.sortingLayerID = sr.sortingLayerID; mark.sortingOrder = sr.sortingOrder+3;
        yield return new WaitForSeconds(windup);
        Destroy(warning);
        if (player != null && aim.sqrMagnitude > 0.01f && Vector2.Distance(transform.position,player.position) <= detectionRange+2f) {
            var shot = new GameObject("Enemy projectile");
            shot.transform.position = transform.position + (Vector3)(aim*1.1f);
            shot.transform.rotation = Quaternion.Euler(0,0,Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg);
            var renderer = shot.AddComponent<SpriteRenderer>(); renderer.sprite = projectile; renderer.sortingLayerID = sr.sortingLayerID; renderer.sortingOrder = sr.sortingOrder+2;
            var body = shot.AddComponent<Rigidbody2D>(); body.gravityScale = 0; body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var collider = shot.AddComponent<CircleCollider2D>(); collider.radius = .22f; collider.isTrigger = true;
            shot.AddComponent<EnemyProjectile>(); body.linearVelocity = aim*projectileSpeed;
            Destroy(shot,4f);
        }
        nextShot = Time.time + cooldown; preparing = false;
    }
}

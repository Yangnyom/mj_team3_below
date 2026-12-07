using UnityEngine;
public class EnemyProjectile : MonoBehaviour
{
    private bool spent;
    void OnTriggerEnter2D(Collider2D other) {
        if (spent) return;
        var hp = other.GetComponentInParent<DroneHP>();
        if (hp != null) { spent = true; hp.TakeDamage(); Destroy(gameObject); return; }
        if (other.isTrigger || other.GetComponentInParent<EnemyHealth>() != null || other.GetComponentInParent<BulletController>() != null) return;
        if (other.CompareTag("Obstacle") || other.GetComponent<UnityEngine.Tilemaps.TilemapCollider2D>() != null) { spent = true; Destroy(gameObject); }
    }
}

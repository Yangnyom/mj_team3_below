using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DroneHP : MonoBehaviour
{
    public Image[] hearts;
    public Sprite[] damageFrames;
    public float invincibleTime = 1f;
    public float frameTime = 0.08f;
    private int hp;
    private float nextHit;

    void Start()
    {
        hp = hearts.Length;
        foreach (Image heart in hearts)
            heart.sprite = damageFrames[0];
    }

    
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

void OnTriggerEnter2D(Collider2D other)
{
    if (IsDamageTarget(other))
        TakeDamage();
}

void OnCollisionEnter2D(Collision2D collision)
{
    if (IsDamageTarget(collision.collider))
        TakeDamage();
}


void OnTriggerStay2D(Collider2D other)
{
    if (IsDamageTarget(other))
        TakeDamage();
}

void OnCollisionStay2D(Collision2D collision)
{
    if (IsDamageTarget(collision.collider))
        TakeDamage();
}



    public void TakeDamage()
    {
        if (hp <= 0 || Time.time < nextHit) return;
        nextHit = Time.time + invincibleTime;
        hp--;
        StartCoroutine(BreakHeart(hearts[hp]));
        if (hp == 0) Debug.Log("Game Over");
    }

    IEnumerator BreakHeart(Image heart)
    {
        for (int i = 1; i < damageFrames.Length; i++)
        {
            heart.sprite = damageFrames[i];
            yield return new WaitForSeconds(frameTime);
        }
    }
}

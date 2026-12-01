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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle")) TakeDamage();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle")) TakeDamage();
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

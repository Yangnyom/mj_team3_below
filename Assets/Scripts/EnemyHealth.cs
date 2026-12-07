using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public bool dropItem = false;
    public int maxHealth = 3;
    private int currentHealth;

    [Header("아이템 드롭")]
    public GameObject itemPrefab;
    public Transform itemSpawnPoint;

    private SpriteRenderer sr;
    private Color originalColor;
    private Coroutine flash;
    private bool dead;

    IEnumerator HitFlash()
    {
        sr.color = new Color(1f, 0.18f, 0.18f, originalColor.a);
        yield return new WaitForSeconds(0.18f);
        sr.color = originalColor;
        flash = null;
    }

    void Awake()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
    }

    public void TakeDamage(int damage)
    {
        if (dead || damage <= 0)
            return;

        currentHealth -= damage;
        if (sr != null)
        {
            if (flash != null) StopCoroutine(flash);
            flash = StartCoroutine(HitFlash());
        }

        Debug.Log(gameObject.name + " 남은 체력: " + currentHealth);

        if (currentHealth <= 0)
        {
            dead = true;
            if (dropItem && itemPrefab != null && itemSpawnPoint != null)
            {
                Instantiate(itemPrefab,
                            itemSpawnPoint.position,
                            Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}
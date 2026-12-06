using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public bool dropItem = false;
    public int maxHealth = 3;
    private int currentHealth;

    [Header("아이템 드롭")]
    public GameObject itemPrefab;
    public Transform itemSpawnPoint;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            return;

        currentHealth -= damage;

        Debug.Log(gameObject.name + " 남은 체력: " + currentHealth);

        if (currentHealth <= 0)
        {
            if (dropItem)
            {
                Instantiate(itemPrefab,
                            itemSpawnPoint.position,
                            Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}
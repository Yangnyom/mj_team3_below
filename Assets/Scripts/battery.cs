using UnityEngine;

public class Battery : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.hasBattery = true;

            Debug.Log("배터리를 획득했습니다!");

            Destroy(gameObject);
        }
    }
}
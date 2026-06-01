using UnityEngine;

public class BladeDamage : MonoBehaviour
{
    [SerializeField] private float damage = 30f;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger detected by: " + other.name);

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            Debug.Log("Player terkena trap!");
            playerHealth.TakeDamage(damage);
        }
    }
}

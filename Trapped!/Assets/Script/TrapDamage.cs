using UnityEngine;

public class TrapDamage : MonoBehaviour
{
    [SerializeField] private float damage = 20f;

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

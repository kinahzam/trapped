using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Health Pickup")]
    [SerializeField] private float healAmount = 20f;
    [SerializeField] private bool destroyOnCollect = true;

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.Heal(healAmount);

            if (destroyOnCollect)
            {
                Destroy(gameObject);
            }
        }
    }
}

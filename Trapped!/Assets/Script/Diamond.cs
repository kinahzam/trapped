using UnityEngine;

public class Diamond : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DiamondManager.instance.CollectDiamond();
            Destroy(gameObject);
        }
    }
}

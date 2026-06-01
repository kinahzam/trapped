using UnityEngine;

public class DoorInteract : MonoBehaviour
{
    public Transform door;
    public Collider doorCollider;

    public int requiredDiamonds = 3;
    public float openHeight = 3f;
    public float moveSpeed = 3f;

    private Vector3 closedPos;
    private Vector3 openPos;
    private bool isOpen = false;

    void Start()
    {
        closedPos = door.localPosition;
        openPos = closedPos + Vector3.up * openHeight;
    }

    void Update()
    {
        if (isOpen)
            door.localPosition = Vector3.Lerp(door.localPosition, openPos, Time.deltaTime * moveSpeed);
        else
            door.localPosition = Vector3.Lerp(door.localPosition, closedPos, Time.deltaTime * moveSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (DiamondManager.instance.GetCollectedDiamonds() >= requiredDiamonds)
        {
            isOpen = true;
            doorCollider.enabled = false; // buka laluan
        }
        else
        {
            Debug.Log("Pintu terkunci! Perlu 3 diamond.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isOpen = false;
        doorCollider.enabled = true; // tutup balik
    }
}

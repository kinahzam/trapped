using UnityEngine;
using TMPro;

public class DiamondManager : MonoBehaviour
{
    public static DiamondManager instance;

    [Header("Diamond Settings")]
    [SerializeField] private int totalDiamonds = 3;
    private int collectedDiamonds = 0;

    [Header("UI")]
    [SerializeField] private TMP_Text diamondText;

    [Header("Next Level")]
    [SerializeField] private GameObject nextLevelDoor;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();

        if (nextLevelDoor != null)
            nextLevelDoor.SetActive(false);
    }

    public void CollectDiamond()
    {
        collectedDiamonds++;
        UpdateUI();

        if (collectedDiamonds >= totalDiamonds)
            UnlockNextLevel();
    }

    public int GetCollectedDiamonds()
    {
        return collectedDiamonds;
    }

    void UpdateUI()
    {
        if (diamondText != null)
            diamondText.text = collectedDiamonds + " / " + totalDiamonds;
    }

    void UnlockNextLevel()
    {
        if (nextLevelDoor != null)
            nextLevelDoor.SetActive(true);
    }
}

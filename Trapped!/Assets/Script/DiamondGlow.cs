using UnityEngine;

public class DiamondGlow : MonoBehaviour
{
    [Header("Glow Settings")]
    public float glowSpeed = 2f;
    public float minGlow = 0.2f;
    public float maxGlow = 0.8f;

    private Material diamondMat;

    void Start()
    {
        diamondMat = GetComponent<Renderer>().material;
        diamondMat.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        float emission = Mathf.Lerp(minGlow, maxGlow,
            (Mathf.Sin(Time.time * glowSpeed) + 1) / 2f);

        Color glowColor = diamondMat.color * emission;
        diamondMat.SetColor("_EmissionColor", glowColor);
    }
}

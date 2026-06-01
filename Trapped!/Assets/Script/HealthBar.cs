using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;

    void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();
    }

    public void SetMaxHealth(float max)
    {
        if (slider == null) return;
        slider.maxValue = max;
        slider.value = max;
    }

    public void SetHealth(float health)
    {
        if (slider == null) return;
        slider.value = health;
    }
}

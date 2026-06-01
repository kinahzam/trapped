using UnityEngine;

public class TitleScreen : MonoBehaviour
{
    public GameObject titlePanel;
    public GameObject menuPanel;

    void Start()
    {
        titlePanel.SetActive(true);
        menuPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
        {
            titlePanel.SetActive(false);
            menuPanel.SetActive(true);
            this.enabled = false; // stop check input
        }
    }
}

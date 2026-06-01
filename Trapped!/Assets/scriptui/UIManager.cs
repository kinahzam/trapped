using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject infoPanel;
    public GameObject trappedPanel;

    // PLAY BUTTON
    public void PlayGame()
    {
        Debug.Log("Play button clicked");
        Time.timeScale = 1f;
        SceneManager.LoadScene("Playground");
    }

    // INFO BUTTON
    public void OpenInfo()
    {
        infoPanel.SetActive(true);
        trappedPanel.SetActive(false);
    }

    // CLOSE INFO
    public void CloseInfo()
    {
        infoPanel.SetActive(false);
        trappedPanel.SetActive(true);
    }

    // RESTART LEVEL
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // QUIT GAME
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Quit");
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject levelSelectPanel;

    public void LoadGame1()
    {
        SceneManager.LoadScene("Game");
    }

    public void LoadGame2()
    {
        SceneManager.LoadScene("Game2");
    }

    public void showLevelSelect()
    {
        startPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
    }

    public void showMainMenu()
    {
        startPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
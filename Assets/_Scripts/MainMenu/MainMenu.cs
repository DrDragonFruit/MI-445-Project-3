using Unity.VectorGraphics;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string levelName;
    [SerializeField] private GameObject levelSelectMenu;
    [SerializeField] private GameObject settingsMenu;
    private bool settingsOpen = false;
    private bool levelSelectOpen = false;

    public void StartButton()
    {
        SceneManager.LoadScene(levelName);
    }

    public void OpenLevelSelectMenu()
    {
        if (levelSelectOpen)
            levelSelectOpen = false;
        else
        {
            levelSelectOpen = true;
        }

        levelSelectMenu.gameObject.SetActive(levelSelectOpen);
    }

    public void SelectLevel(string scene)
    {
        SceneManager.LoadScene(scene);
    }

    public void SettingsMenu()
    {
        if (settingsOpen)
            settingsOpen = false;
        else
            settingsOpen = true;

        settingsMenu.gameObject.SetActive(settingsOpen);
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}

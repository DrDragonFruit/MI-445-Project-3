using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string levelName;
    public void StartButton()
    {
        SceneManager.LoadScene(levelName);
    }

    //public void LevelSelectButton()
    //{

    //}

    //public void OptionsButton()
    //{

    //}

    public void QuitButton()
    {
        Application.Quit();
    }
}

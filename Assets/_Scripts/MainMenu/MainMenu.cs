using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartButton()
    {
        SceneManager.LoadScene("GreyboxLevel1 New");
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

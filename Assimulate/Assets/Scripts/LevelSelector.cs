using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    public void StartSandbox()
    {
        SceneManager.LoadScene(6);
    }
    public void StartTutorial()
    {
        SceneManager.LoadScene(1);
    }
    public void StartLevel1()
    {
        SceneManager.LoadScene(2);
    }
    public void StartLevel2()
    {
        SceneManager.LoadScene(3);
    }
    public void StartLevel3()
    {
        SceneManager.LoadScene(4);
    }
    public void StartLevel4()
    {
        SceneManager.LoadScene(5);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

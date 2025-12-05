using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); 
        }
    }


    public void LoadTitleScene()
    {
        SceneManager.LoadScene(0); 
    }
    public void LoadSignUpScene()
    {
        SceneManager.LoadScene(1); 
    }

    public void LoadRankScene()
    {
        SceneManager.LoadScene(2); 
    }


    public void LoadGameScene()
    {
        SceneManager.LoadScene(3); 
    }
    public void QuitGame()
    {
        Application.Quit();
    }

}

using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "Ebene1_Leitzentrale";

    public void NewGame() 
    {
        SceneManager.LoadScene(gameSceneName);

    }

    public void QuitGame()
    {
    UnityEditor.EditorApplication.isPlaying = false;  
    Application.Quit();                                
    }
}
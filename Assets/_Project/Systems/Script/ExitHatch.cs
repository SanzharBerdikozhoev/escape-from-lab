using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitHatch : MonoBehaviour, IUsable
{
    [SerializeField] string sceneName = "Surface";

    public string Hint => "Exit";

    public void Use()
    {
        SceneManager.LoadScene(sceneName);
    }
}
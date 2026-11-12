using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitHatch : MonoBehaviour, IUsable
{
    [SerializeField] string sceneName = "Surface";

    public string Hint => "Aussteigen";

    public void Use()
    {
        SceneManager.LoadScene(sceneName);
    }
}
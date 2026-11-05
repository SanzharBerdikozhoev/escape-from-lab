using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    bool used;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            LoadNext();
    }

    public void LoadNext()
    {
        if (used)
            return;
        used = true;

        int next = SceneManager.GetActiveScene().buildIndex + 1;

        // Уровни закончились: обратно в меню.
        if (next >= SceneManager.sceneCountInBuildSettings)
            next = 0;

        SceneManager.LoadScene(next);
    }
}

using UnityEngine;

public class ExitToMenuScript : MonoBehaviour
{
    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenuScene");
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class PauseScript : MonoBehaviour
{
    [SerializeField] private Canvas _pauseMenuCanvas;
    public static bool _isPaused = false;

    private void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (_isPaused)
            {
                Resume();
                Debug.Log("Resuming game");
            }
            else
            {
                Pause();
                Debug.Log("Pausing game");
            }
        }
    }

    public void Resume()
    {
        if(_pauseMenuCanvas == null)
            gameObject.GetComponentInParent<Canvas>().gameObject.SetActive(false);
        _pauseMenuCanvas.gameObject.SetActive(false); //falsity
        Debug.Log(_pauseMenuCanvas.gameObject.activeSelf);
        Time.timeScale = 1f;
        _isPaused = false;
    }
    public void Pause()
    {
        if (_pauseMenuCanvas == null)
            gameObject.GetComponentInParent<Canvas>().gameObject.SetActive(true);
        _pauseMenuCanvas.gameObject.SetActive(true); //truth nuke
        Debug.Log(_pauseMenuCanvas.gameObject.activeSelf);
        Time.timeScale = 0f;
        _isPaused = true;
    }
}

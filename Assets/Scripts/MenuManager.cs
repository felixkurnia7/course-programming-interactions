using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance { get; private set; }
    public bool isMainMenuShowing = true;
    public CanvasGroup canvasGroup;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(this);
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void ToggleMenu()
    {
        if (isMainMenuShowing)
        {
            isMainMenuShowing = false;
            canvasGroup.alpha = 0;
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1;
            return;
        }

        isMainMenuShowing = true;
        canvasGroup.alpha = 1;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0;
    }

    public void LoadLevel(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
        isMainMenuShowing = false;
        canvasGroup.alpha = 0;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1;
    }

    public void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

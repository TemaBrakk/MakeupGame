using UnityEngine;
using UnityEngine.UI;

public class UI
{
    private Button _menuButton;
    private Button _resumeButton;
    private Button _exitButton;

    private GameObject _menuWindow;

    public void Initialize(Button menuButton,
                           Button resumeButton,
                           Button exitButton,
                           GameObject menuWindow)
    {
        _menuButton = menuButton;
        _resumeButton = resumeButton;
        _exitButton = exitButton;
        
        _menuWindow = menuWindow;

        Subscribe();
    }

    private void Subscribe()
    {
        _menuButton.onClick.AddListener(OnMenuButtonClick);
        _resumeButton.onClick.AddListener(OnResumeButtonClick);
        _exitButton.onClick.AddListener(OnExitButtonClick);
    }

    private void OnMenuButtonClick()
    {
        _menuWindow.SetActive(true);
    }

    private void OnResumeButtonClick()
    {
        _menuWindow.SetActive(false);
    }

    private void OnExitButtonClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OnDestroy()
    {
        _menuButton.onClick.RemoveListener(OnMenuButtonClick);
        _resumeButton.onClick.RemoveListener(OnResumeButtonClick);
        _exitButton.onClick.RemoveListener(OnExitButtonClick);
    }
}

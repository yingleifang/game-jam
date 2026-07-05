using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] Button QuitGame;
    [SerializeField] Button StartGame;
    [SerializeField] string startSceneName = "上朝";

    private void Awake()
    {
        if (QuitGame != null)
        {
            QuitGame.onClick.AddListener(Quit);
        }

        if (StartGame != null)
        {
            StartGame.onClick.AddListener(StartGameScene);
        }
    }

    private void OnDestroy()
    {
        if (QuitGame != null)
        {
            QuitGame.onClick.RemoveListener(Quit);
        }

        if (StartGame != null)
        {
            StartGame.onClick.RemoveListener(StartGameScene);
        }
    }

    private void StartGameScene()
    {
        if (string.IsNullOrWhiteSpace(startSceneName))
        {
            Debug.LogWarning("Start scene name is empty.");
            return;
        }

        SceneManager.LoadScene(startSceneName);
    }

    private void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

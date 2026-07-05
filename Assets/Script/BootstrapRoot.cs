using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapRoot : MonoBehaviour
{
    private static BootstrapRoot instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        GameResources.TryApplyGlobalMouseCursor();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RemovePersistentBlackScreens();
    }

    private void RemovePersistentBlackScreens()
    {
        Transform[] children = GetComponentsInChildren<Transform>(true);
        foreach (Transform child in children)
        {
            if (child == transform || child.name != "Black Screen")
            {
                continue;
            }

            Destroy(child.gameObject);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PersistentSceneController : MonoBehaviour
{
    [Header("Loading")]
    [SerializeField] GameObject loadingUI;
    [SerializeField] Image fillBar;
    [SerializeField] Image King;
    [SerializeField] RectTransform startPosition;
    [SerializeField] RectTransform endPosition;
    [SerializeField] Sprite king1;
    [SerializeField] Sprite king2;
    [SerializeField] float loadingDuration = 2f;
    [SerializeField] float kingSpriteSwitchInterval = 0.1f;

    private Coroutine loadingRoutine;
    private Action loadingCompleteCallback;
    private bool shouldHideLoadingUIAfterSceneLoaded;

    public static PersistentSceneController Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<PersistentSceneController>();

                if (instance == null)
                {
                    GameObject controllerObject = new GameObject(nameof(PersistentSceneController));
                    instance = controllerObject.AddComponent<PersistentSceneController>();
                }
            }

            return instance;
        }
    }

    private static PersistentSceneController instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    public void PlayLoadingUI(Action onComplete = null)
    {
        if (loadingRoutine != null)
        {
            StopCoroutine(loadingRoutine);
        }

        loadingCompleteCallback = onComplete;
        loadingRoutine = StartCoroutine(PlayLoadingUIRoutine());
    }

    private IEnumerator PlayLoadingUIRoutine()
    {
        if (!HasLoadingReferences())
        {
            loadingRoutine = null;
            yield break;
        }

        if (loadingUI != null)
        {
            loadingUI.SetActive(true);
        }

        RectTransform kingRectTransform = King.rectTransform;
        fillBar.fillAmount = 0f;
        King.sprite = king1;
        kingRectTransform.position = startPosition.position;

        if (loadingDuration <= 0f)
        {
            fillBar.fillAmount = 1f;
            King.sprite = king2;
            kingRectTransform.position = endPosition.position;
            CompleteLoading();
            yield break;
        }

        float elapsed = 0f;
        float spriteSwitchTimer = 0f;
        bool isShowingKing1 = true;
        while (elapsed < loadingDuration)
        {
            float deltaTime = Time.deltaTime;
            elapsed += deltaTime;
            float progress = Mathf.Clamp01(elapsed / loadingDuration);

            fillBar.fillAmount = progress;
            kingRectTransform.position = Vector3.Lerp(startPosition.position, endPosition.position, progress);

            if (kingSpriteSwitchInterval > 0f)
            {
                spriteSwitchTimer += deltaTime;

                if (spriteSwitchTimer >= kingSpriteSwitchInterval)
                {
                    spriteSwitchTimer = 0f;
                    isShowingKing1 = !isShowingKing1;
                    King.sprite = isShowingKing1 ? king1 : king2;
                }
            }

            yield return null;
        }

        fillBar.fillAmount = 1f;
        King.sprite = king2;
        kingRectTransform.position = endPosition.position;
        CompleteLoading();
    }

    private void CompleteLoading()
    {
        loadingRoutine = null;

        Action onComplete = loadingCompleteCallback;
        loadingCompleteCallback = null;

        if (onComplete == null)
        {
            HideLoadingUI();
            return;
        }

        shouldHideLoadingUIAfterSceneLoaded = true;
        onComplete.Invoke();
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!shouldHideLoadingUIAfterSceneLoaded && !IsLoadingUIOrphaned())
        {
            return;
        }

        shouldHideLoadingUIAfterSceneLoaded = false;
        HideLoadingUI();
    }

    private void HideLoadingUI()
    {
        if (loadingUI != null)
        {
            loadingUI.SetActive(false);
        }
    }

    private bool HasLoadingReferences()
    {
        if (fillBar != null &&
            King != null &&
            startPosition != null &&
            endPosition != null &&
            king1 != null &&
            king2 != null)
        {
            return true;
        }

        Debug.LogWarning("PersistentSceneController loading UI references are not fully assigned.", this);
        return false;
    }

    private bool IsLoadingUIOrphaned()
    {
        return loadingUI != null &&
            loadingUI.activeSelf &&
            loadingRoutine == null &&
            loadingCompleteCallback == null;
    }
}

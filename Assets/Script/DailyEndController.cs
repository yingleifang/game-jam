using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class DailyEndController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button killCandleButton;

    [Header("Candles")]
    [SerializeField] private Image candle1;
    [SerializeField] private Image candle2;
    [SerializeField] private Image candle3;
    [SerializeField] private Image candle4;
    [SerializeField] private Image candle5;
    [SerializeField] private Image candle6;
    [SerializeField] private Image candle7;
    [SerializeField] private float candleFadeOutDuration = 0.6f;

    [Header("Scene Transition")]
    [SerializeField] private Image blackScreenImage;
    [SerializeField] private float waitAfterKillSeconds = 1f;
    [SerializeField] private float fadeToBlackDuration = 1f;
    [SerializeField] private float holdOnBlackSeconds = 2f;
    [SerializeField] private string nextSceneName = "上朝";
    [SerializeField] private string finalSceneName = "结局";    

    [SerializeField] private int finalDay = 1;
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip candleExtinguishSound;

    private Image[] candles;
    private bool hasKilledCandle;

    private void Awake()
    {
        candles = new[]
        {
            candle1,
            candle2,
            candle3,
            candle4,
            candle5,
            candle6,
            candle7
        };

        if (killCandleButton != null)
        {
            killCandleButton.onClick.AddListener(HandleKillCandleButtonClicked);
            Debug.Log($"{nameof(DailyEndController)} registered kill candle button listener.", this);

            if (killCandleButton.targetGraphic == null)
            {
                Debug.LogWarning($"{nameof(DailyEndController)} kill candle button has no Target Graphic. Bind the Button on the visible Image object, otherwise UI clicks may not reach it.", killCandleButton);
            }
        }
        else
        {
            Debug.LogWarning($"{nameof(DailyEndController)} kill candle button is not assigned.", this);
        }
    }

    private void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (audioSource == null)
        {
            audioSource = FindObjectOfType<AudioSource>();
        }

        int currentDay = Mathf.Max(1, CrossSceneData.Instance.CurrentDay);
        Debug.Log($"{nameof(DailyEndController)} started. CurrentDay={currentDay}, finalDay={finalDay}, nextSceneName='{nextSceneName}', finalSceneName='{finalSceneName}'.", this);
        SetExtinguishedCandleCount(currentDay - 1);
        SetBlackScreenAlpha(0f);
    }

    private void OnDestroy()
    {
        if (killCandleButton != null)
        {
            killCandleButton.onClick.RemoveListener(HandleKillCandleButtonClicked);
        }
    }

    private void HandleKillCandleButtonClicked()
    {
        Debug.Log($"{nameof(DailyEndController)} kill candle button clicked. hasKilledCandle={hasKilledCandle}.", this);

        if (hasKilledCandle)
        {
            return;
        }

        hasKilledCandle = true;

        int currentDay = Mathf.Max(1, CrossSceneData.Instance.CurrentDay);
        Debug.Log($"{nameof(DailyEndController)} extinguished candle for day {currentDay}. CurrentDay will advance after settlement.", this);

        if (killCandleButton != null)
        {
            killCandleButton.interactable = false;
        }

        StartCoroutine(ExtinguishCandleAndTransitionRoutine(currentDay));
    }

    private void SetExtinguishedCandleCount(int extinguishedCount)
    {
        if (candles == null)
        {
            return;
        }

        int clampedCount = Mathf.Clamp(extinguishedCount, 0, candles.Length);

        for (int i = 0; i < candles.Length; i++)
        {
            if (candles[i] != null)
            {
                bool shouldBeVisible = i >= clampedCount;
                SetImageAlpha(candles[i], shouldBeVisible ? 1f : 0f);
                candles[i].gameObject.SetActive(shouldBeVisible);
            }
        }
    }

    private IEnumerator TransitionToNextSceneRoutine()
    {
        Debug.Log($"{nameof(DailyEndController)} transition routine started. waitAfterKillSeconds={waitAfterKillSeconds}, fadeToBlackDuration={fadeToBlackDuration}.", this);

        if (waitAfterKillSeconds > 0f)
        {
            yield return new WaitForSeconds(waitAfterKillSeconds);
            Debug.Log($"{nameof(DailyEndController)} wait finished.", this);
        }

        EnsureBlackScreenImage();
        Debug.Log($"{nameof(DailyEndController)} black screen image ready={blackScreenImage != null}.", this);

        if (fadeToBlackDuration <= 0f)
        {
            SetBlackScreenAlpha(1f);
        }
        else
        {
            float elapsed = 0f;

            while (elapsed < fadeToBlackDuration)
            {
                elapsed += Time.deltaTime;
                SetBlackScreenAlpha(Mathf.Clamp01(elapsed / fadeToBlackDuration));
                yield return null;
            }

            SetBlackScreenAlpha(1f);
        }

        if (holdOnBlackSeconds > 0f)
        {
            yield return new WaitForSeconds(holdOnBlackSeconds);
        }

        LoadNextScene();
    }

    private IEnumerator ExtinguishCandleAndTransitionRoutine(int currentDay)
    {
        yield return FadeOutCandleRoutine(currentDay - 1);
        yield return TransitionToNextSceneRoutine();
    }

    private IEnumerator FadeOutCandleRoutine(int candleIndex)
    {
        if (candles == null || candleIndex < 0 || candleIndex >= candles.Length || candles[candleIndex] == null)
        {
            yield break;
        }

        Image candle = candles[candleIndex];
        candle.gameObject.SetActive(true);
        PlayCandleExtinguishSound();

        Color startColor = candle.color;
        float startAlpha = startColor.a;

        if (candleFadeOutDuration <= 0f)
        {
            SetImageAlpha(candle, 0f);
            candle.gameObject.SetActive(false);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < candleFadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / candleFadeOutDuration);
            SetImageAlpha(candle, Mathf.Lerp(startAlpha, 0f, progress));
            yield return null;
        }

        SetImageAlpha(candle, 0f);
        candle.gameObject.SetActive(false);
    }

    private void EnsureBlackScreenImage()
    {
        if (blackScreenImage != null)
        {
            blackScreenImage.gameObject.SetActive(true);
            blackScreenImage.transform.SetAsLastSibling();
            return;
        }

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            canvas = FindObjectOfType<Canvas>();
        }

        if (canvas == null)
        {
            Debug.LogWarning($"{nameof(DailyEndController)} could not find a Canvas for black screen fade.", this);
            return;
        }

        GameObject blackScreenObject = new GameObject("Black Screen", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        blackScreenObject.transform.SetParent(canvas.transform, false);
        blackScreenObject.transform.SetAsLastSibling();

        RectTransform rectTransform = blackScreenObject.GetComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        blackScreenImage = blackScreenObject.GetComponent<Image>();
        blackScreenImage.raycastTarget = true;
    }

    private void SetBlackScreenAlpha(float alpha)
    {
        if (blackScreenImage == null)
        {
            return;
        }

        Color color = Color.black;
        color.a = Mathf.Clamp01(alpha);
        blackScreenImage.color = color;
        blackScreenImage.gameObject.SetActive(alpha > 0f);
    }

    private void SetImageAlpha(Image image, float alpha)
    {
        if (image == null)
        {
            return;
        }

        Color color = image.color;
        color.a = Mathf.Clamp01(alpha);
        image.color = color;
    }

    private void PlayCandleExtinguishSound()
    {
        if (candleExtinguishSound == null)
        {
            return;
        }

        if (audioSource != null)
        {
            audioSource.PlayOneShot(candleExtinguishSound);
            return;
        }

        AudioSource.PlayClipAtPoint(candleExtinguishSound, Vector3.zero);
    }

    private void LoadNextScene()
    {
        int completedDay = Mathf.Max(1, CrossSceneData.Instance.CurrentDay);
        bool shouldLoadFinalScene = completedDay >= finalDay;
        CrossSceneData.Instance.SetCurrentDay(completedDay + 1);
        Debug.Log($"{nameof(DailyEndController)} settlement completed for day {completedDay}. New CurrentDay={CrossSceneData.Instance.CurrentDay}.", this);

        string sceneToLoad = shouldLoadFinalScene ? finalSceneName : nextSceneName;

        if (string.IsNullOrWhiteSpace(sceneToLoad))
        {
            Debug.LogWarning($"{nameof(DailyEndController)} scene name is empty. CompletedDay={completedDay}, CurrentDay={CrossSceneData.Instance.CurrentDay}, finalDay={finalDay}.", this);
            return;
        }

        bool canLoadScene = Application.CanStreamedLevelBeLoaded(sceneToLoad);
        Debug.Log($"{nameof(DailyEndController)} trying to load scene '{sceneToLoad}'. CompletedDay={completedDay}, CurrentDay={CrossSceneData.Instance.CurrentDay}, finalDay={finalDay}, CanStreamedLevelBeLoaded={canLoadScene}.", this);

        if (!shouldLoadFinalScene && !canLoadScene && sceneToLoad != "上朝" && Application.CanStreamedLevelBeLoaded("上朝"))
        {
            Debug.LogWarning($"{nameof(DailyEndController)} configured scene '{sceneToLoad}' is not loadable. Falling back to '上朝'.", this);
            sceneToLoad = "上朝";
            canLoadScene = true;
        }

        if (!canLoadScene)
        {
            Debug.LogError($"{nameof(DailyEndController)} cannot load scene '{sceneToLoad}'. Check that the scene name matches exactly and is added to Build Settings.", this);
            return;
        }

        try
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"{nameof(DailyEndController)} failed to load scene '{sceneToLoad}': {exception}", this);
        }
    }
}

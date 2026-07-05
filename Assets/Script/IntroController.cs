using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IntroController : MonoBehaviour
{
    [Header("Intro Settings")]
    [SerializeField] private Image introImage;
    [SerializeField] private Vector2 targetAnchoredPosition;
    [SerializeField] private float moveDuration = 1f;
    [SerializeField] private float scaleDuration = 1f;
    [SerializeField] private float scaleMultiplier = 1.5f;
    [SerializeField] private bool playOnStart = true;

    [Header("Scene Transition")]
    [SerializeField] private string nextSceneName = "上朝";
    [SerializeField] private Image blackScreenImage;
    [SerializeField] private float holdBeforeFadeSeconds = 2f;
    [SerializeField] private float fadeToBlackDuration = 1f;

    [SerializeField] TextMeshProUGUI line1;
    [SerializeField] TextMeshProUGUI line2;
    [SerializeField] TextMeshProUGUI line3;
    [SerializeField] TextMeshProUGUI line4;
    [SerializeField] TextMeshProUGUI line5;
    [SerializeField] TextMeshProUGUI line6;
    private RectTransform introRectTransform;
    private Coroutine introRoutine;
    private TextMeshProUGUI[] introLines;
    private bool isLoadingNextScene;

    private void Awake()
    {
        if (introImage == null)
        {
            introImage = GetComponent<Image>();
        }

        if (introImage != null)
        {
            introRectTransform = introImage.rectTransform;
        }

        introLines = new[] { line1, line2, line3, line4, line5, line6 };
        SetBlackScreenAlpha(0f);
    }

    private void Start()
    {
        if (playOnStart)
        {
            PlayIntro();
        }
    }

    public void PlayIntro()
    {
        if (introRectTransform == null)
        {
            Debug.LogWarning("IntroController needs an introImage with a RectTransform.", this);
            return;
        }

        if (introRoutine != null)
        {
            StopCoroutine(introRoutine);
        }

        introRoutine = StartCoroutine(PlayIntroRoutine());
    }

    private IEnumerator PlayIntroRoutine()
    {
        Vector2 startPosition = introRectTransform.anchoredPosition;
        Vector3 startScale = introRectTransform.localScale;
        Vector3 targetScale = startScale * scaleMultiplier;

        SetLineAlpha(0f);

        yield return AnimatePositionAndFadeInLines(startPosition, targetAnchoredPosition, moveDuration);
        yield return AnimateScaleAndFadeOutLines(startScale, targetScale, scaleDuration);

        if (holdBeforeFadeSeconds > 0f)
        {
            yield return new WaitForSeconds(holdBeforeFadeSeconds);
        }

        yield return FadeToBlackRoutine();

        introRoutine = null;
        LoadNextScene();
    }

    private IEnumerator FadeToBlackRoutine()
    {
        EnsureBlackScreenImage();

        if (fadeToBlackDuration <= 0f)
        {
            SetBlackScreenAlpha(1f);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < fadeToBlackDuration)
        {
            elapsed += Time.deltaTime;
            SetBlackScreenAlpha(Mathf.Clamp01(elapsed / fadeToBlackDuration));
            yield return null;
        }

        SetBlackScreenAlpha(1f);
    }

    private IEnumerator AnimatePositionAndFadeInLines(Vector2 from, Vector2 to, float duration)
    {
        if (duration <= 0f)
        {
            introRectTransform.anchoredPosition = to;
            SetLineAlpha(1f);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            introRectTransform.anchoredPosition = Vector2.Lerp(from, to, progress);
            UpdateLineFadeIn(progress);
            yield return null;
        }

        introRectTransform.anchoredPosition = to;
        SetLineAlpha(1f);
    }

    private IEnumerator AnimateScaleAndFadeOutLines(Vector3 from, Vector3 to, float duration)
    {
        if (duration <= 0f)
        {
            introRectTransform.localScale = to;
            SetLineAlpha(0f);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            introRectTransform.localScale = Vector3.Lerp(from, to, progress);
            SetLineAlpha(1f - progress);
            yield return null;
        }

        introRectTransform.localScale = to;
        SetLineAlpha(0f);
    }

    private void UpdateLineFadeIn(float progress)
    {
        if (introLines == null || introLines.Length == 0)
        {
            return;
        }

        float lineProgressLength = 1f / introLines.Length;
        for (int i = 0; i < introLines.Length; i++)
        {
            float lineStart = lineProgressLength * i;
            float alpha = Mathf.InverseLerp(lineStart, lineStart + lineProgressLength, progress);
            SetLineAlpha(introLines[i], alpha);
        }
    }

    private void SetLineAlpha(float alpha)
    {
        if (introLines == null)
        {
            return;
        }

        for (int i = 0; i < introLines.Length; i++)
        {
            SetLineAlpha(introLines[i], alpha);
        }
    }

    private void SetLineAlpha(TextMeshProUGUI line, float alpha)
    {
        if (line == null)
        {
            return;
        }

        Color color = line.color;
        color.a = alpha;
        line.color = color;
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
            Debug.LogWarning($"{nameof(IntroController)} could not find a Canvas for black screen fade.", this);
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
        SetBlackScreenAlpha(0f);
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

    private void LoadNextScene()
    {
        if (isLoadingNextScene)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogWarning($"{nameof(IntroController)} next scene name is empty.", this);
            return;
        }

        isLoadingNextScene = true;
        SceneManager.LoadScene(nextSceneName);
    }
}

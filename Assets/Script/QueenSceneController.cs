using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class QueenSceneController : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] Sprite do1;
    [SerializeField] Sprite do2;
    [SerializeField] Sprite re1;
    [SerializeField] Sprite re2;
    [SerializeField] Sprite mi1;
    [SerializeField] Sprite mi2;
    [SerializeField] Sprite fa1;
    [SerializeField] Sprite fa2;
    [SerializeField] Sprite sol1;
    [SerializeField] Sprite sol2;
    [SerializeField] Sprite la1;
    [SerializeField] Sprite la2;
    [SerializeField] Sprite xi1;
    [SerializeField] Sprite xi2;
    [SerializeField] Sprite do21;
    [SerializeField] Sprite do22;

    [Header("Images")]
    [SerializeField] Image doImage;
    [SerializeField] Image reImage;
    [SerializeField] Image miImage;
    [SerializeField] Image faImage;
    [SerializeField] Image solImage;
    [SerializeField] Image laImage;
    [SerializeField] Image xiImage;
    [SerializeField] Image do2Image;

    [Header("Buttons")]
    [SerializeField] Button doButton;
    [SerializeField] Button reButton;
    [SerializeField] Button miButton;
    [SerializeField] Button faButton;
    [SerializeField] Button solButton;
    [SerializeField] Button laButton;
    [SerializeField] Button xiButton;
    [SerializeField] Button do2Button;  

    [Header("Audio")]
    [SerializeField] AudioClip do_;
    [SerializeField] AudioClip re_;
    [SerializeField] AudioClip mi_;
    [SerializeField] AudioClip fa_;
    [SerializeField] AudioClip sol_;
    [SerializeField] AudioClip la_;
    [SerializeField] AudioClip xi_;
    [SerializeField] AudioClip do2_;

    [SerializeField] float imageSwitchInterval = 0.08f;

    [SerializeField] AudioSource audioSource;

    [Header("Gameplay")]
    [SerializeField] DailyMusicContainer dailyMusicContainer;
    [SerializeField] MusicSheet musicSheet;
    [SerializeField] float firstAudioDelay = 1f;
    [SerializeField] float betweenAudioDelay = 1f;
    [SerializeField] float notePopUpInterval = 0.6f;
    [SerializeField] float notePopUpSpacing = 48f;
    [SerializeField] float notePopUpRiseDistance = 80f;
    [SerializeField] float notePopUpRiseDuration = 1.1f;
    [SerializeField] float notePopUpFadeDelay = 0.35f;
    [SerializeField] float notePopUpFadeDuration = 0.9f;
    [SerializeField] float wrongFlashDuration = 0.2f;
    [SerializeField] Image notePopUpImagePrefab;
    [SerializeField] string nextSceneName = "结算";
    [SerializeField] string settlementSceneName = "结算";
    [SerializeField] int settlementDay;

    [Header("Music Sheet")]
    [SerializeField] RectTransform musicSheetParent;
    [SerializeField] VerticalLayoutGroup notePopUpPosition;
    readonly List<ImageFlashBinding> imageFlashBindings = new List<ImageFlashBinding>();
    readonly Dictionary<DailyMusicNoteType, ImageFlashBinding> noteBindings = new Dictionary<DailyMusicNoteType, ImageFlashBinding>();
    readonly List<GameObject> activePopUps = new List<GameObject>();

    Coroutine gameplayRoutine;
    IReadOnlyList<DailyMusicNoteType> currentAnswer;
    int currentAnswerIndex;
    bool acceptingInput;
    bool isEndingScene;

    void Awake()
    {
        imageFlashBindings.Clear();
        noteBindings.Clear();
        imageFlashBindings.Add(new ImageFlashBinding(doImage, do1, do2, doButton));
        imageFlashBindings.Add(new ImageFlashBinding(reImage, re1, re2, reButton));
        imageFlashBindings.Add(new ImageFlashBinding(miImage, mi1, mi2, miButton));
        imageFlashBindings.Add(new ImageFlashBinding(faImage, fa1, fa2, faButton));
        imageFlashBindings.Add(new ImageFlashBinding(solImage, sol1, sol2, solButton));
        imageFlashBindings.Add(new ImageFlashBinding(laImage, la1, la2, laButton));
        imageFlashBindings.Add(new ImageFlashBinding(xiImage, xi1, xi2, xiButton));
        imageFlashBindings.Add(new ImageFlashBinding(do2Image, do21, do22, do2Button));

        foreach (ImageFlashBinding binding in imageFlashBindings)
        {
            AddHoverListener(binding);
        }

        RegisterButton(DailyMusicNoteType.@do, imageFlashBindings[0]);
        RegisterButton(DailyMusicNoteType.re, imageFlashBindings[1]);
        RegisterButton(DailyMusicNoteType.mi, imageFlashBindings[2]);
        RegisterButton(DailyMusicNoteType.fa, imageFlashBindings[3]);
        RegisterButton(DailyMusicNoteType.so, imageFlashBindings[4]);
        RegisterButton(DailyMusicNoteType.la, imageFlashBindings[5]);
        RegisterButton(DailyMusicNoteType.xi, imageFlashBindings[6]);
        RegisterButton(DailyMusicNoteType.do2, imageFlashBindings[7]);

        if (musicSheet == null && musicSheetParent != null)
        {
            musicSheet = musicSheetParent.GetComponentInChildren<MusicSheet>(true);
        }

        if (dailyMusicContainer == null)
        {
            dailyMusicContainer = Resources.Load<DailyMusicContainer>(nameof(DailyMusicContainer));
        }

        if (musicSheet != null)
        {
            musicSheet.SetNoteSprites(
                do1,
                do2,
                re1,
                re2,
                mi1,
                mi2,
                fa1,
                fa2,
                sol1,
                sol2,
                la1,
                la2,
                xi1,
                xi2,
                do21,
                do22);
        }
    }

    void OnEnable()
    {
        foreach (ImageFlashBinding binding in imageFlashBindings)
        {
            binding.Start(this, imageSwitchInterval);
        }

        gameplayRoutine = StartCoroutine(PlayDayRoutine());
    }

    void OnDisable()
    {
        acceptingInput = false;

        if (gameplayRoutine != null)
        {
            StopCoroutine(gameplayRoutine);
            gameplayRoutine = null;
        }

        foreach (ImageFlashBinding binding in imageFlashBindings)
        {
            binding.Stop(this);
        }

        SetButtonsInteractable(false);
        ClearPopUps();
    }

    void RegisterButton(DailyMusicNoteType noteType, ImageFlashBinding binding)
    {
        noteBindings[noteType] = binding;

        if (binding.Button != null)
        {
            binding.Button.onClick.AddListener(() => HandleNoteButtonClicked(noteType));
        }
    }

    IEnumerator PlayDayRoutine()
    {
        SetButtonsInteractable(false);
        ClearPopUps();
        musicSheet?.ResetNotes();

        if (dailyMusicContainer == null || audioSource == null)
        {
            Debug.LogWarning($"{nameof(QueenSceneController)} is missing DailyMusicContainer or AudioSource.");
            yield break;
        }

        int currentDay = Mathf.Max(1, CrossSceneData.Instance.CurrentDay);

        yield return new WaitForSeconds(firstAudioDelay);
        yield return PlayPromptAndWaitForAnswer(currentDay, DailyMusicClipType.Audio1);

        yield return new WaitForSeconds(betweenAudioDelay);
        yield return PlayPromptAndWaitForAnswer(currentDay, DailyMusicClipType.Audio2);

        yield return new WaitForSeconds(betweenAudioDelay);
        AudioClip finalClip = null;
        dailyMusicContainer.TryGetAudioClip(currentDay, DailyMusicClipType.Audio3, out finalClip);
        PlayAudio(finalClip);

        if (finalClip != null)
        {
            yield return new WaitForSeconds(finalClip.length);
        }

        EndQueenScene();
    }

    IEnumerator PlayPromptAndWaitForAnswer(int dayNumber, DailyMusicClipType clipType)
    {
        ClearPopUps();
        musicSheet?.ResetNotes();

        if (!dailyMusicContainer.TryGetAnswer(dayNumber, clipType, out currentAnswer) || currentAnswer.Count == 0)
        {
            Debug.LogWarning($"No answer configured for day {dayNumber} {clipType}.");
            yield break;
        }

        musicSheet?.PrepareNotes(currentAnswer, notePopUpImagePrefab, imageSwitchInterval);

        AudioClip clip = null;
        dailyMusicContainer.TryGetAudioClip(dayNumber, clipType, out clip);

        Coroutine popUpRoutine = StartCoroutine(ShowAnswerPopUps(currentAnswer, clip));
        PlayAudio(clip);

        if (clip != null)
        {
            yield return new WaitForSeconds(clip.length);
        }

        if (popUpRoutine != null)
        {
            yield return popUpRoutine;
        }

        currentAnswerIndex = 0;
        acceptingInput = true;
        SetButtonsInteractable(true);

        while (acceptingInput)
        {
            yield return null;
        }

        SetButtonsInteractable(false);
    }

    IEnumerator ShowAnswerPopUps(IReadOnlyList<DailyMusicNoteType> answer, AudioClip clip)
    {
        float popUpInterval = GetNotePopUpInterval(answer, clip);

        for (int i = 0; i < answer.Count; i++)
        {
            CreateNotePopUp(answer[i], i, answer.Count);
            yield return new WaitForSeconds(popUpInterval);
        }
    }

    float GetNotePopUpInterval(IReadOnlyList<DailyMusicNoteType> answer, AudioClip clip)
    {
        if (clip == null || answer == null || answer.Count <= 1)
        {
            return notePopUpInterval;
        }

        return Mathf.Max(notePopUpInterval, clip.length / answer.Count);
    }

    void HandleNoteButtonClicked(DailyMusicNoteType noteType)
    {
        if (!acceptingInput || currentAnswer == null || currentAnswerIndex >= currentAnswer.Count)
        {
            return;
        }

        PlayNoteSfx(noteType);

        if (noteType != currentAnswer[currentAnswerIndex])
        {
            if (noteBindings.TryGetValue(noteType, out ImageFlashBinding wrongBinding))
            {
                wrongBinding.FlashWrong(this, wrongFlashDuration);
            }

            return;
        }

        musicSheet?.ShowNote(currentAnswerIndex, noteType);
        currentAnswerIndex++;

        if (currentAnswerIndex >= currentAnswer.Count)
        {
            acceptingInput = false;
        }
    }

    void CreateNotePopUp(DailyMusicNoteType noteType, int noteIndex, int noteCount)
    {
        if (notePopUpPosition == null)
        {
            return;
        }

        Image noteImage = notePopUpImagePrefab != null
            ? Instantiate(notePopUpImagePrefab, notePopUpPosition.transform)
            : CreateRuntimeNoteImage(notePopUpPosition.transform);

        LayoutElement layoutElement = noteImage.GetComponent<LayoutElement>();
        if (layoutElement == null)
        {
            layoutElement = noteImage.gameObject.AddComponent<LayoutElement>();
        }

        layoutElement.ignoreLayout = true;
        noteImage.sprite = GetFirstSprite(noteType);
        noteImage.color = Color.white;
        noteImage.rectTransform.anchoredPosition = new Vector2(GetPopUpX(noteIndex, noteCount), 0f);
        activePopUps.Add(noteImage.gameObject);
        StartCoroutine(AnimateNotePopUp(noteImage));
    }

    Image CreateRuntimeNoteImage(Transform parent)
    {
        GameObject noteObject = new GameObject("Note Pop Up", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
        noteObject.transform.SetParent(parent, false);

        RectTransform rectTransform = noteObject.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(60f, 60f);
        noteObject.GetComponent<LayoutElement>().ignoreLayout = true;
        return noteObject.GetComponent<Image>();
    }

    float GetPopUpX(int noteIndex, int noteCount)
    {
        if (noteCount <= 1)
        {
            return 0f;
        }

        return (noteIndex - (noteCount - 1) * 0.5f) * notePopUpSpacing;
    }

    IEnumerator AnimateNotePopUp(Image noteImage)
    {
        RectTransform rectTransform = noteImage.rectTransform;
        Vector2 startPosition = rectTransform.anchoredPosition;
        Vector2 endPosition = startPosition + Vector2.up * notePopUpRiseDistance;
        Color startColor = noteImage.color;
        float duration = Mathf.Max(notePopUpRiseDuration, notePopUpFadeDelay + notePopUpFadeDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float moveT = notePopUpRiseDuration > 0f ? Mathf.Clamp01(elapsed / notePopUpRiseDuration) : 1f;
            float fadeElapsed = Mathf.Max(0f, elapsed - notePopUpFadeDelay);
            float fadeT = notePopUpFadeDuration > 0f ? Mathf.Clamp01(fadeElapsed / notePopUpFadeDuration) : 1f;
            rectTransform.anchoredPosition = Vector2.Lerp(startPosition, endPosition, moveT);
            noteImage.color = new Color(startColor.r, startColor.g, startColor.b, Mathf.Lerp(startColor.a, 0f, fadeT));
            yield return null;
        }

        activePopUps.Remove(noteImage.gameObject);
        Destroy(noteImage.gameObject);
    }

    void PlayAudio(int dayNumber, DailyMusicClipType clipType)
    {
        if (dailyMusicContainer.TryGetAudioClip(dayNumber, clipType, out AudioClip clip))
        {
            PlayAudio(clip);
        }
    }

    void PlayAudio(AudioClip clip)
    {
        if (audioSource == null || clip == null)
        {
            return;
        }

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }

    void PlayNoteSfx(DailyMusicNoteType noteType)
    {
        AudioClip clip = GetNoteClip(noteType);

        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    void SetButtonsInteractable(bool interactable)
    {
        foreach (ImageFlashBinding binding in imageFlashBindings)
        {
            if (binding.Button != null)
            {
                binding.Button.interactable = interactable;
            }
        }
    }

    void ClearPopUps()
    {
        foreach (GameObject popUp in activePopUps)
        {
            if (popUp != null)
            {
                Destroy(popUp);
            }
        }

        activePopUps.Clear();
    }

    void EndQueenScene()
    {
        if (isEndingScene)
        {
            return;
        }

        string sceneToLoad = GetSceneToLoadAfterQueenInteraction();

        if (string.IsNullOrWhiteSpace(sceneToLoad))
        {
            Debug.LogWarning($"{nameof(QueenSceneController)} scene name is empty.", this);
            return;
        }

        isEndingScene = true;
        acceptingInput = false;
        SetButtonsInteractable(false);
        PersistentSceneController.Instance.PlayLoadingUI(LoadNextScene);
    }

    string GetSceneToLoadAfterQueenInteraction()
    {
        int currentDay = Mathf.Max(1, CrossSceneData.Instance.CurrentDay);
        if (settlementDay > 0 && currentDay == settlementDay)
        {
            return settlementSceneName;
        }

        return nextSceneName;
    }

    void LoadNextScene()
    {
        string sceneToLoad = GetSceneToLoadAfterQueenInteraction();

        if (string.IsNullOrWhiteSpace(sceneToLoad))
        {
            Debug.LogWarning($"{nameof(QueenSceneController)} scene name is empty.", this);
            return;
        }

        SceneManager.LoadScene(sceneToLoad);
    }

    Sprite GetFirstSprite(DailyMusicNoteType noteType)
    {
        switch (noteType)
        {
            case DailyMusicNoteType.@do:
                return do1;
            case DailyMusicNoteType.re:
                return re1;
            case DailyMusicNoteType.mi:
                return mi1;
            case DailyMusicNoteType.fa:
                return fa1;
            case DailyMusicNoteType.so:
                return sol1;
            case DailyMusicNoteType.la:
                return la1;
            case DailyMusicNoteType.xi:
                return xi1;
            case DailyMusicNoteType.do2:
                return do21;
            default:
                return null;
        }
    }

    AudioClip GetNoteClip(DailyMusicNoteType noteType)
    {
        switch (noteType)
        {
            case DailyMusicNoteType.@do:
                return do_;
            case DailyMusicNoteType.re:
                return re_;
            case DailyMusicNoteType.mi:
                return mi_;
            case DailyMusicNoteType.fa:
                return fa_;
            case DailyMusicNoteType.so:
                return sol_;
            case DailyMusicNoteType.la:
                return la_;
            case DailyMusicNoteType.xi:
                return xi_;
            case DailyMusicNoteType.do2:
                return do2_;
            default:
                return null;
        }
    }

    void AddHoverListener(ImageFlashBinding binding)
    {
        if (binding.Button == null)
        {
            return;
        }

        EventTrigger trigger = binding.Button.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = binding.Button.gameObject.AddComponent<EventTrigger>();
        }

        EventTrigger.Entry pointerEnterEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter
        };
        pointerEnterEntry.callback.AddListener(_ => binding.Stop(this));
        trigger.triggers.Add(pointerEnterEntry);

        EventTrigger.Entry pointerExitEntry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerExit
        };
        pointerExitEntry.callback.AddListener(_ => binding.Start(this, imageSwitchInterval));
        trigger.triggers.Add(pointerExitEntry);
    }

    sealed class ImageFlashBinding
    {
        readonly Image image;
        readonly Sprite sprite1;
        readonly Sprite sprite2;
        Coroutine flashRoutine;
        Coroutine wrongFlashRoutine;

        public Button Button { get; }

        public ImageFlashBinding(Image image, Sprite sprite1, Sprite sprite2, Button button)
        {
            this.image = image;
            this.sprite1 = sprite1;
            this.sprite2 = sprite2;
            Button = button;
        }

        public void Start(MonoBehaviour owner, float interval)
        {
            Stop(owner);

            if (image == null || sprite1 == null || sprite2 == null)
            {
                return;
            }

            image.sprite = sprite1;
            flashRoutine = owner.StartCoroutine(Flash(interval));
        }

        public void Stop(MonoBehaviour owner)
        {
            if (flashRoutine == null)
            {
                return;
            }

            owner.StopCoroutine(flashRoutine);
            flashRoutine = null;
        }

        public void FlashWrong(MonoBehaviour owner, float duration)
        {
            if (image == null)
            {
                return;
            }

            if (wrongFlashRoutine != null)
            {
                owner.StopCoroutine(wrongFlashRoutine);
            }

            wrongFlashRoutine = owner.StartCoroutine(FlashWrongRoutine(duration));
        }

        IEnumerator Flash(float interval)
        {
            WaitForSeconds wait = new WaitForSeconds(interval);
            bool useFirstSprite = false;

            while (true)
            {
                image.sprite = useFirstSprite ? sprite1 : sprite2;
                useFirstSprite = !useFirstSprite;
                yield return wait;
            }
        }

        IEnumerator FlashWrongRoutine(float duration)
        {
            Color originalColor = image.color;
            image.color = Color.red;
            yield return new WaitForSeconds(duration);
            image.color = originalColor;
            wrongFlashRoutine = null;
        }
    }
}

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DailyTaskController : MonoBehaviour
{

    [Header("政务")]
    [SerializeField] DailyTaskContainer dailyTaskContainer;
    [SerializeField] TextMeshProUGUI TaskContent;
    [SerializeField] TextMeshProUGUI Option1;
    [SerializeField] TextMeshProUGUI Option2;
    [SerializeField] TextMeshProUGUI Option3;
    [SerializeField] Button option1Button;
    [SerializeField] Button option2Button;
    [SerializeField] Button option3Button;
    [SerializeField] Button OpenStatDisplay;

    [SerializeField] Button RightAnswerPopUp;
    [SerializeField] Button WrongAnswerPopUp;
    [SerializeField] TextMeshProUGUI WrongAnswerPopUpText;
    [SerializeField] TextMeshProUGUI RightAnswerPopUpText;
    [SerializeField] string queenSceneName = "王后互动";

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip pageTurnSound;

    List<List<string>> rightAnswerDialogues = new List<List<string>>
    {
        new List<string> { "您的决断一如往昔。", "没了您，我们可怎么办" ,"多么高明的判断！", "臣等谨遵王命。", "陛下英明！"},
        new List<string> { "您的决断一如往昔。", "没了您，我们可怎么办" ,"多么高明的判断！", "臣等谨遵王命。", "陛下英明！"},
        new List<string> { "你做得真好，亲爱的。", "我就知道你可以。" ,"别太累了。", "你不是一个人。", "慢慢来，别着急。"},
        new List<string> { "你做得真好，亲爱的。", "我就知道你可以。" ,"别太累了。", "你不是一个人。", "慢慢来，别着急。"},
        new List<string> { "你做得真好，亲爱的。", "我就知道你可以。" ,"别太累了。", "你不是一个人。", "慢慢来，别着急。"},
        new List<string> { "还不睁眼吗？", "没有人在等了。" ,"你在逃避什么？", "没有听到钟声吗？"},
        new List<string> { "答对了。可那又怎样？", "该记起来了。" ,"你送别的不是将军。", "只剩最后一根蜡烛了。","孔雀的眼里映出了什么？"},
    };
    private const int KingdomStatReward = 2;

    private int currentTaskIndex;
    private int currentDay;
    private DailyGovernmentTask currentTask;
    private DailyTaskOptionType option1Type;
    private DailyTaskOptionType option2Type;
    private DailyTaskOptionType option3Type;

    private void Awake()
    {
        option1Button.onClick.AddListener(HandleOption1Clicked);
        option2Button.onClick.AddListener(HandleOption2Clicked);
        option3Button.onClick.AddListener(HandleOption3Clicked);
        RightAnswerPopUp.onClick.AddListener(AdvanceToNextTask);
        WrongAnswerPopUp.onClick.AddListener(AdvanceToNextTask);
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

        currentDay = Mathf.Max(1, CrossSceneData.Instance.CurrentDay);
        currentTaskIndex = 0;
        EnsureDailyTaskContainer();
        HidePopUps();
        ShowCurrentTask();
    }

    private void OnDestroy()
    {
        option1Button.onClick.RemoveListener(HandleOption1Clicked);
        option2Button.onClick.RemoveListener(HandleOption2Clicked);
        option3Button.onClick.RemoveListener(HandleOption3Clicked);
        RightAnswerPopUp.onClick.RemoveListener(AdvanceToNextTask);
        WrongAnswerPopUp.onClick.RemoveListener(AdvanceToNextTask);
    }

    private void ShowCurrentTask()
    {
        if (dailyTaskContainer == null ||
            !dailyTaskContainer.TryGetTask(currentDay, currentTaskIndex, out DailyGovernmentTask task))
        {
            EndDailyTasks();
            return;
        }

        currentTask = task;
        TaskContent.text = task.Description;
        ShuffleOptions(out option1Type, out option2Type, out option3Type);
        Option1.text = task.GetOption(option1Type);
        Option2.text = task.GetOption(option2Type);
        Option3.text = task.GetOption(option3Type);
        SetOptionButtonsInteractable(true);
        PlayPageTurnSound();
    }

    private void HandleOptionClicked(DailyTaskOptionType optionType)
    {
        if (optionType == DailyTaskOptionType.Correct)
        {
            CrossSceneData.Instance.AddKingdomStat(KingdomStatReward);
            ShowRightAnswerPopUp();
            return;
        }

        ShowWrongAnswerPopUp();
    }

    private void ShowRightAnswerPopUp()
    {
        if (RightAnswerPopUpText != null)
        {
            RightAnswerPopUpText.text = GetRandomRightAnswerDialogue();
        }

        ShowPopUp(RightAnswerPopUp);
    }

    private string GetRandomRightAnswerDialogue()
    {
        int dialogueIndex = currentDay - 1;

        if (dialogueIndex < 0 || dialogueIndex >= rightAnswerDialogues.Count)
        {
            return string.Empty;
        }

        List<string> dialogues = rightAnswerDialogues[dialogueIndex];
        if (dialogues == null || dialogues.Count == 0)
        {
            return string.Empty;
        }

        return dialogues[UnityEngine.Random.Range(0, dialogues.Count)];
    }

    private void ShowWrongAnswerPopUp()
    {
        if (WrongAnswerPopUpText != null)
        {
            WrongAnswerPopUpText.text = currentTask != null ? currentTask.WrongOptionDialogue : string.Empty;
        }

        ShowPopUp(WrongAnswerPopUp);
    }

    private void HandleOption1Clicked()
    {
        HandleOptionClicked(option1Type);
    }

    private void HandleOption2Clicked()
    {
        HandleOptionClicked(option2Type);
    }

    private void HandleOption3Clicked()
    {
        HandleOptionClicked(option3Type);
    }

    private void ShowPopUp(Button popUp)
    {
        SetOptionButtonsInteractable(false);
        RightAnswerPopUp.gameObject.SetActive(popUp == RightAnswerPopUp);
        WrongAnswerPopUp.gameObject.SetActive(popUp == WrongAnswerPopUp);
    }

    private void AdvanceToNextTask()
    {
        HidePopUps();
        currentTaskIndex++;
        ShowCurrentTask();
    }

    private void HidePopUps()
    {
        RightAnswerPopUp.gameObject.SetActive(false);
        WrongAnswerPopUp.gameObject.SetActive(false);
    }

    private void PlayPageTurnSound()
    {
        if (pageTurnSound == null)
        {
            return;
        }

        if (audioSource != null)
        {
            audioSource.PlayOneShot(pageTurnSound);
            return;
        }

        AudioSource.PlayClipAtPoint(pageTurnSound, Vector3.zero);
    }

    private void EndDailyTasks()
    {
        if (string.IsNullOrWhiteSpace(queenSceneName))
        {
            Debug.LogWarning($"{nameof(DailyTaskController)} queen scene name is empty.", this);
            return;
        }

        TaskContent.text = string.Empty;
        Option1.text = string.Empty;
        Option2.text = string.Empty;
        Option3.text = string.Empty;
        currentTask = null;
        SetOptionButtonsInteractable(false);
        HidePopUps();
        PersistentSceneController.Instance.PlayLoadingUI(LoadQueenScene);
    }

    private void LoadQueenScene()
    {
        if (string.IsNullOrWhiteSpace(queenSceneName))
        {
            Debug.LogWarning($"{nameof(DailyTaskController)} queen scene name is empty.", this);
            return;
        }

        SceneManager.LoadScene(queenSceneName);
    }

    private void SetOptionButtonsInteractable(bool interactable)
    {
        option1Button.interactable = interactable;
        option2Button.interactable = interactable;
        option3Button.interactable = interactable;
    }

    private void ShuffleOptions(
        out DailyTaskOptionType first,
        out DailyTaskOptionType second,
        out DailyTaskOptionType third)
    {
        DailyTaskOptionType[] options =
        {
            DailyTaskOptionType.Correct,
            DailyTaskOptionType.WrongA,
            DailyTaskOptionType.WrongB
        };

        for (int i = options.Length - 1; i > 0; i--)
        {
            int swapIndex = UnityEngine.Random.Range(0, i + 1);
            DailyTaskOptionType temp = options[i];
            options[i] = options[swapIndex];
            options[swapIndex] = temp;
        }

        first = options[0];
        second = options[1];
        third = options[2];
    }

    private void EnsureDailyTaskContainer()
    {
        if (dailyTaskContainer != null)
        {
            return;
        }

        dailyTaskContainer = Resources.Load<DailyTaskContainer>("DailyTaskContainer");

#if UNITY_EDITOR
        if (dailyTaskContainer == null)
        {
            dailyTaskContainer = UnityEditor.AssetDatabase.LoadAssetAtPath<DailyTaskContainer>(
                "Assets/DailyTaskContainer.asset");
        }
#endif
    }
}

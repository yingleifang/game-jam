using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DailyMusicContainer", menuName = "Game Data/Daily Music Container")]
public class DailyMusicContainer : ScriptableObject
{
    private const int TotalDays = 7;
    private const int DefaultAnswerNoteCount = 3;

    [SerializeField] private List<DailyMusicDay> days = new List<DailyMusicDay>();

    public IReadOnlyList<DailyMusicDay> Days => days;

    public bool TryGetDayMusic(int dayNumber, out DailyMusicDay dayMusic)
    {
        dayMusic = GetDay(dayNumber);
        return dayMusic != null;
    }

    public bool TryGetAudioClip(int dayNumber, DailyMusicClipType clipType, out AudioClip audioClip)
    {
        audioClip = null;

        DailyMusicDay day = GetDay(dayNumber);
        if (day == null)
        {
            return false;
        }

        audioClip = day.GetClip(clipType);
        return audioClip != null;
    }

    public bool TryGetAnswer(int dayNumber, DailyMusicClipType clipType, out IReadOnlyList<DailyMusicNoteType> answer)
    {
        answer = null;

        DailyMusicDay day = GetDay(dayNumber);
        if (day == null)
        {
            return false;
        }

        answer = day.GetAnswer(clipType);
        return answer != null;
    }

    private DailyMusicDay GetDay(int dayNumber)
    {
        if (dayNumber < 1 || dayNumber > days.Count)
        {
            return null;
        }

        return days[dayNumber - 1];
    }

    private void OnValidate()
    {
        EnsureAllDays();
    }

    private void OnEnable()
    {
        EnsureAllDays();
    }

    private void Reset()
    {
        EnsureAllDays();
    }

    private void EnsureAllDays()
    {
        EnsureDayCount();

        for (int i = 0; i < days.Count; i++)
        {
            if (days[i] == null)
            {
                days[i] = new DailyMusicDay();
            }

            days[i].SetDayNumber(i + 1);
            days[i].EnsureAnswerNoteCount(DefaultAnswerNoteCount);
        }
    }

    private void EnsureDayCount()
    {
        while (days.Count < TotalDays)
        {
            days.Add(new DailyMusicDay());
        }

        while (days.Count > TotalDays)
        {
            days.RemoveAt(days.Count - 1);
        }
    }
}

[System.Serializable]
public class DailyMusicDay
{
    [SerializeField] private int dayNumber;
    [SerializeField] private AudioClip audio1;
    [SerializeField] private AudioClip audio2;
    [SerializeField] private AudioClip audio3;
    [SerializeField] private List<DailyMusicNoteType> audio1Answer = new List<DailyMusicNoteType>();
    [SerializeField] private List<DailyMusicNoteType> audio2Answer = new List<DailyMusicNoteType>();

    public int DayNumber => dayNumber;
    public AudioClip Audio1 => audio1;
    public AudioClip Audio2 => audio2;
    public AudioClip Audio3 => audio3;
    public IReadOnlyList<DailyMusicNoteType> Audio1Answer => audio1Answer;
    public IReadOnlyList<DailyMusicNoteType> Audio2Answer => audio2Answer;

    public void SetDayNumber(int value)
    {
        dayNumber = value;
    }

    public AudioClip GetClip(DailyMusicClipType clipType)
    {
        switch (clipType)
        {
            case DailyMusicClipType.Audio1:
                return audio1;
            case DailyMusicClipType.Audio2:
                return audio2;
            case DailyMusicClipType.Audio3:
                return audio3;
            default:
                return null;
        }
    }

    public IReadOnlyList<DailyMusicNoteType> GetAnswer(DailyMusicClipType clipType)
    {
        switch (clipType)
        {
            case DailyMusicClipType.Audio1:
                return audio1Answer;
            case DailyMusicClipType.Audio2:
                return audio2Answer;
            case DailyMusicClipType.Audio3:
                return GetCombinedAnswer();
            default:
                return null;
        }
    }

    public void EnsureAnswerNoteCount(int minimumCount)
    {
        EnsureAnswerNoteCount(audio1Answer, minimumCount);
        EnsureAnswerNoteCount(audio2Answer, minimumCount);
    }

    private static void EnsureAnswerNoteCount(List<DailyMusicNoteType> answer, int minimumCount)
    {
        while (answer.Count < minimumCount)
        {
            answer.Add(DailyMusicNoteType.@do);
        }
    }

    private List<DailyMusicNoteType> GetCombinedAnswer()
    {
        List<DailyMusicNoteType> combinedAnswer = new List<DailyMusicNoteType>(audio1Answer.Count + audio2Answer.Count);
        combinedAnswer.AddRange(audio1Answer);
        combinedAnswer.AddRange(audio2Answer);
        return combinedAnswer;
    }
}

public enum DailyMusicClipType
{
    Audio1,
    Audio2,
    Audio3
}

public enum DailyMusicNoteType
{
    @do,
    re,
    mi,
    fa,
    so,
    la,
    xi,
    do2
}

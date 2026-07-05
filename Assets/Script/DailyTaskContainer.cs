using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DailyTaskContainer", menuName = "Game Data/Daily Task Container")]
public class DailyTaskContainer : ScriptableObject
{
    private const int TotalDays = 7;
    private const int TasksPerDay = 5;

    [SerializeField] private List<DailyTaskDay> days = new List<DailyTaskDay>();

    public IReadOnlyList<DailyTaskDay> Days => days;

    public bool TryGetDayTasks(int dayNumber, out IReadOnlyList<DailyGovernmentTask> tasks)
    {
        tasks = null;

        DailyTaskDay day = GetDay(dayNumber);
        if (day == null)
        {
            return false;
        }

        tasks = day.Tasks;
        return true;
    }

    public bool TryGetTask(int dayNumber, int taskIndex, out DailyGovernmentTask task)
    {
        task = null;

        DailyTaskDay day = GetDay(dayNumber);
        if (day == null || taskIndex < 0 || taskIndex >= day.Tasks.Count)
        {
            return false;
        }

        task = day.Tasks[taskIndex];
        return true;
    }

    private DailyTaskDay GetDay(int dayNumber)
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
                days[i] = new DailyTaskDay();
            }

            days[i].SetDayNumber(i + 1);
            days[i].EnsureTaskCount(TasksPerDay);
        }
    }

    private void EnsureDayCount()
    {
        while (days.Count < TotalDays)
        {
            days.Add(new DailyTaskDay());
        }

        while (days.Count > TotalDays)
        {
            days.RemoveAt(days.Count - 1);
        }
    }
}

[System.Serializable]
public class DailyTaskDay
{
    [SerializeField] private int dayNumber;
    [SerializeField] private List<DailyGovernmentTask> tasks = new List<DailyGovernmentTask>();

    public int DayNumber => dayNumber;
    public IReadOnlyList<DailyGovernmentTask> Tasks => tasks;

    public void SetDayNumber(int value)
    {
        dayNumber = value;
    }

    public void EnsureTaskCount(int targetCount)
    {
        while (tasks.Count < targetCount)
        {
            tasks.Add(new DailyGovernmentTask());
        }

        while (tasks.Count > targetCount)
        {
            tasks.RemoveAt(tasks.Count - 1);
        }
    }
}

[System.Serializable]
public class DailyGovernmentTask
{
    [TextArea(2, 5)]
    [SerializeField] private string description;

    [SerializeField] private string correctOption;
    [SerializeField] private string wrongOptionA;
    [SerializeField] private string wrongOptionB;

    [SerializeField] private string wrongOptionDialogue;

    public string Description => description;
    public string CorrectOption => correctOption;
    public string WrongOptionA => wrongOptionA;
    public string WrongOptionB => wrongOptionB;
    public string WrongOptionDialogue => wrongOptionDialogue;

    public string GetOption(DailyTaskOptionType optionType)
    {
        switch (optionType)
        {
            case DailyTaskOptionType.Correct:
                return correctOption;
            case DailyTaskOptionType.WrongA:
                return wrongOptionA;
            case DailyTaskOptionType.WrongB:
                return wrongOptionB;
            default:
                return string.Empty;
        }
    }
}

public enum DailyTaskOptionType
{
    Correct,
    WrongA,
    WrongB
}

using UnityEngine;

public class CrossSceneData : MonoBehaviour
{
    public static CrossSceneData Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<CrossSceneData>();

                if (instance == null)
                {
                    GameObject dataObject = new GameObject(nameof(CrossSceneData));
                    instance = dataObject.AddComponent<CrossSceneData>();
                }
            }

            return instance;
        }
    }

    private static CrossSceneData instance;

    [SerializeField] private int kingdomStat;
    [SerializeField] private int queenStat;
    [SerializeField] private int pressureStat;
    [SerializeField] private int currentDay;

    public int KingdomStat => kingdomStat;
    public int QueenStat => queenStat;
    public int PressureStat => pressureStat;
    public int CurrentDay => currentDay;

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

    public void SetKingdomStat(int value)
    {
        kingdomStat = value;
    }

    public void AddKingdomStat(int amount)
    {
        kingdomStat += amount;
    }

    public void SetQueenStat(int value)
    {
        queenStat = value;
    }

    public void AddQueenStat(int amount)
    {
        queenStat += amount;
    }

    public void SetPressureStat(int value)
    {
        pressureStat = value;
    }

    public void AddPressureStat(int amount)
    {
        pressureStat += amount;
    }

    public void SetCurrentDay(int value)
    {
        currentDay = Mathf.Max(1, value);
    }

    public void AddCurrentDay(int amount)
    {
        SetCurrentDay(currentDay + amount);
    }

    public void SetStats(int kingdom, int queen, int pressure)
    {
        kingdomStat = kingdom;
        queenStat = queen;
        pressureStat = pressure;
    }

    public void ResetStats()
    {
        SetStats(0, 0, 0);
    }
}

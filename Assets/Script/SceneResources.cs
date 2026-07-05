using UnityEngine;

[CreateAssetMenu(fileName = ResourceName, menuName = "Game/Game Resources")]
public class GameResources : ScriptableObject
{
    public const string ResourceName = "GameResources";

    private static GameResources instance;

    [Header("Cursor")]
    [SerializeField] private Sprite mouseCursorSprite;
    [SerializeField] private Vector2 mouseCursorHotspot;
    [SerializeField] private CursorMode mouseCursorMode = CursorMode.Auto;

    public static GameResources Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Resources.Load<GameResources>(ResourceName);
            }

#if UNITY_EDITOR
            if (instance == null)
            {
                instance = UnityEditor.AssetDatabase.LoadAssetAtPath<GameResources>(
                    $"Assets/Resources/{ResourceName}.asset");
            }
#endif

            if (instance == null)
            {
                Debug.LogWarning(
                    $"GameResources asset was not found. Create one at Assets/Resources/{ResourceName}.asset.");
            }

            return instance;
        }
    }

    public Sprite MouseCursorSprite => mouseCursorSprite;
    public Vector2 MouseCursorHotspot => mouseCursorHotspot;
    public CursorMode MouseCursorMode => mouseCursorMode;
    public Texture2D MouseCursorTexture => mouseCursorSprite != null ? mouseCursorSprite.texture : null;
    public bool HasMouseCursor => MouseCursorTexture != null;

    public static bool TryApplyGlobalMouseCursor()
    {
        GameResources resources = Instance;
        return resources != null && resources.TryApplyMouseCursor();
    }

    public bool TryApplyMouseCursor()
    {
        Texture2D cursorTexture = MouseCursorTexture;
        if (cursorTexture == null)
        {
            return false;
        }

        Cursor.SetCursor(cursorTexture, mouseCursorHotspot, mouseCursorMode);
        return true;
    }

    public static void ResetMouseCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}

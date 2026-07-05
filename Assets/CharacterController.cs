using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CharacterController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float walkFrameInterval = 0.12f;

    [SerializeField] private Sprite Image1WalkLeft;
    [SerializeField] private Sprite Image2WalkLeft;
    [SerializeField] private Sprite Image1WalkRight;
    [SerializeField] private Sprite Image2WalkRight;

    [Header("Collider Text")]
    [SerializeField] private Collider2D collider1;
    [SerializeField] private Collider2D collider2;
    [SerializeField] private GameObject colliderText1;
    [SerializeField] private GameObject colliderText2;
    [SerializeField] private string collider1Text;
    [SerializeField] private string collider2Text;
    [SerializeField] private Color colliderTextColor = Color.white;
    [SerializeField] private int colliderTextFontSize = 48;
    [SerializeField] private float colliderTextCharacterSize = 0.2f;
    [SerializeField] private int colliderTextSortingOrder = 10;
    [SerializeField] private float colliderTextFadeDuration = 0.25f;
    [SerializeField] private float collider2TransitionDelay = 4f;

    [Header("Scene Transition")]
    [SerializeField] private Image blackScreenImage;
    [SerializeField] private float fadeToBlackDuration = 1f;
    [SerializeField] private float holdOnBlackSeconds = 2f;
    [SerializeField] private string nextSceneName = "涓婃湞";

    private SpriteRenderer spriteRenderer;
    private Collider2D characterCollider2D;
    private Collider characterCollider3D;
    private float walkFrameTimer;
    private bool showingFirstFrame = true;
    private bool facingRight = true;
    private bool hasShownCollider1Text;
    private bool hasShownCollider2Text;
    private bool hasStartedCollider2Transition;
    private Coroutine colliderTextRoutine;
    private TextMesh colliderTextMesh1;
    private TextMesh colliderTextMesh2;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        FindPhysicsComponents();

        if (spriteRenderer != null && Image1WalkLeft == null && Image1WalkRight == null)
        {
            Image1WalkRight = spriteRenderer.sprite;
        }

        colliderTextMesh1 = CreateColliderTextMesh(colliderText1, collider1Text);
        colliderTextMesh2 = CreateColliderTextMesh(colliderText2, collider2Text);
        SetTextMeshVisible(colliderTextMesh1, false);
        SetTextMeshVisible(colliderTextMesh2, false);
        SetBlackScreenAlpha(0f);
    }

    private void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        Vector3 movement = new Vector3(horizontalInput, 0f, 0f) * moveSpeed * Time.deltaTime;
        transform.Translate(movement);

        UpdateWalkAnimation(horizontalInput);
        CheckColliderTextOverlap();
    }

    private void FindPhysicsComponents()
    {
        characterCollider2D = GetComponent<Collider2D>();
        characterCollider3D = GetComponent<Collider>();
    }

    private void UpdateWalkAnimation(float horizontalInput)
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (horizontalInput > 0f)
        {
            facingRight = true;
        }
        else if (horizontalInput < 0f)
        {
            facingRight = false;
        }

        Sprite firstFrame = facingRight ? Image1WalkRight : Image1WalkLeft;
        Sprite secondFrame = facingRight ? Image2WalkRight : Image2WalkLeft;

        if (firstFrame == null)
        {
            firstFrame = spriteRenderer.sprite;
        }

        if (horizontalInput == 0f)
        {
            walkFrameTimer = 0f;
            showingFirstFrame = true;
            spriteRenderer.sprite = firstFrame;
            spriteRenderer.flipX = false;
            return;
        }

        if (secondFrame == null)
        {
            spriteRenderer.sprite = firstFrame;
            spriteRenderer.flipX = false;
            return;
        }

        walkFrameTimer += Time.deltaTime;
        if (walkFrameTimer < walkFrameInterval)
        {
            return;
        }

        walkFrameTimer = 0f;
        showingFirstFrame = !showingFirstFrame;
        spriteRenderer.sprite = showingFirstFrame ? firstFrame : secondFrame;
        spriteRenderer.flipX = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryShowColliderText(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryShowColliderText(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryShowColliderText(collision.collider);
        TryShowColliderText(collision.otherCollider);
    }

    private void TryShowColliderText(Collider2D touchedCollider)
    {
        if (touchedCollider == null)
        {
            return;
        }

        if (!hasShownCollider1Text && IsMatchingCollider(touchedCollider, collider1))
        {
            hasShownCollider1Text = true;
            ShowColliderText(colliderText1, collider1Text, false);
            return;
        }

        if (!hasShownCollider2Text && IsMatchingCollider(touchedCollider, collider2))
        {
            hasShownCollider2Text = true;
            ShowColliderText(colliderText2, collider2Text, true);
        }
    }

    private void CheckColliderTextOverlap()
    {
        if (!TryGetCharacterBounds(out Bounds characterBounds))
        {
            return;
        }

        if (!hasShownCollider1Text && IsOverlapping(characterBounds, collider1))
        {
            hasShownCollider1Text = true;
            ShowColliderText(colliderText1, collider1Text, false);
            return;
        }

        if (!hasShownCollider2Text && IsOverlapping(characterBounds, collider2))
        {
            hasShownCollider2Text = true;
            ShowColliderText(colliderText2, collider2Text, true);
        }
    }

    private bool IsMatchingCollider(Collider2D touchedCollider, Collider2D targetCollider)
    {
        return targetCollider != null &&
            (touchedCollider == targetCollider ||
            targetCollider.IsTouching(touchedCollider) ||
            IsOverlapping(touchedCollider, targetCollider));
    }

    private bool IsOverlapping(Collider2D first, Collider2D second)
    {
        return first != null && second != null && first.bounds.Intersects(second.bounds);
    }

    private bool IsOverlapping(Bounds characterBounds, Collider2D targetCollider)
    {
        return targetCollider != null && characterBounds.Intersects(targetCollider.bounds);
    }

    private bool TryGetCharacterBounds(out Bounds bounds)
    {
        if (characterCollider2D != null)
        {
            bounds = characterCollider2D.bounds;
            return true;
        }

        if (characterCollider3D != null)
        {
            bounds = characterCollider3D.bounds;
            return true;
        }

        if (spriteRenderer != null)
        {
            bounds = spriteRenderer.bounds;
            return true;
        }

        bounds = default;
        return false;
    }

    private void ShowColliderText(GameObject textObject, string text, bool transitionAfterDisplay)
    {
        if (colliderTextRoutine != null)
        {
            StopCoroutine(colliderTextRoutine);
        }

        TextMesh textMesh = GetColliderTextMesh(textObject);
        SetTextMeshVisible(colliderTextMesh1, textMesh == colliderTextMesh1);
        SetTextMeshVisible(colliderTextMesh2, textMesh == colliderTextMesh2);

        if (textMesh != null)
        {
            textMesh.text = FormatColliderText(text);
            SetTextMeshAlpha(textMesh, 0f);
        }

        colliderTextRoutine = StartCoroutine(FadeInColliderTextRoutine(textMesh, transitionAfterDisplay));
    }

    private IEnumerator FadeInColliderTextRoutine(TextMesh textMesh, bool transitionAfterDisplay)
    {
        float elapsed = 0f;

        while (elapsed < colliderTextFadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = colliderTextFadeDuration <= 0f ? 1f : Mathf.Clamp01(elapsed / colliderTextFadeDuration);
            SetTextMeshAlpha(textMesh, alpha);
            yield return null;
        }

        SetTextMeshAlpha(textMesh, 1f);
        colliderTextRoutine = null;

        if (transitionAfterDisplay && !hasStartedCollider2Transition)
        {
            hasStartedCollider2Transition = true;
            StartCoroutine(TransitionAfterCollider2TextRoutine());
        }
    }

    private IEnumerator TransitionAfterCollider2TextRoutine()
    {
        if (collider2TransitionDelay > 0f)
        {
            yield return new WaitForSeconds(collider2TransitionDelay);
        }

        yield return FadeToBlackAndLoadNextSceneRoutine();
    }

    private IEnumerator FadeToBlackAndLoadNextSceneRoutine()
    {
        EnsureBlackScreenImage();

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

    private TextMesh CreateColliderTextMesh(GameObject anchor, string text)
    {
        if (anchor == null)
        {
            return null;
        }

        Transform existingText = anchor.transform.Find("GeneratedColliderText");
        TextMesh textMesh = existingText != null ? existingText.GetComponent<TextMesh>() : null;

        if (textMesh == null)
        {
            GameObject textObject = new GameObject("GeneratedColliderText");
            textObject.transform.SetParent(anchor.transform, false);
            textObject.transform.localPosition = Vector3.zero;
            textObject.transform.localRotation = Quaternion.identity;
            textObject.transform.localScale = Vector3.one;
            textMesh = textObject.AddComponent<TextMesh>();
        }

        textMesh.text = FormatColliderText(text);
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.fontSize = colliderTextFontSize;
        textMesh.characterSize = colliderTextCharacterSize;
        textMesh.color = WithAlpha(colliderTextColor, 0f);

        MeshRenderer meshRenderer = textMesh.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.sortingOrder = colliderTextSortingOrder;
        }

        return textMesh;
    }

    private TextMesh GetColliderTextMesh(GameObject anchor)
    {
        if (anchor == colliderText1)
        {
            return colliderTextMesh1;
        }

        if (anchor == colliderText2)
        {
            return colliderTextMesh2;
        }

        return null;
    }

    private void SetTextMeshVisible(TextMesh textMesh, bool visible)
    {
        if (textMesh == null)
        {
            return;
        }

        textMesh.gameObject.SetActive(visible);
        SetTextMeshAlpha(textMesh, visible ? 1f : 0f);
    }

    private void SetTextMeshAlpha(TextMesh textMesh, float alpha)
    {
        if (textMesh == null)
        {
            return;
        }

        textMesh.color = WithAlpha(colliderTextColor, alpha);
    }

    private Color WithAlpha(Color color, float alpha)
    {
        color.a = Mathf.Clamp01(alpha);
        return color;
    }

    private string FormatColliderText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        string compactText = text.Replace("\r", string.Empty).Replace("\n", string.Empty);
        const int charactersPerLine = 9;
        System.Text.StringBuilder builder = new System.Text.StringBuilder(compactText.Length + compactText.Length / charactersPerLine);

        for (int i = 0; i < compactText.Length; i++)
        {
            if (i > 0 && i % charactersPerLine == 0)
            {
                builder.Append('\n');
            }

            builder.Append(compactText[i]);
        }

        return builder.ToString();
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
            Debug.LogWarning($"{nameof(CharacterController)} could not find a Canvas for black screen fade.", this);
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

    private void LoadNextScene()
    {
        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogWarning($"{nameof(CharacterController)} scene name is empty.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError($"{nameof(CharacterController)} cannot load scene '{nextSceneName}'. Check Build Settings.", this);
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}

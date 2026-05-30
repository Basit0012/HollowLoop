using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows short atmospheric UI messages and hides them again after a few seconds.
/// Add this to one scene object, or let KeyPickup/GateUnlock create it automatically.
/// </summary>
public class SimpleUIMessage : MonoBehaviour
{
    // Shared instance so other scripts can call SimpleUIMessage.Show("message").
    public static SimpleUIMessage Instance { get; private set; }

    [Header("Message UI")]
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private CanvasGroup messageGroup;

    [Header("Timing")]
    [SerializeField] private float defaultShowTime = 3f;
    [SerializeField] private float fadeSpeed = 2.5f;

    private Coroutine messageRoutine;

    private void Awake()
    {
        // Keep the first message system alive and remove duplicates if the scene has more than one.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        PrepareUI();
        HideInstantly();
    }

    /// <summary>
    /// Static helper used by key and gate scripts.
    /// </summary>
    public static void Show(string message)
    {
        EnsureInstanceExists();
        Instance.ShowMessage(message, Instance.defaultShowTime);
    }

    /// <summary>
    /// Static helper for messages that need custom timing.
    /// </summary>
    public static void Show(string message, float seconds)
    {
        EnsureInstanceExists();
        Instance.ShowMessage(message, seconds);
    }

    /// <summary>
    /// Displays a message, then fades it away like a thought leaving the player's mind.
    /// </summary>
    public void ShowMessage(string message, float seconds)
    {
        if (messageText == null || messageGroup == null)
        {
            Debug.LogWarning("SimpleUIMessage has no UI text assigned.");
            return;
        }

        if (messageRoutine != null)
        {
            StopCoroutine(messageRoutine);
        }

        messageRoutine = StartCoroutine(ShowMessageRoutine(message, seconds));
    }

    /// <summary>
    /// Finds existing UI or creates a small TextMeshPro overlay if none was assigned.
    /// </summary>
    private void PrepareUI()
    {
        if (messageText == null)
        {
            messageText = FindFirstObjectByType<TMP_Text>();
        }

        if (messageText == null)
        {
            CreateRuntimeMessageUI();
        }

        if (messageText != null)
        {
            messageGroup = messageText.GetComponent<CanvasGroup>();
            if (messageGroup == null)
            {
                messageGroup = messageText.gameObject.AddComponent<CanvasGroup>();
            }
        }
    }

    /// <summary>
    /// Creates a simple centered message canvas for beginner-friendly setup.
    /// </summary>
    private void CreateRuntimeMessageUI()
    {
        GameObject canvasObject = new GameObject("Simple Message Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject textObject = new GameObject("Horror Message Text");
        textObject.transform.SetParent(canvasObject.transform, false);

        messageText = textObject.AddComponent<TextMeshProUGUI>();
        messageText.alignment = TextAlignmentOptions.Center;
        messageText.color = new Color(0.86f, 0.86f, 0.78f);
        messageText.fontSize = 34f;
        messageText.text = string.Empty;

        RectTransform rect = messageText.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.12f, 0.68f);
        rect.anchorMax = new Vector2(0.88f, 0.86f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    /// <summary>
    /// Makes sure a message system exists before another script tries to use it.
    /// </summary>
    private static void EnsureInstanceExists()
    {
        if (Instance != null)
        {
            return;
        }

        SimpleUIMessage existingMessage = FindFirstObjectByType<SimpleUIMessage>();
        if (existingMessage != null)
        {
            Instance = existingMessage;
            return;
        }

        GameObject messageObject = new GameObject("SimpleUIMessage");
        Instance = messageObject.AddComponent<SimpleUIMessage>();
    }

    /// <summary>
    /// Handles the visible time and slow fade-out.
    /// </summary>
    private IEnumerator ShowMessageRoutine(string message, float seconds)
    {
        messageText.text = message;
        messageGroup.alpha = 1f;

        yield return new WaitForSeconds(seconds);

        while (messageGroup.alpha > 0f)
        {
            messageGroup.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        HideInstantly();
    }

    /// <summary>
    /// Clears the text immediately when no message should be visible.
    /// </summary>
    private void HideInstantly()
    {
        if (messageText != null)
        {
            messageText.text = string.Empty;
        }

        if (messageGroup != null)
        {
            messageGroup.alpha = 0f;
        }
    }
}

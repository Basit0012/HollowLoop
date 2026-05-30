using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Plays the complete psychological horror ending:
/// fade out, ending video, story text, final black screen, then quit.
/// Attach this to an empty GameObject and assign it from EndingTrigger.
/// </summary>
public class EndingSequenceManager : MonoBehaviour
{
    [Header("Scene Object Names")]
    [SerializeField] private string endingVideoObjectName = "EndingVideo";
    [SerializeField] private string endingCanvasObjectName = "EndingCanvas";
    [SerializeField] private string blackScreenObjectName = "EndingBlackScreen";
    [SerializeField] private string storyTextObjectName = "EndingStoryText";

    [Header("Auto-Referenced Scene Objects")]
    [SerializeField] private VideoPlayer endingVideo;
    [SerializeField] private Image blackScreen;
    [SerializeField] private TMP_Text storyText;

    [Header("Timing")]
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private float typewriterDelay = 0.055f;
    [SerializeField] private float pauseAfterLine = 0.2f;
    [SerializeField] private float pauseBeforeStory = 0.75f;
    [SerializeField] private float quitDelayAfterTheEnd = 4f;
    [SerializeField] private float videoPrepareTimeout = 10f;

    [Header("Runtime UI")]
    [SerializeField] private bool createBlackScreenUIIfNeeded = true;

    [Header("Ending Story")]
    [TextArea(2, 4)]
    [SerializeField] private string[] endingStoryLines =
    {
        "Ending",
        "— SCREEN CUTS TO BLACK —",
        "...",
        "Yeh gaon real nahi tha.",
        "Woh entity real nahi thi.",
        "Woh loop real nahi tha.",
        "...",
        "Sirf ek cheez real thi.",
        "Us raat.",
        "Woh road.",
        "Woh roadblock jo achanak aa gaya tha.",
        "Woh taxi jisme driver kabhi tha hi nahi.",
        "...",
        "Tumhari family.",
        "...woh us accident mein nahi bachi.",
        "Aur tum —",
        "— tab se yahan ho.",
        "Apne hi dimaag ke us gaon mein.",
        "Uss loop mein.",
        "Jahan se koi nahi nikalta.",
        "...",
        "Jahan se tum bhi nahi nikle.",
        "— SCREEN FADES TO BLACK —",
        "Yeh ek psychological horror game tha.",
        "Tum starting se hi hallucinate kar rahe the.",
        "— THE END —"
    };

    private CanvasGroup blackScreenGroup;
    private CanvasGroup storyTextGroup;
    private Coroutine endingRoutine;
    private bool continuePressed;
    private bool endingStarted;
    private bool endingVideoFinished;

    private void Awake()
    {
        // Gather scene references and prepare the UI before the trigger can start the ending.
        AutoReferenceSceneObjects();
        PrepareRuntimeUI();
        PrepareCanvasGroups();
        SetStartingState();
    }

    private void Update()
    {
        // Space and Enter are used to reveal or continue story lines.
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            continuePressed = true;
        }
    }

    private void OnDisable()
    {
        // Stop the coroutine cleanly if this manager is disabled while the game is ending.
        if (endingRoutine != null)
        {
            StopCoroutine(endingRoutine);
        }
    }

    /// <summary>
    /// Called by EndingTrigger when the player enters the ending zone.
    /// </summary>
    public void StartEnding()
    {
        if (endingStarted)
        {
            return;
        }

        endingStarted = true;
        endingRoutine = StartCoroutine(PlayEndingSequence());
    }

    /// <summary>
    /// Finds scene objects by name when the Inspector fields were left empty.
    /// </summary>
    private void AutoReferenceSceneObjects()
    {
        if (endingVideo == null)
        {
            endingVideo = FindSceneComponentByName<VideoPlayer>(endingVideoObjectName);
        }

        if (blackScreen == null)
        {
            blackScreen = FindSceneComponentByName<Image>(blackScreenObjectName);
        }

        if (storyText == null)
        {
            storyText = FindSceneComponentByName<TMP_Text>(storyTextObjectName);
        }
    }

    /// <summary>
    /// Finds a component on a named scene object, including inactive objects.
    /// </summary>
    private T FindSceneComponentByName<T>(string objectName) where T : Component
    {
        GameObject activeObject = GameObject.Find(objectName);

        if (activeObject != null && activeObject.TryGetComponent(out T activeComponent))
        {
            return activeComponent;
        }

        T[] allComponents = Resources.FindObjectsOfTypeAll<T>();

        foreach (T component in allComponents)
        {
            if (component.gameObject.name == objectName && component.gameObject.scene.IsValid())
            {
                return component;
            }
        }

        return null;
    }

    /// <summary>
    /// Creates the black screen and TextMeshPro story UI if the scene does not already have it.
    /// </summary>
    private void PrepareRuntimeUI()
    {
        if (!createBlackScreenUIIfNeeded)
        {
            return;
        }

        Canvas endingCanvas = GetOrCreateEndingCanvas();

        if (blackScreen == null)
        {
            blackScreen = CreateBlackScreen(endingCanvas.transform);
        }

        if (storyText == null)
        {
            storyText = CreateStoryText(endingCanvas.transform);
        }
    }

    /// <summary>
    /// Uses an existing ending canvas if possible, otherwise creates a new overlay canvas.
    /// </summary>
    private Canvas GetOrCreateEndingCanvas()
    {
        GameObject canvasObject = GameObject.Find(endingCanvasObjectName);

        if (canvasObject != null && canvasObject.TryGetComponent(out Canvas existingCanvas))
        {
            return existingCanvas;
        }

        GameObject newCanvasObject = new GameObject(endingCanvasObjectName);
        Canvas canvas = newCanvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        CanvasScaler scaler = newCanvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        newCanvasObject.AddComponent<GraphicRaycaster>();

        return canvas;
    }

    /// <summary>
    /// Creates a full-screen black Image that fades in and out through a CanvasGroup.
    /// </summary>
    private Image CreateBlackScreen(Transform parent)
    {
        GameObject blackObject = new GameObject(blackScreenObjectName);
        blackObject.transform.SetParent(parent, false);

        Image image = blackObject.AddComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = false;

        RectTransform rect = image.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return image;
    }

    /// <summary>
    /// Creates the centered TextMeshPro text used for the final story.
    /// </summary>
    private TMP_Text CreateStoryText(Transform parent)
    {
        GameObject textObject = new GameObject(storyTextObjectName);
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = string.Empty;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(0.82f, 0.82f, 0.76f);
        text.fontSize = 36f;
        text.enableAutoSizing = true;
        text.fontSizeMin = 22f;
        text.fontSizeMax = 40f;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.raycastTarget = false;

        RectTransform rect = text.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.12f, 0.25f);
        rect.anchorMax = new Vector2(0.88f, 0.75f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return text;
    }

    /// <summary>
    /// Adds CanvasGroup components so alpha fades can be smooth and simple.
    /// </summary>
    private void PrepareCanvasGroups()
    {
        if (blackScreen != null)
        {
            blackScreenGroup = blackScreen.GetComponent<CanvasGroup>();

            if (blackScreenGroup == null)
            {
                blackScreenGroup = blackScreen.gameObject.AddComponent<CanvasGroup>();
            }
        }

        if (storyText != null)
        {
            storyTextGroup = storyText.GetComponent<CanvasGroup>();

            if (storyTextGroup == null)
            {
                storyTextGroup = storyText.gameObject.AddComponent<CanvasGroup>();
            }
        }
    }

    /// <summary>
    /// Keeps the ending UI invisible until the player enters the trigger.
    /// </summary>
    private void SetStartingState()
    {
        PutBlackScreenBehindStoryText();

        if (blackScreenGroup != null)
        {
            blackScreenGroup.alpha = 0f;
            blackScreenGroup.blocksRaycasts = false;
        }

        if (storyText != null)
        {
            storyText.text = string.Empty;
            storyText.gameObject.SetActive(true);
        }

        if (storyTextGroup != null)
        {
            storyTextGroup.alpha = 0f;
        }

        if (endingVideo != null)
        {
            endingVideo.playOnAwake = false;
            endingVideo.isLooping = false;
            endingVideo.Stop();
            endingVideo.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Main ending order: fade out, video, final story, quit.
    /// </summary>
    private IEnumerator PlayEndingSequence()
    {
        PutBlackScreenInFront();
        yield return FadeCanvasGroup(blackScreenGroup, GetCanvasAlpha(blackScreenGroup, 0f), 1f, fadeDuration);

        yield return PlayEndingVideo();

        PutBlackScreenInFront();
        yield return FadeCanvasGroup(blackScreenGroup, GetCanvasAlpha(blackScreenGroup, 1f), 1f, fadeDuration);
        yield return new WaitForSeconds(pauseBeforeStory);

        PutBlackScreenBehindStoryText();
        yield return FadeCanvasGroup(storyTextGroup, 0f, 1f, fadeDuration);
        yield return PlayEndingStory();
        yield return new WaitForSeconds(quitDelayAfterTheEnd);

        yield return FadeCanvasGroup(storyTextGroup, GetCanvasAlpha(storyTextGroup, 1f), 0f, fadeDuration);
        yield return FadeCanvasGroup(blackScreenGroup, GetCanvasAlpha(blackScreenGroup, 1f), 1f, fadeDuration);

        QuitGame();
    }

    /// <summary>
    /// Enables the EndingVideo object, fades away from black, plays it, then hides it.
    /// </summary>
    private IEnumerator PlayEndingVideo()
    {
        if (endingVideo == null)
        {
            Debug.LogWarning("EndingSequenceManager could not find a VideoPlayer named EndingVideo. Skipping video.");
            yield break;
        }

        endingVideo.gameObject.SetActive(true);
        endingVideo.Stop();

        if (!HasPlayableVideo())
        {
            endingVideo.gameObject.SetActive(false);
            yield break;
        }

        endingVideo.Prepare();

        float prepareTime = 0f;

        while (!endingVideo.isPrepared && prepareTime < videoPrepareTimeout)
        {
            prepareTime += Time.deltaTime;
            yield return null;
        }

        if (!endingVideo.isPrepared)
        {
            Debug.LogError("EndingSequenceManager could not prepare EndingVideo before the timeout.");
            endingVideo.gameObject.SetActive(false);
            yield break;
        }

        yield return FadeCanvasGroup(blackScreenGroup, GetCanvasAlpha(blackScreenGroup, 1f), 0f, fadeDuration);

        endingVideoFinished = false;
        float videoPlayTime = 0f;
        float maxVideoPlayTime = endingVideo.length > 0f ? (float)endingVideo.length + 1f : 0f;

        endingVideo.loopPointReached += OnEndingVideoFinished;
        endingVideo.Play();

        while (!endingVideoFinished)
        {
            if (maxVideoPlayTime > 0f)
            {
                videoPlayTime += Time.deltaTime;

                if (videoPlayTime > maxVideoPlayTime)
                {
                    endingVideoFinished = true;
                }
            }

            yield return null;
        }

        endingVideo.loopPointReached -= OnEndingVideoFinished;
        endingVideo.Stop();
        endingVideo.gameObject.SetActive(false);
    }

    /// <summary>
    /// Marks the ending video as finished when Unity's VideoPlayer reaches the end.
    /// </summary>
    private void OnEndingVideoFinished(VideoPlayer source)
    {
        endingVideoFinished = true;
    }

    /// <summary>
    /// Checks whether the VideoPlayer has a clip or URL assigned.
    /// </summary>
    private bool HasPlayableVideo()
    {
        if (endingVideo.source == VideoSource.VideoClip && endingVideo.clip == null)
        {
            Debug.LogError("EndingSequenceManager found EndingVideo, but no VideoClip is assigned.");
            return false;
        }

        if (endingVideo.source == VideoSource.Url && string.IsNullOrWhiteSpace(endingVideo.url))
        {
            Debug.LogError("EndingSequenceManager found EndingVideo, but no video URL is assigned.");
            return false;
        }

        return true;
    }

    /// <summary>
    /// Shows every ending line with a typewriter effect and waits for Space or Enter.
    /// </summary>
    private IEnumerator PlayEndingStory()
    {
        if (storyText == null)
        {
            Debug.LogWarning("EndingSequenceManager could not find or create EndingStoryText. Skipping story text.");
            yield break;
        }

        for (int i = 0; i < endingStoryLines.Length; i++)
        {
            string line = endingStoryLines[i];
            bool isFinalLine = i == endingStoryLines.Length - 1;

            yield return TypeLine(line);
            yield return new WaitForSeconds(pauseAfterLine);

            // The final line stays on screen, then the game quits after a short delay.
            if (!isFinalLine)
            {
                yield return WaitForContinueInput();
            }
        }
    }

    /// <summary>
    /// Reveals one character at a time. Pressing continue reveals the full line immediately.
    /// </summary>
    private IEnumerator TypeLine(string line)
    {
        continuePressed = false;
        storyText.text = string.Empty;

        for (int i = 0; i < line.Length; i++)
        {
            if (continuePressed)
            {
                storyText.text = line;
                continuePressed = false;
                yield break;
            }

            storyText.text += line[i];
            yield return new WaitForSeconds(typewriterDelay);
        }
    }

    /// <summary>
    /// Waits until the player presses Space or Enter after a line finishes typing.
    /// </summary>
    private IEnumerator WaitForContinueInput()
    {
        continuePressed = false;

        while (!continuePressed)
        {
            yield return null;
        }

        continuePressed = false;
    }

    /// <summary>
    /// Smoothly fades a CanvasGroup between alpha values.
    /// </summary>
    private IEnumerator FadeCanvasGroup(CanvasGroup group, float from, float to, float duration)
    {
        if (group == null)
        {
            yield break;
        }

        if (group == blackScreenGroup && to > from)
        {
            PutBlackScreenInFront();
        }

        if (duration <= 0f)
        {
            group.alpha = to;
            yield break;
        }

        float elapsed = 0f;
        group.alpha = from;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = Mathf.Clamp01(elapsed / duration);
            group.alpha = Mathf.SmoothStep(from, to, percent);
            yield return null;
        }

        group.alpha = to;
    }

    /// <summary>
    /// Safely reads a CanvasGroup alpha value when optional UI was not assigned.
    /// </summary>
    private float GetCanvasAlpha(CanvasGroup group, float fallback)
    {
        if (group == null)
        {
            return fallback;
        }

        return group.alpha;
    }

    /// <summary>
    /// Keeps the story text above the black screen during the written ending.
    /// </summary>
    private void PutBlackScreenBehindStoryText()
    {
        if (blackScreen != null)
        {
            blackScreen.transform.SetAsFirstSibling();
        }

        if (storyText != null)
        {
            storyText.transform.SetAsLastSibling();
        }
    }

    /// <summary>
    /// Moves the black screen in front so it can fade over gameplay or video.
    /// </summary>
    private void PutBlackScreenInFront()
    {
        if (blackScreen != null)
        {
            blackScreen.transform.SetAsLastSibling();
        }
    }

    /// <summary>
    /// Quits in a build. In the Unity Editor, it exits Play Mode instead.
    /// </summary>
    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Controls the complete cinematic intro for Hollow Loop.
/// Attach this to an empty GameObject in IntroScene, or let the bootstrap below create it automatically.
/// </summary>
[DefaultExecutionOrder(-50)]
public class IntroManager : MonoBehaviour
{
    [Header("Scene Object Names")]
    [SerializeField] private string storyTextObjectName = "StoryText";
    [SerializeField] private string blackScreenObjectName = "BlackScreen";
    [SerializeField] private string flightVideoObjectName = "FlightVideo";

    [Header("Auto-Referenced Scene Objects")]
    [SerializeField] private TMP_Text storyText;
    [SerializeField] private Image blackScreen;
    [SerializeField] private VideoPlayer flightVideo;

    [Header("Timing")]
    [SerializeField] private float fadeDuration = 1.25f;
    [SerializeField] private float typewriterDelay = 0.055f;
    [SerializeField] private float pauseAfterLine = 0.25f;
    [SerializeField] private float pauseBeforeSceneLoad = 1.5f;
    [SerializeField] private float videoPrepareTimeout = 10f;

    [Header("Scene Loading")]
    [SerializeField] private string gameplaySceneName = "SampleScene";

    private CanvasGroup blackScreenGroup;
    private CanvasGroup storyTextGroup;
    private Coroutine introRoutine;
    private bool skipTypingRequested;

    private readonly string[] firstStorySection =
    {
        "Kuch jagahein nakshe par nahi hoti.",
        "Kuch jagahein isliye nahi hoti...\nkyunki koi wahan se wapas nahi aaya.",
        "Tum wapas aaoge.",
        "...Shayad."
    };

    private readonly string[] secondStorySection =
    {
        "Raat ke 11:42 baj rahe hain.",
        "Khidki ke bahar — sirf andhere ka samandar.",
        "Plane Land ho raha hai.",
        "Tum utar rahe ho.",
        "Shimla Airport. Terminal ka ek hi gate.",
        "Tumhara naam kisi board par nahi hai.",
        "Tumhari company ne ek hi cheez boli thi —\n\"Village pahuncho. Raat se pehle.\"",
        "Raat ho chuki hai.",
        "Taxi mili.\nDriver ne zyada kuch nahi pucha.",
        "Ek ghante baad — road band.",
        "Driver ne kaha:\n\"Ek chhota detour hai.\"",
        "Phir — ek gaon.",
        "Koi signboard nahi.\nKoi roshni nahi.",
        "Driver ruk gaya.",
        "Usne kaha:",
        "\"Main yahan nahi rukunga.\"",
        "\"Aap rukte hain.\"",
        "Bahar — kahin door — ek awaaz.",
        "Footsteps.",
        "Gravel par.",
        "Tum nahi chal rahe.",
        "HOLLOW LOOP",
        "Tum iss gaon mein aaye ho.",
        "Tum iss gaon se nikloge.",
        "Ya nahi nikloge."
    };

    /// <summary>
    /// Creates this manager automatically when IntroScene loads and no IntroManager exists yet.
    /// This keeps the setup beginner-friendly: the scene object names do the wiring.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateManagerIfNeeded()
    {
        if (SceneManager.GetActiveScene().name != "IntroScene")
        {
            return;
        }

        if (FindFirstObjectByType<IntroManager>() != null)
        {
            return;
        }

        GameObject managerObject = new GameObject("IntroManager");
        managerObject.AddComponent<IntroManager>();
    }

    private void Awake()
    {
        AutoReferenceSceneObjects();
        PrepareCanvasGroups();
        SetStartingState();
    }

    private void Start()
    {
        if (!HasRequiredReferences())
        {
            enabled = false;
            return;
        }

        introRoutine = StartCoroutine(PlayIntroSequence());
    }

    private void Update()
    {
        // Space and Enter advance dialogue. While text is typing, they reveal the full line first.
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            skipTypingRequested = true;
        }
    }

    private void OnDisable()
    {
        if (introRoutine != null)
        {
            StopCoroutine(introRoutine);
        }
    }

    /// <summary>
    /// Finds the scene objects by name if the inspector fields were left empty.
    /// </summary>
    private void AutoReferenceSceneObjects()
    {
        if (storyText == null)
        {
            storyText = FindSceneComponentByName<TMP_Text>(storyTextObjectName);
        }

        if (blackScreen == null)
        {
            blackScreen = FindSceneComponentByName<Image>(blackScreenObjectName);
        }

        if (flightVideo == null)
        {
            flightVideo = FindSceneComponentByName<VideoPlayer>(flightVideoObjectName);
        }
    }

    /// <summary>
    /// Finds a scene component by GameObject name, including inactive objects.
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
    /// Adds CanvasGroup components when needed so fades are controlled by alpha.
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
    /// Forces the intro to begin on a full black screen with the video disabled.
    /// </summary>
    private void SetStartingState()
    {
        PutBlackScreenBehindStoryText();

        if (blackScreenGroup != null)
        {
            blackScreenGroup.alpha = 1f;
            blackScreenGroup.blocksRaycasts = true;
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

        if (flightVideo != null)
        {
            flightVideo.playOnAwake = false;
            flightVideo.Stop();
            flightVideo.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Main cinematic order: first story, video, second story, gameplay scene.
    /// </summary>
    private IEnumerator PlayIntroSequence()
    {
        PutBlackScreenBehindStoryText();
        yield return FadeCanvasGroup(storyTextGroup, 0f, 1f, fadeDuration);
        yield return PlayStorySection(firstStorySection);

        yield return FadeCanvasGroup(storyTextGroup, 1f, 0f, fadeDuration);
        storyText.gameObject.SetActive(false);

        yield return PlayFlightVideo();

        yield return FadeCanvasGroup(blackScreenGroup, blackScreenGroup.alpha, 1f, fadeDuration);

        PutBlackScreenBehindStoryText();
        storyText.gameObject.SetActive(true);
        yield return FadeCanvasGroup(storyTextGroup, 0f, 1f, fadeDuration);
        yield return PlayStorySection(secondStorySection);

        yield return FadeCanvasGroup(storyTextGroup, 1f, 0f, fadeDuration);
        yield return FadeCanvasGroup(blackScreenGroup, blackScreenGroup.alpha, 1f, fadeDuration);
        yield return new WaitForSeconds(pauseBeforeSceneLoad);

        SceneManager.LoadScene(gameplaySceneName);
    }

    /// <summary>
    /// Types each story line and waits for Space or Enter before continuing.
    /// </summary>
    private IEnumerator PlayStorySection(string[] lines)
    {
        foreach (string line in lines)
        {
            yield return TypeLine(line);
            yield return new WaitForSeconds(pauseAfterLine);
            yield return WaitForContinueInput();
        }
    }

    /// <summary>
    /// Reveals one character at a time. Pressing continue during typing reveals the full line.
    /// </summary>
    private IEnumerator TypeLine(string line)
    {
        skipTypingRequested = false;
        storyText.text = string.Empty;

        for (int i = 0; i < line.Length; i++)
        {
            if (skipTypingRequested)
            {
                storyText.text = line;
                skipTypingRequested = false;
                yield break;
            }

            storyText.text += line[i];
            yield return new WaitForSeconds(typewriterDelay);
        }
    }

    /// <summary>
    /// Waits until the player presses Space or Enter after a line has finished typing.
    /// </summary>
    private IEnumerator WaitForContinueInput()
    {
        skipTypingRequested = false;

        while (!skipTypingRequested)
        {
            yield return null;
        }

        skipTypingRequested = false;
    }

    /// <summary>
    /// Enables the video object, fades away from black, plays the clip, then disables it again.
    /// </summary>
    private IEnumerator PlayFlightVideo()
    {
        PutBlackScreenInFront();
        flightVideo.gameObject.SetActive(true);
        flightVideo.Stop();

        if (!HasPlayableVideo())
        {
            flightVideo.gameObject.SetActive(false);
            yield break;
        }

        flightVideo.Prepare();

        float prepareTime = 0f;
        while (!flightVideo.isPrepared && prepareTime < videoPrepareTimeout)
        {
            prepareTime += Time.deltaTime;
            yield return null;
        }

        if (!flightVideo.isPrepared)
        {
            Debug.LogError("IntroManager could not prepare FlightVideo before the timeout.");
            flightVideo.gameObject.SetActive(false);
            yield break;
        }

        yield return FadeCanvasGroup(blackScreenGroup, blackScreenGroup.alpha, 0f, fadeDuration);

        bool videoFinished = false;
        flightVideo.loopPointReached += OnVideoFinished;
        flightVideo.Play();

        while (!videoFinished)
        {
            yield return null;
        }

        flightVideo.loopPointReached -= OnVideoFinished;
        flightVideo.Stop();
        flightVideo.gameObject.SetActive(false);

        void OnVideoFinished(VideoPlayer source)
        {
            videoFinished = true;
        }
    }

    /// <summary>
    /// Checks whether FlightVideo has a clip or URL before the intro waits for playback.
    /// </summary>
    private bool HasPlayableVideo()
    {
        if (flightVideo.source == VideoSource.VideoClip && flightVideo.clip == null)
        {
            Debug.LogError("IntroManager found FlightVideo, but no VideoClip is assigned.");
            return false;
        }

        if (flightVideo.source == VideoSource.Url && string.IsNullOrWhiteSpace(flightVideo.url))
        {
            Debug.LogError("IntroManager found FlightVideo, but no video URL is assigned.");
            return false;
        }

        return true;
    }

    /// <summary>
    /// Smoothly changes a CanvasGroup alpha value over time.
    /// </summary>
    private IEnumerator FadeCanvasGroup(CanvasGroup group, float from, float to, float duration)
    {
        if (group == blackScreenGroup && to > from)
        {
            PutBlackScreenInFront();
        }

        if (group == null)
        {
            yield break;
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
    /// Keeps StoryText visible over the black background during dialogue.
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
    /// Moves BlackScreen forward so it can fade over the video.
    /// </summary>
    private void PutBlackScreenInFront()
    {
        if (blackScreen != null)
        {
            blackScreen.transform.SetAsLastSibling();
        }
    }

    /// <summary>
    /// Stops the sequence if a required intro object is missing.
    /// </summary>
    private bool HasRequiredReferences()
    {
        bool hasReferences = true;

        if (storyText == null)
        {
            Debug.LogError("IntroManager could not find a TextMeshPro object named StoryText.");
            hasReferences = false;
        }

        if (blackScreen == null || blackScreenGroup == null)
        {
            Debug.LogError("IntroManager could not find a UI Image named BlackScreen.");
            hasReferences = false;
        }

        if (flightVideo == null)
        {
            Debug.LogError("IntroManager could not find a VideoPlayer object named FlightVideo.");
            hasReferences = false;
        }

        return hasReferences;
    }
}

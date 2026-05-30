using UnityEngine;

/// <summary>
/// Starts the ending sequence when the player walks into this trigger.
/// Attach this script to the EndingTrigger GameObject.
/// </summary>
public class EndingTrigger : MonoBehaviour
{
    [Header("Ending Setup")]
    [SerializeField] private EndingSequenceManager endingManager;
    [SerializeField] private string playerTag = "Player";

    [Header("Trigger Rules")]
    [SerializeField] private bool triggerOnlyOnce = true;

    private bool hasTriggered;
    private Collider triggerCollider;

    private void Awake()
    {
        // Remember the collider so we can make sure it works as a trigger zone.
        triggerCollider = GetComponent<Collider>();

        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Stop duplicate starts if the player touches the trigger more than once.
        if (triggerOnlyOnce && hasTriggered)
        {
            return;
        }

        // Only the player should be allowed to start the ending.
        if (!IsPlayer(other))
        {
            return;
        }

        if (endingManager == null)
        {
            Debug.LogWarning("EndingTrigger has no EndingSequenceManager assigned.");
            return;
        }

        hasTriggered = true;

        // Turn this trigger off after it starts the ending.
        if (triggerCollider != null)
        {
            triggerCollider.enabled = false;
        }

        // Start the full cinematic ending sequence.
        endingManager.StartEnding();
    }

    /// <summary>
    /// Checks for the Player tag only, so other colliders cannot start the ending.
    /// </summary>
    private bool IsPlayer(Collider other)
    {
        if (string.IsNullOrEmpty(playerTag))
        {
            return false;
        }

        try
        {
            return other.CompareTag(playerTag);
        }
        catch (UnityException)
        {
            return false;
        }
    }
}

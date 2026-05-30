using System.Collections;
using UnityEngine;

/// <summary>
/// Opens the VillageGate when the player enters this trigger while carrying the Village Key.
/// Attach this script to the GateTrigger object.
/// </summary>
public class GateUnlock : MonoBehaviour
{
    [Header("Gate References")]
    [SerializeField] private Transform villageGate;
    [SerializeField] private Collider villageGateCollider;

    [Header("Player Detection")]
    [SerializeField] private string playerTag = "Player";

    [Header("Messages")]
    [SerializeField] private string lockedMessage = "The gate is locked.";
    [SerializeField] private string openedMessage = "The gate opens slowly...";

    [Header("Opening Motion")]
    [SerializeField] private Vector3 openPositionOffset = Vector3.zero;
    [SerializeField] private Vector3 openRotationOffset = new Vector3(0f, 90f, 0f);
    [SerializeField] private float openDuration = 4f;

    [Header("Sound")]
    [SerializeField] private AudioClip gateOpenSound;
    [SerializeField] private float gateOpenVolume = 0.9f;

    private bool gateOpened;
    private Coroutine openRoutine;

    private void Reset()
    {
        // The GateTrigger needs to be a trigger collider so walking into it starts the check.
        Collider triggerCollider = GetComponent<Collider>();
        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
        }
    }

    private void Awake()
    {
        // Beginner-friendly fallback: find the gate by its required scene name.
        if (villageGate == null)
        {
            GameObject gateObject = GameObject.Find("VillageGate");
            if (gateObject != null)
            {
                villageGate = gateObject.transform;
            }
        }

        // If no collider was assigned, use the collider on the gate object.
        if (villageGateCollider == null && villageGate != null)
        {
            villageGateCollider = villageGate.GetComponent<Collider>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only the player should test the gate.
        if (!other.CompareTag(playerTag))
        {
            return;
        }

        if (!KeyPickup.hasVillageKey)
        {
            SimpleUIMessage.Show(lockedMessage);
            return;
        }

        OpenGate();
    }

    /// <summary>
    /// Starts the slow gate opening once, then keeps it open.
    /// </summary>
    private void OpenGate()
    {
        if (gateOpened)
        {
            return;
        }

        gateOpened = true;
        SimpleUIMessage.Show(openedMessage);

        if (villageGateCollider != null)
        {
            villageGateCollider.enabled = false;
        }

        if (gateOpenSound != null)
        {
            AudioSource.PlayClipAtPoint(gateOpenSound, transform.position, gateOpenVolume);
        }

        if (villageGate != null)
        {
            openRoutine = StartCoroutine(OpenGateRoutine());
        }
        else
        {
            Debug.LogWarning("GateUnlock could not find VillageGate. Assign it in the Inspector.");
        }
    }

    /// <summary>
    /// Moves and rotates the gate over time for a slow horror-style reveal.
    /// </summary>
    private IEnumerator OpenGateRoutine()
    {
        Vector3 startPosition = villageGate.position;
        Quaternion startRotation = villageGate.rotation;
        Vector3 endPosition = startPosition + openPositionOffset;
        Quaternion endRotation = startRotation * Quaternion.Euler(openRotationOffset);

        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float percent = Mathf.Clamp01(elapsed / openDuration);
            float easedPercent = Mathf.SmoothStep(0f, 1f, percent);

            villageGate.position = Vector3.Lerp(startPosition, endPosition, easedPercent);
            villageGate.rotation = Quaternion.Slerp(startRotation, endRotation, easedPercent);

            yield return null;
        }

        villageGate.position = endPosition;
        villageGate.rotation = endRotation;
        openRoutine = null;
    }
}

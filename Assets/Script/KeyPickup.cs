using UnityEngine;

/// <summary>
/// Collects the Village Key when the player enters this object's trigger.
/// Attach this script to the VillageKey object.
/// </summary>
public class KeyPickup : MonoBehaviour
{
    // Global inventory flag used by the gate to know if the player has the key.
    public static bool hasVillageKey;

    [Header("Pickup Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string pickupMessage = "Village Key Found";

    [Header("Sound")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private float pickupVolume = 0.8f;

    private bool collected;

    private void Reset()
    {
        // Make setup easier when the script is first added in the Inspector.
        Collider keyCollider = GetComponent<Collider>();
        if (keyCollider != null)
        {
            keyCollider.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignore anything that is not the player, and stop double pickups.
        if (collected || !other.CompareTag(playerTag))
        {
            return;
        }

        CollectKey();
    }

    /// <summary>
    /// Stores the key, plays feedback, and removes the key from the world.
    /// </summary>
    private void CollectKey()
    {
        collected = true;
        hasVillageKey = true;

        SimpleUIMessage.Show(pickupMessage);

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, pickupVolume);
        }

        gameObject.SetActive(false);
    }
}

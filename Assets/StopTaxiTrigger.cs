using UnityEngine;

public class StopTaxiTrigger : MonoBehaviour
{
    public AutoTaxi taxi;
    public GameObject player;
    public AudioSource brakeSound;
    public Camera mainCamera;
    public GameObject firstPersonCamera;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("TRIGGER HIT");

        if (other.CompareTag("Player"))
        {
            brakeSound.Play();
            Debug.Log("BRAKE SOUND PLAY");

            taxi.StopTaxi();

            Rigidbody rb = taxi.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            Vector3 exitPosition =
                taxi.transform.position
                - taxi.transform.right * 3f;

            player.transform.position = exitPosition;

            mainCamera.gameObject.SetActive(false);

            firstPersonCamera.SetActive(true);

            FirstPersonMovement movement =
                player.GetComponent<FirstPersonMovement>();

            if (movement != null)
            {
                movement.enabled = true;
            }

            Jump jump =
                player.GetComponent<Jump>();

            if (jump != null)
            {
                jump.enabled = true;
            }

            Crouch crouch =
                player.GetComponent<Crouch>();

            if (crouch != null)
            {
                crouch.enabled = true;
            }

            FlashlightToggle flashlightToggle =
                player.GetComponent<FlashlightToggle>();

            if (flashlightToggle != null)
            {
                flashlightToggle.enabled = true;

                if (flashlightToggle.flashlight != null)
                {
                    flashlightToggle.flashlight.enabled = true;
                }
            }

            Debug.Log("Taxi stopped!");
        }
    }
}
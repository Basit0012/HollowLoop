using UnityEngine;

public class AutoTaxi : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody rb;
    private bool canMove = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (canMove)
        {
            rb.linearVelocity = transform.forward * speed;
        }
    }

    public void StopTaxi()
    {
        canMove = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
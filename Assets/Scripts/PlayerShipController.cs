using UnityEngine;

// Drives the player ship using a Rigidbody.
// W/S (or up/down) accelerates forward/back, A/D (or left/right) turns.
[RequireComponent(typeof(Rigidbody))]
public class PlayerShipController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float accelerationForce = 800f;
    [SerializeField] private float reverseForce = 400f;
    [SerializeField] private float maxSpeed = 12f;
    [SerializeField] private float linearDrag = 1.2f;

    [Header("Turning")]
    [SerializeField] private float turnTorque = 200f;
    [SerializeField] private float angularDrag = 3f;
    // Turning gets weaker when nearly stopped, like a real boat.
    [SerializeField] private float minSpeedForFullTurn = 1.5f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = linearDrag;
        rb.angularDamping = angularDrag;
        // Keep the ship upright; ocean is flat for the prototype.
        rb.constraints = RigidbodyConstraints.FreezePositionY
                       | RigidbodyConstraints.FreezeRotationX
                       | RigidbodyConstraints.FreezeRotationZ;
    }

    private void FixedUpdate()
    {
        float throttle = Input.GetAxis("Vertical");   // W/S
        float steer    = Input.GetAxis("Horizontal"); // A/D

        // Forward / reverse thrust.
        if (throttle > 0f)
        {
            rb.AddForce(transform.forward * throttle * accelerationForce * Time.fixedDeltaTime,
                        ForceMode.Force);
        }
        else if (throttle < 0f)
        {
            rb.AddForce(transform.forward * throttle * reverseForce * Time.fixedDeltaTime,
                        ForceMode.Force);
        }

        // Cap horizontal speed.
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVel.magnitude > maxSpeed)
        {
            flatVel = flatVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(flatVel.x, rb.linearVelocity.y, flatVel.z);
        }

        // Turning. Scale down at very low speeds so the ship doesn't spin in place.
        float speedFactor = Mathf.Clamp01(flatVel.magnitude / minSpeedForFullTurn);
        rb.AddTorque(transform.up * steer * turnTorque * speedFactor * Time.fixedDeltaTime,
                     ForceMode.Force);
    }
}

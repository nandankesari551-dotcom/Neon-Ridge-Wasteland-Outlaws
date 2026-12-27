using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BikeController : MonoBehaviour
{
    public float acceleration = 22f;
    public float reverseAcceleration = 10f;
    public float steering = 72f;
    public float brakeForce = 16f;
    public float maxSpeed = 42f;
    public float boostForce = 34f;
    public float boostDuration = 1.2f;

    private Rigidbody rb;
    private float boostRemaining;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, -0.45f, 0f);
        rb.angularDrag = 4f;
    }

    private void FixedUpdate()
    {
        float throttle = Input.GetAxisRaw("Vertical");
        float steer = Input.GetAxisRaw("Horizontal");
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        float speed = Vector3.Dot(rb.velocity, forward);
        if (throttle > 0f)
        {
            rb.AddForce(forward * throttle * acceleration, ForceMode.Acceleration);
        }
        else if (throttle < 0f)
        {
            rb.AddForce(forward * throttle * reverseAcceleration, ForceMode.Acceleration);
        }

        if (Input.GetKey(KeyCode.Space))
        {
            rb.AddForce(-rb.velocity * brakeForce, ForceMode.Acceleration);
        }

        if (Input.GetKey(KeyCode.LeftShift) && speed > 4f && boostRemaining <= 0f)
        {
            boostRemaining = boostDuration;
        }

        if (boostRemaining > 0f)
        {
            rb.AddForce(forward * boostForce, ForceMode.Acceleration);
            boostRemaining -= Time.fixedDeltaTime;
        }

        float speedFactor = Mathf.Clamp01(rb.velocity.magnitude / 18f);
        rb.AddTorque(Vector3.up * steer * steering * speedFactor, ForceMode.Acceleration);

        Vector3 horizontalVelocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if (horizontalVelocity.magnitude > maxSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * maxSpeed;
            rb.velocity = new Vector3(horizontalVelocity.x, rb.velocity.y, horizontalVelocity.z);
        }
    }
}

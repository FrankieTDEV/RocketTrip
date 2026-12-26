using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
public class RocketEngine : MonoBehaviour
{
    private Rigidbody rb;

    [Header("engine")]
    [SerializeField] private float maxThrust = 150000f;
    [SerializeField] private float changeSpeed = 0.25f;
    [SerializeField] private float thrustResponse = 0.15f;

    [Header("rotation")]
    [SerializeField] private float rotationTorque = 20f;
    [SerializeField] private float angularDamping = 0.05f;
    [SerializeField] private float rotationSmoothness = 1.5f;
    private float maxRotationSpeed = 35f;
    private float rotationResponsiveness = 5f;

    private Vector3 currentRotationInput;


    private float rocketMass = 10000f;

    [Range(0f, 1f)]
    [SerializeField] private float throttle;

    private float currentThrust;
    private float targetThrust;

    private float pitch;
    private float yaw;
    private float roll;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.angularVelocity = Vector3.zero;
        rb.velocity = Vector3.zero;
        rb.centerOfMass = Vector3.zero;

        rb.mass = rocketMass;
        rb.useGravity = false;
        rb.drag = 0f;
        rb.angularDrag = angularDamping;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.isKinematic = false;
    }

    private void Update()
    {
        InputHandle();
    }


    private void InputHandle()
    {
        if(Input.GetKey(KeyCode.LeftShift))
        {
            throttle += changeSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.LeftControl))
        {
            throttle -= changeSpeed * Time.deltaTime;
        }

        throttle = Mathf.Clamp01(throttle);
        pitch = 0;
        yaw = 0;
        roll = 0;

        if (Input.GetKey(KeyCode.W)) pitch = 1f;
        if (Input.GetKey(KeyCode.S)) pitch = -1f;

        if (Input.GetKey(KeyCode.D)) yaw = 1f;
        if (Input.GetKey(KeyCode.A)) yaw = -1f;

        if (Input.GetKey(KeyCode.E)) roll = -1f;
        if (Input.GetKey(KeyCode.Q)) roll = 1f;
    }

    private void FixedUpdate()
    {
        UpdateEngine();
        ApplyRotation();
        ApplyThrust();
    }

    private void UpdateEngine()
    {
        targetThrust = maxThrust * throttle;

        currentThrust = Mathf.MoveTowards(currentThrust, targetThrust, maxThrust * thrustResponse * Time.fixedDeltaTime);
    }

    private void ApplyThrust()
    {
        rb.AddForce(transform.forward * currentThrust,ForceMode.Force);
    }

    private void ApplyRotation()
    {
        Vector3 input = new Vector3(pitch, yaw, roll);
        Vector3 targetAngularVelocity = input * maxRotationSpeed * Mathf.Deg2Rad;
        Vector3 currentAngularVelocity = transform.InverseTransformDirection(rb.angularVelocity);          
        Vector3 velocityDifference =   targetAngularVelocity - currentAngularVelocity;        
        rb.AddRelativeTorque(velocityDifference * rotationResponsiveness,ForceMode.Acceleration);
            
    }
}

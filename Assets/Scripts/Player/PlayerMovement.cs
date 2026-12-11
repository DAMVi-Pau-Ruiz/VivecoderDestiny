
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float forwardSpeed = 8f;
    [SerializeField] private float lateralSpeed = 10f;
    [SerializeField] private float lateralSmoothTime = 0.1f;
    [SerializeField] private float horizontalLimit = 4f;

    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;

    private Rigidbody rb;

    private float lateralVelocity;
    private float smoothVelocity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
    }


    private void FixedUpdate()
    {
        float input = moveAction.action.ReadValue<float>();

        lateralVelocity = Mathf.SmoothDamp(
            lateralVelocity,
            input * lateralSpeed,
            ref smoothVelocity,
            lateralSmoothTime
        );

        Vector3 velocity = rb.linearVelocity;

        velocity.x = lateralVelocity;
        velocity.z = forwardSpeed;

        if ((rb.position.x >= horizontalLimit && velocity.x > 0f) ||
            (rb.position.x <= -horizontalLimit && velocity.x < 0f))
        {
            velocity.x = 0f;
            lateralVelocity = 0f;
            smoothVelocity = 0f;
        }

        rb.linearVelocity = velocity;
    }

}

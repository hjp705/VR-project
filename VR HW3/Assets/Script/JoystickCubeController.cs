
using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class JoystickCubeController : NetworkBehaviour
{
    public ArduinoSerial arduino;
    [Min(0)] public float moveSpeed = 1.5f;
    public float fallHeight = -1f;
    public bool invertX;
    public bool invertY;

    private NetworkVariable<bool> hasFallen =
        new NetworkVariable<bool>(false);

    public bool HasFallen => hasFallen.Value;

    private Rigidbody body;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        startPosition = body.position;
        startRotation = body.rotation;
    }

    void FixedUpdate()
    {
        // Only the PC Host controls physics
        if (!IsSpawned || !IsServer)
            return;

        if (HasFallen)
            return;

        Vector3 velocity = body.linearVelocity;

        if (body.position.y < fallHeight)
        {
            hasFallen.Value = true;

            body.linearVelocity = new Vector3(
                0f, velocity.y, 0f);

            Debug.Log("Cube fell below the platform.", this);

            if (arduino != null)
                arduino.LEDOn();

            return;
        }

        Vector2 input = arduino != null
            ? arduino.Joystick
            : Vector2.zero;

        input = Vector2.ClampMagnitude(input, 1f)
            * moveSpeed;

        body.linearVelocity = new Vector3(
            invertX ? -input.x : input.x,
            velocity.y,
            invertY ? -input.y : input.y);
    }

    public void ResetCube()
    {
        if (!IsSpawned)
            return;

        if (IsServer)
            ExecuteReset();
        else
            RequestResetRpc();
    }

    [Rpc(SendTo.Server)]
    private void RequestResetRpc()
    {
        ExecuteReset();
    }

    private void ExecuteReset()
    {
        if (!IsServer)
            return;

        body.position = startPosition;
        body.rotation = startRotation;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;

        hasFallen.Value = false;

        if (arduino != null)
            arduino.LEDOff();

        Debug.Log("Cube Reset.");
    }
}


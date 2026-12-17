using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Identity")]
    [SerializeField] private PlayerSide side = PlayerSide.Player1;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Local Keyboard Input")]
    [SerializeField] private bool enableLocalInput = true;
    [SerializeField] private Key upKey = Key.W;
    [SerializeField] private Key downKey = Key.S;
    [SerializeField] private Key leftKey = Key.A;
    [SerializeField] private Key rightKey = Key.D;

    private Rigidbody body;
    private Vector3 movementInput;

    public PlayerSide Side => side;

    public bool EnableLocalInput
    {
        get => enableLocalInput;
        set
        {
            enableLocalInput = value;
            if (!value)
            {
                movementInput = Vector3.zero;
            }
        }
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (enableLocalInput)
        {
            SetMovementInput(ReadInput());
        }
    }

    private void FixedUpdate()
    {
        ApplyMovement();
    }

    // Entry point for any input source (keyboard now, network-authorized input later).
    public void SetMovementInput(Vector3 direction)
    {
        direction.y = 0f;
        movementInput = Vector3.ClampMagnitude(direction, 1f);
    }

    private Vector3 ReadInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return Vector3.zero;
        }

        float x = (keyboard[rightKey].isPressed ? 1f : 0f) - (keyboard[leftKey].isPressed ? 1f : 0f);
        float z = (keyboard[upKey].isPressed ? 1f : 0f) - (keyboard[downKey].isPressed ? 1f : 0f);
        return new Vector3(x, 0f, z);
    }

    private void ApplyMovement()
    {
        // Velocity (not MovePosition) so players are stopped by walls and by each other.
        body.linearVelocity = movementInput * moveSpeed;

        if (movementInput.sqrMagnitude > 0.0001f)
        {
            body.MoveRotation(Quaternion.LookRotation(movementInput, Vector3.up));
        }
    }
}

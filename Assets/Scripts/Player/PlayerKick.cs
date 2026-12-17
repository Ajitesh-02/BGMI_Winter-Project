using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerKick : MonoBehaviour
{
    [Header("Ball")]
    [SerializeField] private Rigidbody ball;

    [Header("Kick")]
    [SerializeField] private float kickDistance = 1.6f;
    [SerializeField] private float kickForce = 6f;
    [SerializeField] private float kickCooldown = 0.4f;

    [Header("Local Keyboard Input")]
    [SerializeField] private bool enableLocalInput = true;
    [SerializeField] private Key kickKey = Key.Space;

    private Rigidbody body;
    private float nextKickTime;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();

        if (ball == null)
        {
            Debug.LogWarning($"{name}: PlayerKick has no Ball Rigidbody assigned.", this);
        }
    }

    private void Update()
    {
        if (!enableLocalInput)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard[kickKey].wasPressedThisFrame)
        {
            TryKick();
        }
    }

    // Returns true if the kick was applied. Independent of keyboard input.
    public bool TryKick()
    {
        if (ball == null || Time.time < nextKickTime)
        {
            return false;
        }

        Vector3 toBall = ball.position - body.position;
        toBall.y = 0f;
        if (toBall.magnitude > kickDistance)
        {
            return false;
        }

        // Always the facing direction, never aimed at the ball.
        Vector3 kickDirection = body.rotation * Vector3.forward;
        kickDirection.y = 0f;
        kickDirection.Normalize();

        ball.AddForce(kickDirection * kickForce, ForceMode.Impulse);
        nextKickTime = Time.time + kickCooldown;
        return true;
    }
}

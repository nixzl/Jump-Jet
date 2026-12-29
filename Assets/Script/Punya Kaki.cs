using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PunyaKaki : MonoBehaviour
{
    [Header("Movement")]
    public float movementSpeed = 7.5f;
    public bool wrapHorizontally = true;
    public float horizontalWrapMargin = 0.35f;
    public float maxTiltAngle = 8f;

    [Header("Mobile Tilt Controls")]
    public bool useTiltControls = true;
    public float tiltSensitivity = 2.5f;
    [Range(0f, 0.3f)]
    public float tiltDeadZone = 0.04f;
    public float tiltSmoothing = 10f;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private float movement = 0f;
    private float smoothedTilt = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;

        // Prevent the screen from dimming during tilt-only mobile play
        if (Application.isMobilePlatform)
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }

    void Update()
    {
        float input = ReadInput();
        movement = input * movementSpeed;

        // Subtle lean toward movement direction
        float targetAngle = -input * maxTiltAngle;
        float smoothedAngle = Mathf.LerpAngle(transform.eulerAngles.z, targetAngle, Time.deltaTime * 12f);
        transform.rotation = Quaternion.Euler(0f, 0f, smoothedAngle);

        if (wrapHorizontally)
        {
            WrapPosition();
        }
    }

    void FixedUpdate()
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.x = movement;
        rb.linearVelocity = velocity;
    }

    private float ReadInput()
    {
        float keyboardInput = Input.GetAxisRaw("Horizontal");

        // Keep keyboard input working in the Editor or on PC
        if (Mathf.Abs(keyboardInput) > 0.01f)
        {
            smoothedTilt = 0f;
            return keyboardInput;
        }

        if (!useTiltControls)
        {
            smoothedTilt = 0f;
            return 0f;
        }

        float rawTilt = Input.acceleration.x;

        // Ignore tiny sensor noise when holding the phone level
        if (Mathf.Abs(rawTilt) < tiltDeadZone)
        {
            rawTilt = 0f;
        }
        else
        {
            // Remap past the dead zone so speed ramps smoothly from 0
            rawTilt = Mathf.Sign(rawTilt) * ((Mathf.Abs(rawTilt) - tiltDeadZone) / (1f - tiltDeadZone));
        }

        float targetTilt = Mathf.Clamp(rawTilt * tiltSensitivity, -1f, 1f);
        smoothedTilt = Mathf.Lerp(smoothedTilt, targetTilt, Time.deltaTime * tiltSmoothing);

        return smoothedTilt;
    }

    private void WrapPosition()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }

        float halfWidth = mainCamera.orthographic
            ? mainCamera.orthographicSize * mainCamera.aspect
            : 8.5f;
        float limit = halfWidth + horizontalWrapMargin;

        Vector3 pos = transform.position;
        if (pos.x > limit)
        {
            pos.x = -limit;
            transform.position = pos;
        }
        else if (pos.x < -limit)
        {
            pos.x = limit;
            transform.position = pos;
        }
    }
}
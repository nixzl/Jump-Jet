using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PunyaKaki : MonoBehaviour
{
    public float movementSpeed = 7.5f;
    public bool wrapHorizontally = true;
    public float horizontalWrapMargin = 0.35f;
    public float maxTiltAngle = 8f;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private float movement = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");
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

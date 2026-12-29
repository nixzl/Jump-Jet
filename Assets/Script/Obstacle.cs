using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Placeholder Motion")]
    public bool canMove = false;
    public float moveSpeed = 1.8f;
    public float moveRange = 1.8f;
    public float rotationSpeed = 0f;
    public float wobbleAngle = 12f;
    public float wobbleSpeed = 2.6f;

    [Header("Pulse")]
    public float pulseAmount = 0.08f;
    public float pulseSpeed = 3.5f;

    private float startX;
    private float minBoundX = -6f;
    private float maxBoundX = 6f;
    private float phaseOffset;
    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Start()
    {
        startX = transform.position.x;
    }

    public void SetupPatrol(bool enableMove, float worldHalfBound, float speed)
    {
        canMove = enableMove;
        moveSpeed = speed;
        minBoundX = -worldHalfBound;
        maxBoundX = worldHalfBound;
        startX = transform.position.x;
    }

    private void Update()
    {
        if (canMove)
        {
            float targetX = startX + Mathf.Sin(Time.time * moveSpeed + phaseOffset) * moveRange;
            targetX = Mathf.Clamp(targetX, minBoundX, maxBoundX);
            transform.position = new Vector3(targetX, transform.position.y, transform.position.z);
        }

        if (Mathf.Abs(rotationSpeed) > 0.01f)
        {
            transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
        }
        else
        {
            float z = Mathf.Sin(Time.time * wobbleSpeed + phaseOffset) * wobbleAngle;
            transform.rotation = Quaternion.Euler(0f, 0f, z);
        }

        float scaleFactor = 1f + Mathf.Sin(Time.time * pulseSpeed + phaseOffset) * pulseAmount;
        transform.localScale = baseScale * scaleFactor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            AudioManager audioManager = audioObj.GetComponent<AudioManager>();
            if (audioManager != null)
            {
                audioManager.PlayHit();
            }
        }

        GameManager.TriggerGameOver();
    }
}

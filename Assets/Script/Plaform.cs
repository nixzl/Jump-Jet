using System.Collections;
using UnityEngine;

public enum PlatformType
{
    Normal,
    WaterBoost,
    Fragile
}

public class Platform : MonoBehaviour
{
    public PlatformType platformType = PlatformType.Normal;
    public float jumpForce = 11f;

    [Header("Fragile Settings")]
    public bool giveBounceBeforeBreak = true;
    public float breakShakeDuration = 0.12f;
    public float breakFallDuration = 0.35f;
    public float breakFallSpeed = 4.5f;

    [Header("Bounce Feel")]
    public float squashAmount = 0.18f;
    public float squashDuration = 0.12f;

    private AudioManager audioManager;
    private Collider2D col;
    private SpriteRenderer spriteRenderer;
    private Vector3 originalScale;
    private Color originalColor;
    private bool isBroken = false;
    private Coroutine squashRoutine;

    public bool IsFragile => platformType == PlatformType.Fragile;

    private void Awake()
    {
        GameObject audioObj = GameObject.FindGameObjectWithTag("Audio");
        if (audioObj != null)
        {
            audioManager = audioObj.GetComponent<AudioManager>();
        }

        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (isBroken) return;
        if (!collision.collider.CompareTag("Player")) return;

        // Only trigger when falling downward onto the top (PlatformEffector2D enforces one-way)
        if (collision.relativeVelocity.y > 0.05f) return;

        Rigidbody2D rb = collision.collider.GetComponent<Rigidbody2D>();
        if (rb == null) return;
        if (rb.linearVelocity.y > 0.25f) return;

        if (platformType == PlatformType.Fragile)
        {
            if (giveBounceBeforeBreak)
            {
                ApplyBounce(rb, jumpForce);
            }
            if (audioManager != null)
            {
                audioManager.PlayBreak();
            }
            StartCoroutine(BreakRoutine());
            return;
        }

        ApplyBounce(rb, jumpForce);

        if (audioManager != null)
        {
            if (platformType == PlatformType.WaterBoost)
            {
                audioManager.PlayBoost();
            }
            else
            {
                audioManager.PlayJump();
            }
        }

        if (squashRoutine != null)
        {
            StopCoroutine(squashRoutine);
        }
        squashRoutine = StartCoroutine(SquashRoutine(platformType == PlatformType.WaterBoost ? squashAmount * 1.45f : squashAmount));
    }

    private void ApplyBounce(Rigidbody2D rb, float force)
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.y = force;
        rb.linearVelocity = velocity;
    }

    private IEnumerator SquashRoutine(float amount)
    {
        Vector3 squashed = new Vector3(
            originalScale.x * (1f + amount),
            originalScale.y * (1f - amount),
            originalScale.z
        );

        float half = squashDuration * 0.5f;
        float t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / half);
            transform.localScale = Vector3.Lerp(originalScale, squashed, k);
            if (platformType == PlatformType.WaterBoost && spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(originalColor, new Color(0.65f, 0.95f, 1f, 1f), k);
            }
            yield return null;
        }

        t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / half);
            transform.localScale = Vector3.Lerp(squashed, originalScale, k);
            if (platformType == PlatformType.WaterBoost && spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(new Color(0.65f, 0.95f, 1f, 1f), originalColor, k);
            }
            yield return null;
        }

        transform.localScale = originalScale;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private IEnumerator BreakRoutine()
    {
        isBroken = true;
        if (col != null)
        {
            col.enabled = false;
        }

        Vector3 startPos = transform.position;
        float t = 0f;
        while (t < breakShakeDuration)
        {
            t += Time.deltaTime;
            float offsetX = Random.Range(-0.12f, 0.12f);
            float offsetY = Random.Range(-0.06f, 0.06f);
            transform.position = startPos + new Vector3(offsetX, offsetY, 0f);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(originalColor, new Color(0.85f, 0.45f, 0.65f, 1f), t / breakShakeDuration);
            }
            yield return null;
        }

        float fallT = 0f;
        float currentSpeed = 0f;
        while (fallT < breakFallDuration)
        {
            fallT += Time.deltaTime;
            float k = Mathf.Clamp01(fallT / breakFallDuration);
            currentSpeed += breakFallSpeed * 3.5f * Time.deltaTime;
            transform.position += Vector3.down * currentSpeed * Time.deltaTime;
            transform.Rotate(0f, 0f, 95f * Time.deltaTime);
            transform.localScale = Vector3.Lerp(originalScale, originalScale * 0.4f, k);

            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                c.a = 1f - k;
                spriteRenderer.color = c;
            }
            yield return null;
        }

        Destroy(gameObject);
    }
}

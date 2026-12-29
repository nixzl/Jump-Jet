using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxBackground : MonoBehaviour
{
    public Camera targetCamera;
    [Range(0f, 0.5f)] public float verticalParallax = 0.03f;

    private SpriteRenderer sr;
    private float startCamY;
    private float halfSpriteHeight;
    private float lastAspect = -1f;
    private float lastOrthoSize = -1f;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera != null)
        {
            startCamY = targetCamera.transform.position.y;
            FitToCameraWidth();
        }
    }

    private void FitToCameraWidth()
    {
        if (sr == null || sr.sprite == null || targetCamera == null || !targetCamera.orthographic) return;

        Vector2 spriteSize = sr.sprite.bounds.size;
        float camHeight = targetCamera.orthographicSize * 2f;
        float camWidth = camHeight * targetCamera.aspect;

        // Cover viewport width AND leave plenty of vertical height to slowly climb from hills to moon/sky
        float minScaleX = (camWidth * 1.08f) / spriteSize.x;
        float minScaleY = (camHeight * 2.2f) / spriteSize.y;
        float scale = Mathf.Max(minScaleX, minScaleY);

        transform.localScale = new Vector3(scale, scale, 1f);
        halfSpriteHeight = (spriteSize.y * scale) * 0.5f;
        lastAspect = targetCamera.aspect;
        lastOrthoSize = targetCamera.orthographicSize;
    }

    private void LateUpdate()
    {
        if (targetCamera == null || sr == null || sr.sprite == null) return;

        if (targetCamera.orthographic &&
            (Mathf.Abs(targetCamera.aspect - lastAspect) > 0.005f ||
             Mathf.Abs(targetCamera.orthographicSize - lastOrthoSize) > 0.005f))
        {
            FitToCameraWidth();
        }

        float camY = targetCamera.transform.position.y;
        float camHalfHeight = targetCamera.orthographic ? targetCamera.orthographicSize : 5.5f;

        // Keep sprite spanning completely over the camera viewport while drifting gently toward the sky
        float minOffset = camHalfHeight - halfSpriteHeight;
        float maxOffset = halfSpriteHeight - camHalfHeight;
        float drift = (camY - startCamY) * verticalParallax;
        float clampedOffset = Mathf.Clamp(maxOffset - drift, minOffset, maxOffset);

        transform.position = new Vector3(targetCamera.transform.position.x, camY + clampedOffset, 10f);
    }
}

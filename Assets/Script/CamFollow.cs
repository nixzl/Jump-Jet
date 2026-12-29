using UnityEngine;

public class CamFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.12f;
    public float yOffset = 0.5f;
    public bool lockX = true;

    private Vector3 currentVelocity;
    private float highestY;

    public float HighestY => highestY;

    private void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }

        highestY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float desiredY = target.position.y + yOffset;
        if (desiredY > highestY)
        {
            highestY = desiredY;
        }

        float targetX = lockX ? 0f : target.position.x;
        Vector3 newPos = new Vector3(targetX, highestY, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, newPos, ref currentVelocity, smoothTime);
    }
}

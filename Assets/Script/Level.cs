using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Camera mainCamera;

    [Header("Platform Prefabs")]
    public GameObject normalPlatformPrefab;
    public GameObject waterBoostPlatformPrefab;
    public GameObject fragileRockPlatformPrefab;

    [Header("Obstacle Prefab (Placeholder)")]
    public GameObject obstaclePrefab;

    [Header("Endless Spawning")]
    public float startSpawnY = 0.8f;
    public float spawnAheadDistance = 24f;
    public float despawnBelowDistance = 12f;
    public float maxHorizontalHalfRange = 6.2f;
    public float edgePadding = 1.15f;

    [Header("Vertical Spacing (Jump reachability)")]
    public float minVerticalGap = 1.55f;
    public float baseMaxVerticalGap = 2.6f;
    public float hardMaxVerticalGap = 3.45f;
    public float difficultyHeight = 220f;
    public float maxHorizontalStep = 5.4f;

    [Header("Platform Chances")]
    [Range(0f, 0.5f)] public float waterBoostChance = 0.14f;
    [Range(0f, 0.6f)] public float baseFragileChance = 0.18f;
    [Range(0f, 0.6f)] public float maxFragileChance = 0.30f;

    [Header("Obstacle Spawning")]
    public float obstacleStartY = 14f;
    [Range(0f, 0.5f)] public float baseObstacleChance = 0.10f;
    [Range(0f, 0.6f)] public float maxObstacleChance = 0.28f;
    public float minObstacleSpacingY = 5.5f;
    public float obstaclePlatformClearanceX = 2.4f;
    [Range(0f, 1f)] public float movingObstacleChance = 0.45f;

    private readonly List<GameObject> spawnedObjects = new List<GameObject>();
    private float highestSpawnedY;
    private float lastPlatformX;
    private float lastObstacleY = -999f;
    private bool lastWasWaterBoost = false;

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        highestSpawnedY = startSpawnY;
        lastPlatformX = player != null ? player.position.x : 0f;

        FillAhead();
    }

    private void Update()
    {
        FillAhead();
        CleanupBelow();
    }

    private float GetSpawnHalfWidth()
    {
        float camHalfWidth = maxHorizontalHalfRange;
        if (mainCamera != null && mainCamera.orthographic)
        {
            camHalfWidth = mainCamera.orthographicSize * mainCamera.aspect - edgePadding;
        }
        return Mathf.Max(2.2f, Mathf.Min(maxHorizontalHalfRange, camHalfWidth));
    }

    private void FillAhead()
    {
        float camY = mainCamera != null ? mainCamera.transform.position.y : 0f;
        float halfHeight = (mainCamera != null && mainCamera.orthographic) ? mainCamera.orthographicSize : 5.5f;
        float targetY = camY + halfHeight + spawnAheadDistance;

        while (highestSpawnedY < targetY)
        {
            SpawnNextStep();
        }
    }

    private void SpawnNextStep()
    {
        float t = Mathf.Clamp01(highestSpawnedY / Mathf.Max(1f, difficultyHeight));
        float maxGap = Mathf.Lerp(baseMaxVerticalGap, hardMaxVerticalGap, t);
        float gap = Random.Range(minVerticalGap, maxGap);
        float prevY = highestSpawnedY;
        float nextY = prevY + gap;

        float halfWidth = GetSpawnHalfWidth();

        // Pick a horizontally reachable X relative to the previous platform
        float minX = Mathf.Max(-halfWidth, lastPlatformX - maxHorizontalStep);
        float maxX = Mathf.Min(halfWidth, lastPlatformX + maxHorizontalStep);
        float nextX = Random.Range(minX, maxX);

        // Choose platform type (avoid chaining water boosts back-to-back)
        float fragileChance = Mathf.Lerp(baseFragileChance, maxFragileChance, t);
        GameObject prefabToSpawn = normalPlatformPrefab;
        float roll = Random.value;

        if (!lastWasWaterBoost && waterBoostPlatformPrefab != null && roll < waterBoostChance)
        {
            prefabToSpawn = waterBoostPlatformPrefab;
            lastWasWaterBoost = true;
        }
        else if (fragileRockPlatformPrefab != null && highestSpawnedY > 4f && roll < waterBoostChance + fragileChance)
        {
            prefabToSpawn = fragileRockPlatformPrefab;
            lastWasWaterBoost = false;
        }
        else
        {
            lastWasWaterBoost = false;
        }

        if (prefabToSpawn != null)
        {
            GameObject plat = Instantiate(prefabToSpawn, new Vector3(nextX, nextY, 0f), Quaternion.identity, transform);
            spawnedObjects.Add(plat);
        }

        // Occasionally add an extra fragile rock side-platform for fun variety
        if (fragileRockPlatformPrefab != null && prefabToSpawn != fragileRockPlatformPrefab && highestSpawnedY > 6f && Random.value < 0.22f)
        {
            float bonusX = nextX > 0f
                ? Random.Range(-halfWidth, Mathf.Max(-halfWidth + 0.5f, nextX - 2.6f))
                : Random.Range(Mathf.Min(halfWidth - 0.5f, nextX + 2.6f), halfWidth);

            if (Mathf.Abs(bonusX - nextX) >= 2.2f)
            {
                float bonusY = nextY + Random.Range(-0.45f, 0.45f);
                GameObject bonus = Instantiate(fragileRockPlatformPrefab, new Vector3(bonusX, bonusY, 0f), Quaternion.identity, transform);
                spawnedObjects.Add(bonus);
            }
        }

        // Spawn placeholder obstacle safely offset from the landing platform
        if (obstaclePrefab != null && nextY >= obstacleStartY && (nextY - lastObstacleY) >= minObstacleSpacingY)
        {
            float obsChance = Mathf.Lerp(baseObstacleChance, maxObstacleChance, t);
            if (Random.value < obsChance)
            {
                float obsY = (prevY + nextY) * 0.5f;
                float obsX = nextX >= 0f
                    ? Random.Range(-halfWidth + 0.4f, Mathf.Max(-halfWidth + 0.5f, nextX - obstaclePlatformClearanceX))
                    : Random.Range(Mathf.Min(halfWidth - 0.5f, nextX + obstaclePlatformClearanceX), halfWidth - 0.4f);

                if (Mathf.Abs(obsX - nextX) >= 1.8f)
                {
                    GameObject obsObj = Instantiate(obstaclePrefab, new Vector3(obsX, obsY, 0f), Quaternion.identity, transform);
                    Obstacle obs = obsObj.GetComponent<Obstacle>();
                    if (obs != null)
                    {
                        bool shouldMove = Random.value < Mathf.Lerp(movingObstacleChance * 0.5f, movingObstacleChance, t);
                        obs.SetupPatrol(shouldMove, halfWidth - 0.3f, Random.Range(1.4f, 2.8f + t));
                    }
                    spawnedObjects.Add(obsObj);
                    lastObstacleY = obsY;
                }
            }
        }

        highestSpawnedY = nextY;
        lastPlatformX = nextX;
    }

    private void CleanupBelow()
    {
        float camY = mainCamera != null ? mainCamera.transform.position.y : 0f;
        float halfHeight = (mainCamera != null && mainCamera.orthographic) ? mainCamera.orthographicSize : 5.5f;
        float cutoffY = camY - halfHeight - despawnBelowDistance;

        for (int i = spawnedObjects.Count - 1; i >= 0; i--)
        {
            GameObject obj = spawnedObjects[i];
            if (obj == null)
            {
                spawnedObjects.RemoveAt(i);
                continue;
            }

            if (obj.transform.position.y < cutoffY)
            {
                Destroy(obj);
                spawnedObjects.RemoveAt(i);
            }
        }
    }
}

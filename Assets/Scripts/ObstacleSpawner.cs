using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpawnableObject
{
    public GameObject prefab;
    public Vector3 positionOffset;
    public Vector3 rotationEuler;
}

public class ObstacleSpawner : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public CoinCounter coinCounter;

    [Header("Track Lane Spawn Points")]
    public Transform leftTrackSpawn;
    public Transform middleTrackSpawn;
    public Transform rightTrackSpawn;

    [Header("Prefabs")]
    public SpawnableObject[] obstaclePrefabs; // no-ramp train, cone, barrier
    public SpawnableObject[] rampPrefabs;     // ramp trains only
    public GameObject coinPrefab;

    [Header("Spawn Settings")]
    public float spawnAheadDistance = 100f;
    public float segmentSpacing = 25f;
    public float startSpawnZ = 50f;
    public float destroyBehindDistance = 30f;

    [Header("Spawn Chances")]
    [Range(0f, 1f)]
    public float obstacleChance = 0.5f;

    [Range(0f, 1f)]
    public float rampChance = 0.3f;

    [Range(0f, 1f)]
    public float coinChance = 0.6f;

    [Header("Global Obstacle Adjustments")]
    public Vector3 obstaclePositionOffset = Vector3.zero;
    public Vector3 obstacleRotationEuler = Vector3.zero;

    [Header("Global Ramp Adjustments")]
    public Vector3 rampPositionOffset = Vector3.zero;
    public Vector3 rampRotationEuler = Vector3.zero;

    [Header("Coin Adjustments")]
    public float coinY = 1.2f;
    public Vector3 coinPositionOffset = Vector3.zero;
    public Vector3 coinRotationEuler = new Vector3(90f, 0f, 0f);

    [Header("Debug / Testing")]
    public bool cycleObstaclePrefabs = false;
    public bool showSpawnLogs = true;

    private float nextSpawnZ;
    private int obstacleCycleIndex = 0;
    private int rampCycleIndex = 0;

    private readonly List<GameObject> spawnedObjects = new List<GameObject>();

    private void Start()
    {
        Debug.Log("ObstacleSpawner Start is running.");

        if (player != null)
        {
            ResetSpawner(player.position.z);
        }
        else
        {
            Debug.LogWarning("ObstacleSpawner has no Player assigned.");
        }
    }

    private void Update()
    {
        if (player == null) return;

        while (nextSpawnZ < player.position.z + spawnAheadDistance)
        {
            SpawnSegment(nextSpawnZ);
            nextSpawnZ += segmentSpacing;
        }

        DestroyOldObjects();
    }

    public void ResetSpawner(float playerZ)
    {
        ClearAll();

        nextSpawnZ = playerZ + startSpawnZ;
        obstacleCycleIndex = 0;
        rampCycleIndex = 0;

        for (int i = 0; i < 5; i++)
        {
            SpawnSegment(nextSpawnZ);
            nextSpawnZ += segmentSpacing;
        }
    }

    private void SpawnSegment(float zPosition)
    {
        int lane = Random.Range(0, 3);
        float roll = Random.value;

        if (roll < obstacleChance)
        {
            SpawnObstacle(lane, zPosition);
        }
        else if (roll < obstacleChance + rampChance)
        {
            SpawnRamp(lane, zPosition);
        }

        if (Random.value < coinChance)
        {
            int coinLane = Random.Range(0, 3);
            SpawnCoinLine(coinLane, zPosition + 6f);
        }
    }

    private Transform GetLaneSpawnPoint(int lane)
    {
        if (lane == 0) return leftTrackSpawn;
        if (lane == 1) return middleTrackSpawn;
        return rightTrackSpawn;
    }

    private Vector3 GetLanePosition(int lane, float zPosition)
    {
        Transform laneSpawn = GetLaneSpawnPoint(lane);

        if (laneSpawn == null)
        {
            Debug.LogWarning("Missing lane spawn point for lane " + lane);
            return new Vector3(0f, 0f, zPosition);
        }

        return new Vector3(
            laneSpawn.position.x,
            laneSpawn.position.y,
            zPosition
        );
    }

    private void SpawnObstacle(int lane, float zPosition)
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
        {
            Debug.LogWarning("No obstacle prefabs assigned.");
            return;
        }

        SpawnableObject selected;

        if (cycleObstaclePrefabs)
        {
            selected = obstaclePrefabs[obstacleCycleIndex % obstaclePrefabs.Length];
            obstacleCycleIndex++;
        }
        else
        {
            selected = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
        }

        SpawnObject(
            selected,
            lane,
            zPosition,
            obstaclePositionOffset,
            obstacleRotationEuler,
            "OBSTACLE"
        );
    }

    private void SpawnRamp(int lane, float zPosition)
    {
        if (rampPrefabs == null || rampPrefabs.Length == 0)
        {
            Debug.LogWarning("No ramp prefabs assigned.");
            return;
        }

        SpawnableObject selected;

        if (cycleObstaclePrefabs)
        {
            selected = rampPrefabs[rampCycleIndex % rampPrefabs.Length];
            rampCycleIndex++;
        }
        else
        {
            selected = rampPrefabs[Random.Range(0, rampPrefabs.Length)];
        }

        SpawnObject(
            selected,
            lane,
            zPosition,
            rampPositionOffset,
            rampRotationEuler,
            "RAMP"
        );
    }

    private void SpawnObject(
        SpawnableObject selected,
        int lane,
        float zPosition,
        Vector3 globalPositionOffset,
        Vector3 globalRotationEuler,
        string objectType
    )
    {
        if (selected == null || selected.prefab == null)
        {
            Debug.LogWarning("Missing prefab in " + objectType + " list.");
            return;
        }

        Vector3 spawnPosition = GetLanePosition(lane, zPosition);
        spawnPosition += globalPositionOffset;
        spawnPosition += selected.positionOffset;

        Quaternion spawnRotation = Quaternion.Euler(
            globalRotationEuler + selected.rotationEuler
        );

        GameObject spawned = Instantiate(
            selected.prefab,
            spawnPosition,
            spawnRotation
        );

        spawnedObjects.Add(spawned);

        if (showSpawnLogs)
        {
            Debug.Log(
                "Spawned " + objectType + ": " +
                selected.prefab.name +
                " | Lane: " + lane +
                " | Position: " + spawnPosition
            );
        }
    }

    private void SpawnCoinLine(int lane, float startZ)
    {
        if (coinPrefab == null)
        {
            Debug.LogWarning("Coin Prefab is missing.");
            return;
        }

        Vector3 lanePosition = GetLanePosition(lane, startZ);

        for (int i = 0; i < 4; i++)
        {
            Vector3 spawnPosition = new Vector3(
                lanePosition.x,
                coinY,
                startZ + i * 1.5f
            );

            spawnPosition += coinPositionOffset;

            Quaternion coinRotation = Quaternion.Euler(coinRotationEuler);

            GameObject coin = Instantiate(
                coinPrefab,
                spawnPosition,
                coinRotation
            );

            CoinPickup pickup = coin.GetComponent<CoinPickup>();
            if (pickup != null)
            {
                pickup.coinCounter = coinCounter;
            }

            coin.SetActive(true);
            spawnedObjects.Add(coin);

            if (showSpawnLogs)
            {
                Debug.Log("Spawned COIN at " + spawnPosition);
            }
        }
    }

    private void DestroyOldObjects()
    {
        for (int i = spawnedObjects.Count - 1; i >= 0; i--)
        {
            if (spawnedObjects[i] == null)
            {
                spawnedObjects.RemoveAt(i);
                continue;
            }

            if (spawnedObjects[i].transform.position.z < player.position.z - destroyBehindDistance)
            {
                Destroy(spawnedObjects[i]);
                spawnedObjects.RemoveAt(i);
            }
        }
    }

    public void ClearAll()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
            {
                Destroy(obj);
            }
        }

        spawnedObjects.Clear();
    }
}
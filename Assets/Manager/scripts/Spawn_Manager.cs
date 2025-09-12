using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance;

    public List<Transform> spawnPoints = new List<Transform>();
    private List<Transform> availableSpawnPoints = new List<Transform>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        availableSpawnPoints = new List<Transform>(spawnPoints);
    }

    public Transform GetRandomSpawnPoint()
    {
        if (availableSpawnPoints.Count == 0)
        {
            availableSpawnPoints = new List<Transform>(spawnPoints);
        }

        int randomIndex = Random.Range(0, availableSpawnPoints.Count);
        Transform selectedSpawn = availableSpawnPoints[randomIndex];
        availableSpawnPoints.RemoveAt(randomIndex);

        return selectedSpawn;
    }

    public void ReturnSpawnPoint(Transform spawnPoint)
    {
        if (!availableSpawnPoints.Contains(spawnPoint))
        {
            availableSpawnPoints.Add(spawnPoint);
        }
    }
}
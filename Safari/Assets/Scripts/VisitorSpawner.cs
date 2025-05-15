using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VisitorSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] visitorPrefabs;
    public Transform spawnPoint;
    public float baseSpawnInterval = 5f;      // Seconds between spawns at game speed = 1
    //public float gameSpeed = 1f;              // Multiplier (1x, 2x, etc.)

    [Header("Tracking")]
    public Queue<GameObject> visitorQueue = new Queue<GameObject>();
    public int maxVisitors = 100;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            // Wait until game is not paused
            while (TimeController.Instance.isPaused)
            {
                yield return null;
            }

            int rating = GameProgressTracker.Instance.currentRating;
            float ratingBoost = 1f + (rating - 1) * 0.3f; // Rating 1 → 1.0x, Rating 5 → 2.2x
            float delay = (baseSpawnInterval / ratingBoost) / (int)TimeController.Instance.currentSpeed;


            yield return new WaitForSeconds(delay);

            if (visitorQueue.Count >= maxVisitors) continue;

            SpawnVisitor();
        }
    }



    private void SpawnVisitor()
    {
        GameObject prefab = visitorPrefabs[Random.Range(0, visitorPrefabs.Length)];

        // Random offset within ±1 on X and Z
        Vector3 offset = new Vector3(
            Random.Range(-1f, 1f),
            0f,
            Random.Range(-1f, 1f)
        );

        Vector3 spawnPos = spawnPoint.position + offset;

        GameObject visitor = Instantiate(prefab, spawnPos, Quaternion.identity);
        //visitor.name = "Visitor_" + Time.time;  // Unique name for tracking
        visitorQueue.Enqueue(visitor);
        VisitorCounter.instance?.AddVisitor();
        Debug.Log($"Visitor spawned. Queue count: {visitorQueue.Count}");

        if (visitorQueue.Count >= 4 && JeepManager.Instance != null)
        {
            Debug.Log("Enough visitors available. Activating a waiting jeep.");
            JeepManager.Instance.ActivateWaitingJeep();
        }
        //Debug.Log("Visitor spawned: " + visitor.name);
    }


    /// <summary>
    /// Called by JeepManager to fill a jeep with up to N visitors.
    /// </summary>
    public List<GameObject> GetVisitors(int count)
    {
        List<GameObject> boarding = new List<GameObject>();

        for (int i = 0; i < count && visitorQueue.Count > 0; i++)
        {
            GameObject v = visitorQueue.Dequeue();
            boarding.Add(v);
            //Debug.Log("Visitor boarded: " + v.name);
            Destroy(v);  // ✅ immediately remove them from scene
        }

        return boarding;
    }

}

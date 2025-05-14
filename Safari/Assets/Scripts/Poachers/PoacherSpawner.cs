using UnityEngine;

public class PoacherSpawner : MonoBehaviour
{
    public GameObject poacherPrefab;
    public Transform spawnPoint;

    public float spawnRangeX = 28f;
    public float spawnRangeZ = 17f;

    public bool randomizeMode = true;
    public float poacherInteractionCooldown = 60f;
    public PoacherBehavior.PoacherMode fixedMode = PoacherBehavior.PoacherMode.Hunt;

    private int lastSpawnedDay = -1;

    private void Awake()
    {
        Debug.Log("[PoacherSpawner] Awake called.");
    }

    private void OnEnable()
    {
        Debug.Log("[PoacherSpawner] OnEnable called. Subscribing to OnHourPassed.");
        TimeController.OnHourPassed += TrySpawnDaily;
    }

    private void OnDisable()
    {
        Debug.Log("[PoacherSpawner] OnDisable called. Unsubscribing from OnHourPassed.");
        TimeController.OnHourPassed -= TrySpawnDaily;
    }

    private void TrySpawnDaily()
    {
        if (!TimeController.Instance.isRunning || TimeController.Instance.isPaused)
        {
            Debug.Log("[PoacherSpawner] Skipping spawn — game is paused or not running.");
            return;
        }

        Debug.Log($"[PoacherSpawner] Time check — Day: {TimeController.Instance.day}, LastSpawnedDay: {lastSpawnedDay}");

        if (TimeController.Instance.day != lastSpawnedDay)
        {
            Debug.Log("[PoacherSpawner] New day detected. Spawning poacher...");
            SpawnPoacher();
            lastSpawnedDay = TimeController.Instance.day;
        }
    }

    private void SpawnPoacher()
    {
        Vector3 offset = new Vector3(
            Random.Range(-spawnRangeX, spawnRangeX),
            0f,
            Random.Range(-spawnRangeZ, spawnRangeZ)
        );

        Vector3 spawnPos = spawnPoint.position + offset;

        Debug.Log($"[PoacherSpawner] Instantiating poacher at {spawnPos}");

        GameObject poacher = Instantiate(poacherPrefab, spawnPos, Quaternion.identity);

        PoacherBehavior behavior = poacher.GetComponent<PoacherBehavior>();
        if (behavior != null)
        {
            behavior.interactionCooldown = poacherInteractionCooldown;
            behavior.currentMode = randomizeMode
                ? (Random.value > 0.5f ? PoacherBehavior.PoacherMode.Hunt : PoacherBehavior.PoacherMode.Capture)
                : fixedMode;

            Debug.Log($"[PoacherSpawner] Poacher mode set to {behavior.currentMode}");
        }
        else
        {
            Debug.LogWarning("[PoacherSpawner] Spawned poacher has no PoacherBehavior component!");
        }
    }
}

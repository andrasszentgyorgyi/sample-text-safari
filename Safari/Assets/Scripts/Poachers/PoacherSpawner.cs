using System.Collections;
using UnityEngine;

public class PoacherSpawner : MonoBehaviour
{
    public GameObject poacherPrefab;
    public Transform spawnPoint;

    public float spawnInterval = 120f; // in seconds
    public float spawnRangeX = 28f;
    public float spawnRangeZ = 17f;

    public bool randomizeMode = true;

    public float poacherInteractionCooldown = 60f;

    public PoacherBehavior.PoacherMode fixedMode = PoacherBehavior.PoacherMode.Hunt;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            SpawnPoacher();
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
        GameObject poacher = Instantiate(poacherPrefab, spawnPos, Quaternion.identity);
        


        // Optional: randomize poacher mode
        PoacherBehavior behavior = poacher.GetComponent<PoacherBehavior>();
        
        if (behavior != null)
        {
            behavior.interactionCooldown = poacherInteractionCooldown;
            behavior.currentMode = randomizeMode
                ? (Random.value > 0.5f ? PoacherBehavior.PoacherMode.Hunt : PoacherBehavior.PoacherMode.Capture)
                : fixedMode;
        }

        Debug.Log($"Poacher spawned at {spawnPos} with mode {behavior.currentMode}");
    }
}

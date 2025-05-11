using UnityEngine;
using System.Collections.Generic;

public class JeepManager : MonoBehaviour
{
    public GameObject jeepPrefab;
    public VisitorSpawner visitorSpawner; // Assign in Inspector


    public void SpawnJeep()
    {
        RoadConnector startingRoad = RoadNetwork.AllRoads.Find(r => r.isStartingRoad);

        if (startingRoad != null)
        {
            Vector3 spawnPos = startingRoad.GetConnectorPosition(RoadConnector.Direction.South);
            GameObject jeep = Instantiate(jeepPrefab, spawnPos, Quaternion.identity);

            JeepMover mover = jeep.GetComponent<JeepMover>();
            mover.visitorSpawner = visitorSpawner; // Assign the visitor spawner
            mover.currentRoad = startingRoad;
            mover.travelDirection = RoadConnector.Direction.North;

                        // Get up to 4 visitors and immediately destroy them (they "board")
            List<GameObject> visitors = visitorSpawner.GetVisitors(4);

            mover.passengerCount = visitors.Count;
        }
        else
        {
            Debug.LogWarning("No starting road found!");
        }
    }
}

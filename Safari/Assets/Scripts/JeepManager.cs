using UnityEngine;

public class JeepManager : MonoBehaviour
{
    public GameObject jeepPrefab;

    public void SpawnJeep()
    {
        RoadConnector startingRoad = RoadNetwork.AllRoads.Find(r => r.isStartingRoad);

        if (startingRoad != null)
        {
            Vector3 spawnPos = startingRoad.GetConnectorPosition(RoadConnector.Direction.North);
            GameObject jeep = Instantiate(jeepPrefab, spawnPos, Quaternion.identity);

            JeepMover mover = jeep.GetComponent<JeepMover>();
            mover.currentRoad = startingRoad;
            mover.travelDirection = RoadConnector.Direction.North;
        }
        else
        {
            Debug.LogWarning("No starting road found!");
        }
    }
}

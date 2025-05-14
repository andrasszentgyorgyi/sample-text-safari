using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem.Utilities;
using Assets.Scripts.Observation_tools;

public class JeepManager : MonoBehaviour
{
    public static JeepManager Instance;

    public GameObject jeepPrefab;
    public VisitorSpawner visitorSpawner; // Assign in Inspector
    public Transform parkingPoint;

    private List<JeepMover> parkedJeeps = new List<JeepMover>();

    void Awake()
    {
        Instance = this;
    }


    public void SpawnJeep()
    {
        BuyableObject buyable = jeepPrefab.GetComponent<BuyableObject>();
        int cost = buyable != null ? buyable.price : 0;

        if (!MoneyManager.Instance.SpendMoney(cost))
        {
            Debug.Log("Nincs elég pénzed a dzsipre!");
            return;
        }

        JeepMover mover;

        if (visitorSpawner.visitorQueue.Count >= 4)
        {
            GameProgressTracker.Instance.currentVisitors += 4;
            // Spawn immediately at start
            RoadConnector start = RoadNetwork.AllRoads.Find(r => r.isStartingRoad);
            if (start == null)
            {
                Debug.LogWarning("No starting road found.");
                return;
            }

            Vector3 spawnPos = start.GetConnectorPosition(RoadConnector.Direction.South);
            GameObject jeep = Instantiate(jeepPrefab, spawnPos, Quaternion.identity);
            ObservationTool ot = jeep.GetComponent<ObservationTool>();
            if (ot != null) ot.Activate();
            mover = jeep.GetComponent<JeepMover>();

            mover.currentRoad = start;
            mover.travelDirection = RoadConnector.Direction.North;
            mover.visitorSpawner = visitorSpawner;
            mover.jeepManager = this;

            List<GameObject> visitors = visitorSpawner.GetVisitors(4);
            mover.passengerCount = visitors.Count;
        }
        else
        {
            // Not enough visitors → spawn at parking and wait
            Vector3 offset = new Vector3(Random.Range(-1.3f, 1.3f), 0f, Random.Range(-1.3f, 1.3f));
            Vector3 spawnPos = parkingPoint.position + offset;
            GameObject jeep = Instantiate(jeepPrefab, spawnPos, Quaternion.identity);
            ObservationTool ot = jeep.GetComponent<ObservationTool>();
            if (ot != null) ot.Activate();
            mover = jeep.GetComponent<JeepMover>();
            mover.visitorSpawner = visitorSpawner;
            mover.jeepManager = this;

            mover.Park(); // puts the jeep into waiting state
            parkedJeeps.Add(mover);
        }
    }

    public void ActivateWaitingJeep()
    {
        if (parkedJeeps.Count == 0)
        {
            Debug.Log("No parked jeeps available.");
            return;
        }

        GameProgressTracker.Instance.currentVisitors += 4;
        JeepMover jeep = parkedJeeps[0];
        parkedJeeps.RemoveAt(0);
        Debug.Log("Activating a parked jeep.");

        RoadConnector start = RoadNetwork.AllRoads.Find(r => r.isStartingRoad);
        if (start == null) return;

        jeep.transform.position = start.GetConnectorPosition(RoadConnector.Direction.South);
        jeep.currentRoad = start;
        jeep.travelDirection = RoadConnector.Direction.North;

        List<GameObject> visitors = visitorSpawner.GetVisitors(4);
        Debug.Log("Passenger count: " + visitors.Count);
        jeep.passengerCount = visitors.Count;
        jeep.Resume();
    }

    public void RegisterParkedJeep(JeepMover jeep)
    {
        if (!parkedJeeps.Contains(jeep))
        {
            parkedJeeps.Add(jeep);
            Debug.Log($"Jeep {jeep.name} registered as parked.");
        }
    }



}

using UnityEngine;
using System.Collections.Generic;


public class JeepMover : MonoBehaviour
{
    public RoadConnector currentRoad;

    //public List<GameObject> passengers = new List<GameObject>();
    public int passengerCount = 0;
    public VisitorSpawner visitorSpawner;
    public JeepManager jeepManager;

    private JeepObservationTool observationTool;



    public RoadConnector.Direction travelDirection;
    public float speed = 3f;

    private bool _isPaused;

    public bool isParked = false;

    public bool isPaused
    {
        get => _isPaused;
        set
        {
            _isPaused = value;

            // Freeze Rigidbody if present
            if (rb != null)
            {
                rb.isKinematic = value;
            }
        }
    }

    private RoadConnector nextRoad;
    private Vector3 targetPos;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        observationTool = GetComponent<JeepObservationTool>();
        if (observationTool != null) observationTool.ResetObservation();
        if (!isParked)
        {
            SetNextRoad();
        }
    }

    void Update()
    {
        if (isPaused || isParked || TimeController.Instance == null || TimeController.Instance.isPaused) return;


        if (nextRoad == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            speed * Time.deltaTime * (int)TimeController.Instance.currentSpeed
        );


        if (Vector3.Distance(transform.position, targetPos) < 0.05f)
        {
            currentRoad = nextRoad;

            // Check if we returned to the starting road and need to reload or park
            if (currentRoad.isStartingRoad && passengerCount == 0)
            {
                if (visitorSpawner.visitorQueue.Count >= 4)
                {
                    // Load new visitors and start next safari
                    List<GameObject> visitors = visitorSpawner.GetVisitors(4);
                    passengerCount = visitors.Count;
                    GameProgressTracker.Instance.currentVisitors += passengerCount;
                    Debug.Log($"{gameObject.name} loaded {passengerCount} new visitors.");
                }
                else
                {
                    // Not enough visitors → go park
                    Debug.Log($"{gameObject.name} returning to parking.");
                    isParked = true;
                    Vector3 offset = new Vector3(Random.Range(-1.3f, 1.3f), 0f, Random.Range(-1.3f, 1.3f));
                    transform.position = jeepManager.parkingPoint.position + offset;

                    jeepManager.RegisterParkedJeep(this);
                    return;
                }
            }


            if (currentRoad.isEndingRoad && passengerCount > 0)
            {
                for (int i = 0; i < passengerCount; i++)
                {
                    Vector3 spawnPos = transform.position + new Vector3(Random.Range(-1f, 1f), 0, Random.Range(0.5f, 1.5f));
                    GameObject visitor = Instantiate(
                        visitorSpawner.visitorPrefabs[Random.Range(0, visitorSpawner.visitorPrefabs.Length)],
                        spawnPos,
                        Quaternion.identity
                    );

                    Destroy(visitor, 2f);
                    VisitorCounter.instance?.RemoveVisitor();

                    //Debug.Log("A visitor has completed the safari");
                }

                MoneyManager.Instance.AddMoney(100);
                GameProgressTracker.Instance.currentMoney += 100;
                GameProgressTracker.Instance.currentVisitors -= 4;
                Debug.Log("+100 pénz a dzsipp indulásáért!");
                if (observationTool != null)
                    {
                        int count = observationTool.GetSeenAnimalCount();
                        int rating = Mathf.Clamp(Mathf.CeilToInt(count / 1f), 1, 5); // example: 1–2 animals = 1 star, 9+ = 5 stars
                        GameProgressTracker.Instance.SetParkRating(rating);
                        Debug.Log($"Jeep safari ended. Saw {count} animals → park rating set to {rating}.");
                        observationTool.ResetObservation();
                    }

                passengerCount = 0;
            }

            SetNextRoad();
        }
    }

    private void SetNextRoad()
    {
        // Try continuing forward
        nextRoad = RoadNetwork.FindNextRoad(currentRoad, travelDirection);

        if (nextRoad == null)
        {
            // If no forward path, flip direction and try again
            travelDirection = RoadNetwork.Opposite(travelDirection);
            nextRoad = RoadNetwork.FindNextRoad(currentRoad, travelDirection);
        }

        if (nextRoad == null)
        {
            // If still no path, flip back to original direction and just continue anyway
            Debug.LogWarning($"{gameObject.name}: Dead end! Turning back forcefully.");
            travelDirection = RoadNetwork.Opposite(travelDirection);
            return;
        }

        // Figure out which connector we just entered
        RoadConnector.Direction entryDir = RoadNetwork.Opposite(travelDirection);

        // Set the new travel direction (whichever connector is not the entry)
        foreach (var conn in nextRoad.connectors)
        {
            if (conn.direction != entryDir)
            {
                travelDirection = conn.direction;
                break;
            }
        }

        targetPos = nextRoad.GetConnectorPosition(travelDirection);
        transform.LookAt(targetPos);
    }




    RoadConnector.Direction ReverseDirection(RoadConnector.Direction dir)
    {
        return dir switch
        {
            RoadConnector.Direction.North => RoadConnector.Direction.South,
            RoadConnector.Direction.South => RoadConnector.Direction.North,
            RoadConnector.Direction.West => RoadConnector.Direction.East,
            RoadConnector.Direction.East => RoadConnector.Direction.West,
            _ => dir
        };
    }

    public void Park()
    {
        isParked = true;
        //GetComponent<Rigidbody>().isKinematic = true;
        Debug.Log("Jeep parked.");
    }

    public void Resume()
    {
        isParked = false;
        //GetComponent<Rigidbody>().isKinematic = false;
        SetNextRoad();
    }
}

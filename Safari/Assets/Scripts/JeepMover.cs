using UnityEngine;

public class JeepMover : MonoBehaviour
{
    public RoadConnector currentRoad;
    public RoadConnector.Direction travelDirection;
    public float speed = 3f;

    private RoadConnector nextRoad;
    private Vector3 targetPos;

    void Start()
    {
        SetNextRoad();
    }

    void Update()
    {
        if (nextRoad == null) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.05f)
        {
            currentRoad = nextRoad;
            SetNextRoad();
        }
    }

    void SetNextRoad()
    {
        nextRoad = RoadNetwork.FindNextRoad(currentRoad, travelDirection);

        if (nextRoad == null)
        {
            // Dead end — turn around
            travelDirection = ReverseDirection(travelDirection);
            nextRoad = RoadNetwork.FindNextRoad(currentRoad, travelDirection);
        }

        if (nextRoad != null)
        {
            // Find which connector is NOT the one we just came through
            foreach (var conn in nextRoad.connectors)
            {
                if (conn.direction != RoadNetwork.Opposite(travelDirection))
                {
                    travelDirection = conn.direction;
                    break;
                }
            }

            targetPos = nextRoad.GetConnectorPosition(travelDirection);
            transform.LookAt(targetPos);
        }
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
}

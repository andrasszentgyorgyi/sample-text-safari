using UnityEngine;

public class RoadConnector : MonoBehaviour
{
    public enum Direction { North, South, West, East }

    [System.Serializable]
    public struct Connector
    {
        public Direction direction;
        public Transform connectionPoint;
    }

    public Connector[] connectors;
    public RoadConnector next;
    public RoadConnector previous;

    public bool isStartingRoad = false;

    public bool isEndingRoad = false;
    

    private void OnEnable()
    {
        RoadNetwork.RegisterRoad(this);
    }

    private void OnDisable()
    {
        RoadNetwork.UnregisterRoad(this);
    }

    public Vector3 GetWorldDirection(Direction dir)
    {
        switch (dir)
        {
            case Direction.North: return transform.forward;
            case Direction.South: return -transform.forward;
            case Direction.West: return -transform.right;
            case Direction.East: return transform.right;
            default: return Vector3.zero;
        }
    }

    public Vector3 GetConnectorPosition(Direction dir)
    {
        foreach (var c in connectors)
            if (c.direction == dir)
                return c.connectionPoint.position;

        return transform.position;
    }

    public void AutoConnect()
    {
        foreach (var myConn in connectors)
        {
            Vector3 myWorldPos = myConn.connectionPoint.position;
            Vector3 myOutDir = GetWorldDirection(myConn.direction);

            foreach (var otherRoad in RoadNetwork.AllRoads)
            {
                if (otherRoad == this) continue;

                foreach (var theirConn in otherRoad.connectors)
                {
                    Vector3 theirWorldPos = theirConn.connectionPoint.position;
                    Vector3 theirInDir = otherRoad.GetWorldDirection(theirConn.direction);

                    bool closeEnough = Vector3.Distance(myWorldPos, theirWorldPos) < 0.2f;
                    bool facingEachOther = Vector3.Dot(myOutDir, -theirInDir) > 0.9f;

                    if (closeEnough && facingEachOther)
                    {
                        // Link both ways
                        if (myConn.direction == RoadConnector.Direction.North)
                            this.next = otherRoad;
                        else if (myConn.direction == RoadConnector.Direction.South)
                            this.previous = otherRoad;

                        if (theirConn.direction == RoadConnector.Direction.North)
                            otherRoad.next = this;
                        else if (theirConn.direction == RoadConnector.Direction.South)
                            otherRoad.previous = this;
                    }
                }
            }
        }
    }

}

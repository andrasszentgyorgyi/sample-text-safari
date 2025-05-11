using System.Collections.Generic;
using UnityEngine;

public static class RoadNetwork
{
    public static List<RoadConnector> AllRoads = new();

    public static void RegisterRoad(RoadConnector road) => AllRoads.Add(road);
    public static void UnregisterRoad(RoadConnector road) => AllRoads.Remove(road);

    public static RoadConnector FindNextRoad(RoadConnector from, RoadConnector.Direction exitDir)
    {
        Vector3 exitPos = from.GetConnectorPosition(exitDir);

        // We search for a neighboring road whose connector:
        // - Is positioned at the same point (within tolerance)
        // - Has a connector labeled with the OPPOSITE  direction
        foreach (var road in AllRoads)
        {
            if (road == from) continue;

            foreach (var conn in road.connectors)
            {
                Vector3 theirPos = road.GetConnectorPosition(conn.direction);
                float distance = Vector3.Distance(exitPos, theirPos);

                if (distance < 0.5f && conn.direction == Opposite(exitDir))
                {
                    //Debug.Log($"Connected {from.name} (exit {exitDir}) to {road.name} (entry {conn.direction})");
                    return road;
                }
            }
        }

        //Debug.Log($"No road found from {from.name} exiting {exitDir}");
        return null;
    }

    public static RoadConnector.Direction Opposite(RoadConnector.Direction dir)
    {
        return dir switch
        {
            RoadConnector.Direction.North => RoadConnector.Direction.South,
            RoadConnector.Direction.South => RoadConnector.Direction.North,
            RoadConnector.Direction.East  => RoadConnector.Direction.West,
            RoadConnector.Direction.West  => RoadConnector.Direction.East,
            _ => dir
        };
    }

}

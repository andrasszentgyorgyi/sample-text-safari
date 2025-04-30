using System.Collections.Generic;
using UnityEngine;

public static class RoadNetwork
{
    public static List<RoadConnector> AllRoads = new();

    public static void RegisterRoad(RoadConnector road) => AllRoads.Add(road);
    public static void UnregisterRoad(RoadConnector road) => AllRoads.Remove(road);

    public static RoadConnector FindNextRoad(RoadConnector from, RoadConnector.Direction exitDir)
    {
        Vector3 exitPos = from.GetConnectorWorldPosition(exitDir);
        Vector3 expectedDir = from.GetWorldDirection(exitDir);

        foreach (var road in AllRoads)
        {
            if (road == from) continue;

            foreach (var conn in road.connectors)
            {
                if (Vector3.Distance(road.GetConnectorWorldPosition(conn.direction), exitPos) < 0.5f &&
                    Vector3.Dot(road.GetWorldDirection(conn.direction), -expectedDir) > 0.9f)
                {
                    return road;
                }
            }
        }

        return null;
    }
}


using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RoadNetworkTests
{
    private class MockRoadConnector
    {
        public enum Direction { North, South, East, West }

        public string name;
        public Vector3 position;
        public List<(Direction direction, Vector3 position)> connectors = new();

        public MockRoadConnector(string name)
        {
            this.name = name;
        }

        public void AddConnector(Direction dir, Vector3 pos)
        {
            connectors.Add((dir, pos));
        }

        public Vector3 GetConnectorPosition(Direction dir)
        {
            foreach (var conn in connectors)
                if (conn.direction == dir)
                    return conn.position;
            return Vector3.zero;
        }
    }

    private class TestableRoadNetwork
    {
        public List<MockRoadConnector> AllRoads = new();

        public void Register(MockRoadConnector r) => AllRoads.Add(r);
        public void Unregister(MockRoadConnector r) => AllRoads.Remove(r);

        public MockRoadConnector.Direction Opposite(MockRoadConnector.Direction dir)
        {
            return dir switch
            {
                MockRoadConnector.Direction.North => MockRoadConnector.Direction.South,
                MockRoadConnector.Direction.South => MockRoadConnector.Direction.North,
                MockRoadConnector.Direction.East  => MockRoadConnector.Direction.West,
                MockRoadConnector.Direction.West  => MockRoadConnector.Direction.East,
                _ => dir
            };
        }
    }

    [Test]
    public void RegisterAndUnregisterRoad_WorksCorrectly()
    {
        var rn = new TestableRoadNetwork();
        var r1 = new MockRoadConnector("R1");
        rn.Register(r1);
        Assert.Contains(r1, rn.AllRoads);
        rn.Unregister(r1);
        Assert.IsFalse(rn.AllRoads.Contains(r1));
    }

    [Test]
    public void OppositeDirection_ReturnsCorrectResult()
    {
        var rn = new TestableRoadNetwork();
        Assert.AreEqual(MockRoadConnector.Direction.South, rn.Opposite(MockRoadConnector.Direction.North));
        Assert.AreEqual(MockRoadConnector.Direction.North, rn.Opposite(MockRoadConnector.Direction.South));
        Assert.AreEqual(MockRoadConnector.Direction.West, rn.Opposite(MockRoadConnector.Direction.East));
        Assert.AreEqual(MockRoadConnector.Direction.East, rn.Opposite(MockRoadConnector.Direction.West));
    }
}

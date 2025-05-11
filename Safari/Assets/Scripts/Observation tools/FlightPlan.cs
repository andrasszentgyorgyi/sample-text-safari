using UnityEngine;
using System.Collections;
using NUnit.Framework;
using System.Collections.Generic;

namespace Assets.Scripts.Observation_tools
{
	public class FlightPlan
	{
		private LinkedList<Vector3> waypoints = new LinkedList<Vector3>();
		private LinkedListNode<Vector3> current;

		public void AddPoint(Vector3 point)
		{
			waypoints.AddLast(point);
		}

		public void RemoveLast()
		{
			waypoints.RemoveLast();
		}

		public Vector3 GetNext() { 
			if(current == null || current.Next == null)
			{
				current = waypoints.First;
				return current.Value;
			}
			current = current.Next;
			return current.Previous.Value;
		}

		
	}
}
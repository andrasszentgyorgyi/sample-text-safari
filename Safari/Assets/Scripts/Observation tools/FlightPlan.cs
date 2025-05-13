using UnityEngine;
using System.Collections;
using NUnit.Framework;
using System.Collections.Generic;

namespace Assets.Scripts.Observation_tools
{
	public class FlightPlan
	{
		private LinkedList<Vector3> waypoints = new LinkedList<Vector3>();
		private LinkedListNode<Vector3> current = null;
		private bool repeating = false;

		public void AddPoint(Vector3 point)
		{
			waypoints.AddLast(point);
			if(current == null)
			{
				current = waypoints.First;
			}
		}

		public void RemoveLast()
		{
			waypoints.RemoveLast();
		}

		public bool HasNext()
		{
			return current != null;
		}

		public Vector3 GetNext() {
			var prev = current;

			if(prev == null || prev.Next == null)
			{
				if (repeating)
				{
					current = waypoints.First;
				}
				else current = null;
			}
			else
			{
				current = prev.Next;
			}
			return prev.Value;
		}

		public void SetRepeating(bool repeating) {
			this.repeating = repeating;
		}

		
	}
}
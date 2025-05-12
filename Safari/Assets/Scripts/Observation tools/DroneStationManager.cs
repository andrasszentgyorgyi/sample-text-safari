using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace Assets.Scripts.Observation_tools
{
	public class DroneStationManager : MonoBehaviour
	{
		public static DroneStationManager manager;
		private List<DroneStation> stations;
		private Queue<Drone> waiting;
		private int droneCount;

		void Awake()
        {
            stations = new List<DroneStation>();
			droneCount = 0;
			waiting = new Queue<Drone>();
			manager = this;
        }

        private void Update()
        {
			if (waiting.Count > 0)
			{
				DroneStation available = GetFreeStation();
				if (available != null) { 
					Drone drone = waiting.Dequeue();
					available.Reserve(drone.gameObject);
					drone.AssignStation(available);
				}

			}
        }

        public int GetDroneCount()
		{
			return droneCount;
		}

		public int GetStationCount()
		{
			return stations.Count;
		}

		public void AddDrone()
		{
			droneCount++;
		}

		public void AddDroneStation(DroneStation droneStation)
		{
			stations.Add(droneStation);
		}

		public void RequestStation(Drone drone)
		{
			if (waiting.Contains(drone)) return;
			waiting.Enqueue(drone);
		}

		DroneStation GetFreeStation()
		{
			foreach(var station in stations)
			{
				if (!station.IsReserved())
				{
					return station;
				}
			}
			return null;
		}

		





    }
}
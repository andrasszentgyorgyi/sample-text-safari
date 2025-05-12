using UnityEngine;
using System.Collections;

namespace Assets.Scripts.Observation_tools
{
	public class DroneStation : MonoBehaviour
	{
		private bool active = false;
		private bool reserved = false;
		private GameObject occupant;
		
		public void Activate()
		{
			active = true;
			DroneStationManager.manager.AddDroneStation(this);

		}


        private void OnTriggerEnter(Collider collider)
        {
			if (active &&  collider.gameObject == occupant)
			{
				
                Drone drone = collider.gameObject.GetComponent<Drone>();
				if(drone != null)
				{
					drone.StartCharging();
				}
            }
			
        }

        private void OnTriggerExit(Collider collider)
        {
            if(active && collider.gameObject == occupant)
			{
				occupant = null;
				reserved = false;
			}
        }

		public bool Reserve(GameObject drone)
		{
			if (active && !reserved)
			{
				reserved = true;
				occupant = drone;
				return true;
			}
			return false;
		}

		public bool IsReserved()
		{
			return reserved;
		}
    }
}
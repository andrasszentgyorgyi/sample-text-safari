using UnityEngine;
using System.Collections;

namespace Assets.Scripts.Observation_tools
{
	public class Drone : MonoBehaviour
	{
		DroneStation assignedStation;
		FlightPlan flightPlan;
		private int hoursSinceCharge;
		private int hoursWhileCharging;
		private bool charging;
		private bool active;
		private static int maxActiveHours = 10;
		private static int chargingHours = 5;

		// Use this for initialization
		void Start()
		{
			flightPlan = GetComponent<FlightDirector>().GetFlightPlan();
			hoursSinceCharge = 0;
			charging = false;
			active = true;
			DroneStationManager.manager.AddDrone();
            TimeController.OnHourPassed += HourPassed;

		}

        

        // Update is called once per frame
        void Update()
		{
			if(active && hoursSinceCharge > maxActiveHours)
			{
				gameObject.GetComponent<FlightDirector>().SetFlightPlan(null);
				active = false;
				DroneStationManager.manager.RequestStation(this);
				gameObject.GetComponent<ObservationTool>().SetActive(false);
			}
			if(!active && hoursWhileCharging > chargingHours)
			{
				StopCharging();
			}
		}

		public void AssignStation(DroneStation assignedStation)
		{
			this.assignedStation = assignedStation;
			gameObject.GetComponent<FlightDirector>().SetFlightPlan(GetLandingPlan());
		}

		FlightPlan GetLandingPlan()
		{
			FlightPlan plan = new FlightPlan();
			plan.SetRepeating(false);
			Bounds stationBounds = assignedStation.gameObject.GetComponent<BoxCollider>().bounds;
			Vector3 landingPos = new Vector3(stationBounds.center.x, stationBounds.max.y + 0.1f, stationBounds.center.z);
			Vector3 hoverPos = new Vector3(landingPos.x, gameObject.transform.position.y , landingPos.z);
			plan.AddPoint(hoverPos);
			plan.AddPoint(landingPos);
			return plan;
		}

		

		public void StartCharging()
		{
			Debug.Log("Charge started");
			hoursWhileCharging = 0;
			charging = true;
			
		}

		private void StopCharging()
		{
			
			hoursSinceCharge = 0;
			hoursWhileCharging = 0;
			charging = false;
			gameObject.GetComponent<FlightDirector>().MoveTo(new Vector3(transform.position.x, 10, transform.position.z));
            gameObject.GetComponent<FlightDirector>().SetFlightPlan(flightPlan);
            gameObject.GetComponent<ObservationTool>().SetActive(true);
            active = true;
        }

		private void HourPassed()
		{
			if(!charging) hoursSinceCharge++;
			if (charging) hoursWhileCharging++;
        }

	}
}
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine.EventSystems;

namespace Assets.Scripts.Observation_tools
{
	public class FlightPlanner : MonoBehaviour
	{
		[SerializeField] GameObject marker;
		[SerializeField] GameObject gameUIPanel;
		[SerializeField] GameObject flightPlannerUI;
		[SerializeField] GameObject markerNumbers;
		

		static int maxPoints = 6;
		private int numPlacedPoints;
		private FlightPlan currentPlan;
		private LinkedList<GameObject> markers;
		GameObject toPlace;


		public bool active = false;

		public void InitWithObject(GameObject toPlace)
		{
			Activate();
			this.toPlace = toPlace;


		}

		public void Activate()
		{
			gameUIPanel.SetActive(false);
			numPlacedPoints = 0;
			UpdatePointDisplay();
			currentPlan = new FlightPlan();
			currentPlan.SetRepeating(true);
			markers = new LinkedList<GameObject>();
			markers.AddLast(Instantiate(marker));
			flightPlannerUI.SetActive(true);

			
			active = true;

		}

		private void Deactivate()
		{
			active = false;
            DestroyMarkers();
            flightPlannerUI.SetActive(false);
			gameUIPanel.SetActive(true);
			
            
        }



		private void UpdatePointDisplay()
		{
			
			TMP_Text tmp = markerNumbers.GetComponent<TMP_Text>();
			tmp.text = numPlacedPoints.ToString()+"/"+maxPoints.ToString();
		}

		private void DestroyMarkers()
		{
			while(markers.Count > 0)
			{
				GameObject lastMarker = markers.Last.Value;
				Destroy(lastMarker);
				markers.RemoveLast();
			}
		}

		public void Confirm()
		{
			
			if (active && toPlace != null && numPlacedPoints >= 2)
			{
				GameObject placed = Instantiate(toPlace, markers.First.Value.transform.position, Quaternion.identity);
				ObservationTool fot = placed.GetComponent<ObservationTool>();
				if(fot != null)
				{
					fot.Activate();
					
				}
				FlightDirector fd = placed.GetComponent<FlightDirector>();
				if(fd != null)
				{
					
					fd.SetFlightPlan(currentPlan);
				}
				
			}
			Deactivate();

		}

		public void Update()
		{
			if (!active) return;

			if (Input.GetKeyDown(KeyCode.X)) {
				if (numPlacedPoints > 0 && numPlacedPoints < maxPoints) {
					currentPlan.RemoveLast();
                    GameObject lastMarker = markers.Last.Previous.Value;
                    Destroy(lastMarker);
                    markers.Remove(markers.Last.Previous);
					numPlacedPoints--;
                }
				else if(numPlacedPoints == maxPoints)
				{
                    currentPlan.RemoveLast();
                    GameObject lastMarker = markers.Last.Value;
                    Destroy(lastMarker);
                    markers.Remove(markers.Last);
                    numPlacedPoints--;

                    markers.AddLast(Instantiate(marker));
                    
                }
				else
				{
					Deactivate();
				}
			}
			if (!EventSystem.current.IsPointerOverGameObject() && Input.GetMouseButtonDown(0) && numPlacedPoints<=maxPoints)
			{
				GameObject lastMarker = markers.Last.Value;
				MarkerDrag markerDrag = lastMarker.GetComponent<MarkerDrag>();
				Destroy(markerDrag);
				currentPlan.AddPoint(lastMarker.transform.position);
				numPlacedPoints++;
				if (numPlacedPoints < maxPoints) {
                    markers.AddLast(Instantiate(marker));
                    
                }

			}

			UpdatePointDisplay();

		}

		
	}
}
using UnityEngine;
using System.Collections;

namespace Assets.Scripts.Observation_tools
{
	public class DronePurchaseUnhide : MonoBehaviour
	{
		[SerializeField] GameObject DronePurchasePanel;

        private void OnEnable()
        {
            if (DroneStationManager.manager.GetStationCount() * 2 > DroneStationManager.manager.GetDroneCount())
            {
                DronePurchasePanel.SetActive(true);
            }
            else
            {
                DronePurchasePanel.SetActive(false);
            }
            
        }
    }
}
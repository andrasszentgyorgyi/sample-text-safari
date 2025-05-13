using UnityEngine;
using System.Collections;

namespace Assets.Scripts.Observation_tools
{
	public class PlaceableDroneStation : PlaceableObject
	{

        protected override void OnPlace()
        {
            gameObject.gameObject.GetComponent<DroneStation>().Activate();
        }
    }
}
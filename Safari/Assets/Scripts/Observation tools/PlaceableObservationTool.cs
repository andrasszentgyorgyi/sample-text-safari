using UnityEngine;
using System.Collections;

namespace Assets.Scripts.Observation_tools
{
	public class PlaceableObservationTool : PlaceableObject
	{

        protected override void OnPlace()
        {
            ObservationTool observationTool= gameObject.GetComponent<ObservationTool>();
            observationTool.Activate();
            
        }
    }
}
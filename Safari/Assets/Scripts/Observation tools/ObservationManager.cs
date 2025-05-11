using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Assets.Scripts.Observation_tools
{
	public class ObservationManager : MonoBehaviour 
	{
		private List<GameObject> knownPoachers;
		private List<GameObject> rangers;
		public static ObservationManager manager;

        public void Awake()
        {
            knownPoachers = new List<GameObject>();
			rangers = new List<GameObject>();
			manager = this;
        }

        

        public void PoacherDetected(GameObject poacher)
		{
			if(knownPoachers.Contains(poacher)) return;
			knownPoachers.Add(poacher);
			Debug.Log("Poacher registered");
		}

		public void AddRanger(GameObject ranger)
		{
			if(rangers.Contains(ranger)) return;
			rangers.Add(ranger);

		}

	}
}
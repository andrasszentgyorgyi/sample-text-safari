using UnityEngine;
using System.Collections;

namespace Assets.Scripts.Observation_tools
{
	public class MarkerDrag : MonoBehaviour
	{

		// Use this for initialization
		void Start()
		{

		}

        // Update is called once per frame
        private void Update()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Vector3 hoverPoint = hit.point;
                hoverPoint.y = 10;
                gameObject.transform.position = hoverPoint;
            }
        }
    }
}
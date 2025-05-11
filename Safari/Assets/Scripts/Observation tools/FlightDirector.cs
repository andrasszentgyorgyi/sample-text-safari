using UnityEngine;
using System.Collections;

namespace Assets.Scripts.Observation_tools
{
	public class FlightDirector : MonoBehaviour
	{

        // Target position to move to
        public Vector3 targetPosition;

        // Movement speed in units per second
        public float speed = 5f;

        // How close we need to get to target before stopping
        public float stoppingDistance = 0.1f;

        // Whether the object is currently moving
        public bool isMoving = false;

        // Optional event for when we reach the target
        public delegate void TargetReachedAction();
        public event TargetReachedAction OnTargetReached;

        private FlightPlan flightPlan;

        void Update()
        {
            if (isMoving)
            {
                // Calculate distance to target
                float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

                // Check if we've reached the target
                if (distanceToTarget <= stoppingDistance)
                {
                    // We've arrived - stop moving
                    isMoving = false;

                    // Trigger the arrival event if anything is listening
                    if (OnTargetReached != null)
                    {
                        OnTargetReached();
                    }

                    return;
                }

                // Calculate direction to move
                Vector3 direction = (targetPosition - transform.position).normalized;

                // Move towards the target
                transform.position += direction * speed * Time.deltaTime;

                // Optional: rotate to face movement direction
                if (direction != Vector3.zero)
                {
                    transform.rotation = Quaternion.LookRotation(direction);
                }
            }
            else if(flightPlan != null) 
            {
                MoveTo(flightPlan.GetNext());
            }
        }

        // Public method to start moving to a position
        public void MoveTo(Vector3 position)
        {
            targetPosition = position;
            isMoving = true;
        }

        // Stop moving immediately
        public void StopMoving()
        {
            isMoving = false;
        }

        public void SetFlightPlan(FlightPlan flightPlan)
        {
            this.flightPlan = flightPlan;
        }
    }
}
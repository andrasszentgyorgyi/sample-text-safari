using UnityEngine;
using System.Collections;

namespace Assets.Scripts.Observation_tools
{
	public class FlightDirector : MonoBehaviour
	{

        // Target position to move to
        public Vector3 targetPosition;

        // Movement speed in units per second
        [SerializeField]public float speed = 5f;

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
            if (isMoving && !TimeController.Instance.isPaused)
            {
                // Calculate distance to target
                float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

                // Check if we've reached the target
                if (distanceToTarget <= stoppingDistance)
                {
                    // We've arrived - stop moving
                    isMoving = false;
                    OnTargetReached?.Invoke();
                    

                    return;
                }

                // Calculate direction to move
                Vector3 direction = (targetPosition - transform.position).normalized;

                // Move towards the target
                transform.position += direction * speed * Time.deltaTime * (int)TimeController.Instance.currentSpeed;

                // Optional: rotate to face movement direction
                if (direction != Vector3.zero)
                {
                    Vector3 horizontalDirection = new Vector3(direction.x, 0, direction.z);
                    transform.rotation = Quaternion.LookRotation(horizontalDirection);
                }
            }
            else if(flightPlan != null && !TimeController.Instance.isPaused) 
            {
                if (flightPlan.HasNext())
                {
                    MoveTo(flightPlan.GetNext());
                }
                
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
        public FlightPlan GetFlightPlan() {
            return flightPlan; 
        }
    }
}
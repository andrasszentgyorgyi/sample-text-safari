using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;
using UnityEditor.Tilemaps;
using Assets.Scripts.Observation_tools;

namespace Assets.Scripts.Rangers
{
	public class Ranger : MonoBehaviour
	{
		private Vector3 spawnLoc = new Vector3(0, 0, -27); 
		private enum Mode { Roam, Kill}
		private Mode mode;
        private RangerManager.Target target;
        [SerializeField] float killRange = 5f;

        // Target position to move to
        public Vector3 targetPosition;

        // Movement speed in units per second
        [SerializeField] public float speed = 5f;

        // How close we need to get to target before stopping
        public float stoppingDistance = 0.1f;

        // Whether the object is currently moving
        public bool isMoving = false;

        // Use this for initialization
        void Start()
		{
			gameObject.transform.position = spawnLoc;
			mode = Mode.Roam;
            ObservationTool ot = gameObject.GetComponent<ObservationTool>();
            if (ot != null) ot.Activate();
		}

		// Update is called once per frame
		void Update()
		{
            if (!isMoving && mode == Mode.Roam)
            {
                float roamX = Random.Range(-29f, 29f);
                float roamZ = Random.Range(-29f, 29f);
                MoveTo(new Vector3(roamX, 0f, roamZ));
            }
            if(isMoving && mode == Mode.Kill)
            {
                targetPosition = target.target.transform.position;
            }
            

            if (isMoving && mode == Mode.Kill && Vector3.Distance(gameObject.transform.position, target.target.gameObject.transform.position) <= killRange)
            {
                isMoving = false;
                GameObject.Destroy(target.target);
                MoneyManager.Instance.AddMoney(target.bounty);
                mode = Mode.Roam;
                speed = speed / 2;
                //Debug.Log("Target eliminated");
            }

            if (isMoving && !TimeController.Instance.isPaused)
            {
                // Calculate distance to target
                float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

                // Check if we've reached the target
                if (distanceToTarget <= stoppingDistance)
                {
                    // We've arrived - stop moving
                    isMoving = false;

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

        }

        private void MoveTo(Vector3 targetPosition) {
            this.targetPosition = targetPosition;
            isMoving = true;
        }

		public void Kill(RangerManager.Target target)
		{
			this.target = target;
			mode = Mode.Kill;
            MoveTo(target.target.gameObject.transform.position);
            speed = speed * 2;
		}

        public bool IsHunting()
        {
            return mode == Mode.Kill;
        }

        public RangerManager.Target GetTarget()
        {
            return this.target;
        }
	}
}
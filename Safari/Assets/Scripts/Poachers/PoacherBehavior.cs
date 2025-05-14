using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoacherBehavior : MonoBehaviour
{
    public enum PoacherMode { Hunt, Capture }
    public PoacherMode currentMode = PoacherMode.Hunt;

    [Header("Detection & Behavior")]
    public float animalDetectionRadius = 10f;
    public float killRange = 2f;
    public float moveSpeed = 1.5f;

    private Vector3 roamTarget;
    private float nextRoamTime = 0f;
    public float roamCooldown = 5f; // how often to pick a new roam point

    [Header("Cooldown")]
    public float interactionCooldown = 5f;
    private float nextInteractionTime = 0f;



    //[Header("Capture Settings")]
    //public Transform captureZone; // Assign in Inspector

    private GameObject capturedAnimal;
    private Vector3 escapeTarget;


    [Header("Debug")]
    public bool isVisibleToPlayer = false;

    void Update()
    {


        if (currentMode == PoacherMode.Hunt)
        {
            if (HasValidAnimalTarget())
            {
                HuntNearestAnimal();
            }
            else
            {
                Roam();
            }
        }
        else if (currentMode == PoacherMode.Capture)
        {
            if (capturedAnimal != null || HasValidAnimalTarget())
            {
                CaptureNearestAnimal();
            }
            else
            {
                Roam();
            }
        }

        UpdateVisibility();
    }


    private void Roam()
    {
        if (Time.time >= nextRoamTime)
        {
            float roamX = Random.Range(-29f, 29f);
            float roamZ = Random.Range(-29f, 29f);
            roamTarget = new Vector3(roamX, 0f, roamZ);
            nextRoamTime = Time.time + roamCooldown;
        }

        MoveToward(roamTarget);
    }

    private bool HasValidAnimalTarget()
    {
        return FindClosestAnimal() != null;
    }



    private Vector3 GetRandomEscapePoint()
    {
        float side = Random.value < 0.5f ? -29.5f : 29.5f; // left or right side
        float z = Random.Range(-29.5f, 29.5f);
        return new Vector3(side, 0f, z);
    }

    // Hunt mode: destroy nearest animal in range
    void HuntNearestAnimal()
    {

        GameObject target = FindClosestAnimal();

        if (target == null) return;

        MoveToward(target.transform.position);

        if (Time.time >= nextInteractionTime && Vector3.Distance(transform.position, target.transform.position) <= killRange)
        {
            Debug.Log("Poacher hunted an animal.");
            Destroy(target);
            nextInteractionTime = Time.time + interactionCooldown;
            
            var animal = target.GetComponent<AnimalTypeComponent>();
            if (animal != null)
            {
                if (animal.type == AnimalType.Herbivore)
                    GameProgressTracker.Instance.currentHerbivores--;
                else if (animal.type == AnimalType.Carnivore)
                    GameProgressTracker.Instance.currentCarnivores--;
            }
            GameProgressTracker.Instance.currentAnimals--;
        }
    }

    // Capture mode: carry animal to zone
    void CaptureNearestAnimal()
    {

        if (capturedAnimal == null)
        {
            GameObject target = FindClosestAnimal();
            if (target == null) return;

            MoveToward(target.transform.position);

            if (Time.time >= nextInteractionTime && Vector3.Distance(transform.position, target.transform.position) <= killRange)
            {
                capturedAnimal = target;
                capturedAnimal.transform.SetParent(this.transform);
                capturedAnimal.GetComponent<AnimalBehavior>().enabled = false;
                capturedAnimal.transform.localPosition = new Vector3(0, 0, 1f);
                escapeTarget = GetRandomEscapePoint();
                Debug.Log("Poacher captured an animal.");
                nextInteractionTime = Time.time + interactionCooldown;

                var animal = target.GetComponent<AnimalTypeComponent>();
                if (animal != null)
                {
                    if (animal.type == AnimalType.Herbivore)
                        GameProgressTracker.Instance.currentHerbivores--;
                    else if (animal.type == AnimalType.Carnivore)
                        GameProgressTracker.Instance.currentCarnivores--;
                }
                GameProgressTracker.Instance.currentAnimals--;
            }
        }
        else
        {
            MoveToward(escapeTarget);

            if (Vector3.Distance(transform.position, escapeTarget) <= 1.5f)
            {
                Debug.Log("Poacher delivered captured animal.");
                Destroy(capturedAnimal);
                capturedAnimal = null;
                nextInteractionTime = Time.time + interactionCooldown;
            }
        }
    }

    // Movement helper
    void MoveToward(Vector3 targetPos)
    {
        Vector3 direction = (targetPos - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
        transform.LookAt(new Vector3(targetPos.x, transform.position.y, targetPos.z));
    }

    // Finds closest animal within detection range
    GameObject FindClosestAnimal()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, animalDetectionRadius);
        float closestDistance = float.MaxValue;
        GameObject closest = null;

        foreach (var hit in hits)
        {
            if (hit.CompareTag("herbivore") || hit.CompareTag("Carnivore"))
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < closestDistance)
                {
                    closest = hit.gameObject;
                    closestDistance = dist;
                }
            }
        }

        return closest;
    }

    // Stealth: visible if within 8 units of any jeep
    void UpdateVisibility()
    {
        GameObject[] jeeps = GameObject.FindGameObjectsWithTag("Jeep");
        bool visible = false;

        foreach (var jeep in jeeps)
        {
            float dist = Vector3.Distance(transform.position, jeep.transform.position);
            if (dist <= 8f)
            {
                visible = true;
                break;
            }
        }

        if (visible != isVisibleToPlayer)
        {
            SetVisibility(visible);
        }
    }

    void SetVisibility(bool visible)
    {
        isVisibleToPlayer = visible;
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            r.enabled = visible;
        }
    }
}

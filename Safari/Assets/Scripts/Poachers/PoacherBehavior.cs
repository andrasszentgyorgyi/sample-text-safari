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
    public float moveSpeed = 3f;

    [Header("Capture Settings")]
    public Transform captureZone; // Assign in Inspector
    private GameObject capturedAnimal;

    [Header("Debug")]
    public bool isVisibleToPlayer = false;

    void Update()
    {
        if (currentMode == PoacherMode.Hunt)
        {
            HuntNearestAnimal();
        }
        else if (currentMode == PoacherMode.Capture)
        {
            CaptureNearestAnimal();
        }

        UpdateVisibility(); // Stealth logic
    }

    // Hunt mode: destroy nearest animal in range
    void HuntNearestAnimal()
    {
        GameObject target = FindClosestAnimal();

        if (target == null) return;

        MoveToward(target.transform.position);

        if (Vector3.Distance(transform.position, target.transform.position) <= killRange)
        {
            Debug.Log("Poacher hunted an animal.");
            Destroy(target);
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

            if (Vector3.Distance(transform.position, target.transform.position) <= killRange)
            {
                capturedAnimal = target;
                capturedAnimal.transform.SetParent(this.transform);
                capturedAnimal.GetComponent<AnimalBehavior>().enabled = false;
                capturedAnimal.transform.localPosition = new Vector3(0, 0, 1f);
                Debug.Log("Poacher captured an animal.");
            }
        }
        else
        {
            MoveToward(captureZone.position);

            if (Vector3.Distance(transform.position, captureZone.position) <= 1.5f)
            {
                Debug.Log("Poacher delivered captured animal.");
                Destroy(capturedAnimal);
                capturedAnimal = null;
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

using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts.Observation_tools;

public class JeepObservationTool : ObservationTool
{
    private HashSet<GameObject> seenAnimals = new HashSet<GameObject>();
    private JeepMover jeep;

    protected override void Awake()
    {
        base.Awake();
        jeep = GetComponent<JeepMover>();
        HideRadious(); // Hide the radius by default
        //ShowRadious(); -- Uncomment if you want to show the radius in the editor
        Debug.Log("[JeepObservationTool] Awake called. Jeep assigned: " + (jeep != null));
    }

    protected override void OnTriggerEnter(Collider collider)
    {
        base.OnTriggerEnter(collider); // keep poacher logic

        if (!collider.CompareTag("herbivore") && !collider.CompareTag("carnivore")) return;
        if (!jeep || jeep.isParked || !TimeController.Instance.isRunning) return;

        if (!seenAnimals.Contains(collider.gameObject))
        {
            Debug.Log($"[JeepObservationTool] Animal spotted: {collider.gameObject.name}");
        }

        seenAnimals.Add(collider.gameObject);
    }

    public int GetSeenAnimalCount()
    {
        Debug.Log($"[JeepObservationTool] Returning {seenAnimals.Count} seen animals.");
        return seenAnimals.Count;
    }

    public void ResetObservation()
    {
        Debug.Log("[JeepObservationTool] Resetting observed animals.");
        seenAnimals.Clear();
    }
}

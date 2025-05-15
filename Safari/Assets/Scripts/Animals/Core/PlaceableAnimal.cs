using UnityEngine;

[RequireComponent(typeof(AnimalBehavior))]
public class PlaceableAnimal : PlaceableWithTag
{
    AnimalBehavior ab;
    private void Awake()
    {
        ab = GetComponent<AnimalBehavior>();
        ab.enabled = false;
    }

    protected override void OnPlace()
    {
        ab.enabled = true;
    }
}

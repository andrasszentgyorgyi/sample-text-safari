using UnityEngine;

public class PlaceableWithTag : PlaceableObject
{
    private string t;
    private AnimalBehavior ab;

    private void Awake()
    {
        t = gameObject.tag;
        gameObject.tag = "unplaced";
        ab = GetComponent<AnimalBehavior>();
        if (ab != null)
        {
            ab.enabled = false;
        }
    }

    protected override void OnPlace()
    {
        gameObject.tag = t;
        if (ab != null)
        {
            ab.enabled = true;
        }
    }
}

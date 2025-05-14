using UnityEngine;

public class PlaceableWithTag : PlaceableObject
{
    private string t;
    private void Awake()
    {
        t = gameObject.tag;
        gameObject.tag = "unplaced";
    }

    protected override void OnPlace()
    {
        gameObject.tag = t;
    }
}

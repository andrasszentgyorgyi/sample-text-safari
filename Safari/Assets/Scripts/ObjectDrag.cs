using UnityEngine;

public class ObjectDrag : MonoBehaviour
{
    private Vector3 offset;
    //private float currentRotation = 0f;

    private void OnMouseDown()
    {
        offset = transform.position - BuildingSystem.getMouseWorldPosition();
    }

    private void Update()
    {
        HandleRotation();

        Vector3 rawMousePos = BuildingSystem.getMouseWorldPosition() + offset;
        Vector3 snappedPos = BuildingSystem.buildsys.SnapToGrid(rawMousePos);
        transform.position = snappedPos;
    }

    private void HandleRotation()
    {
/*         if (Input.GetKeyDown(KeyCode.R))
        {
            currentRotation += 90f;
            transform.rotation = Quaternion.Euler(0, currentRotation, 0);

            PlaceableObject placeable = GetComponent<PlaceableObject>();
            if (placeable != null)
            {
                placeable.RecalculateSize();
            }
        } */
    }
}

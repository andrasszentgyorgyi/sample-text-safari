using UnityEngine;

public class ObjectDrag : MonoBehaviour
{
    private Vector3 offset;

    private void OnMouseDown()
    {
        offset = transform.position- BuildingSystem.getMouseWorldPosition() ;
    }

    private void OnMouseDrag()
    {
        Vector3 pos = BuildingSystem.getMouseWorldPosition() + offset ;
        transform.position = BuildingSystem.buildsys.SnapToGrid(pos);

    }

    private void Update()
    {
        Vector3 pos = BuildingSystem.getMouseWorldPosition() + offset;
        transform.position = BuildingSystem.buildsys.SnapToGrid(pos);
    }
}

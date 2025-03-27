using UnityEngine;

public class TerrainChanger : MonoBehaviour
{
    public GameObject newTile;
    public LayerMask layerMask;



    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse click
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
            {
                GameObject clickedObject = hit.collider.gameObject;

                // Swap the object
                SwapObject(clickedObject);
            }
            Debug.Log(hit.collider.gameObject.name);
        }
    }

    void SwapObject(GameObject oldObject)
    {
        if (newTile != null)
        {
            Vector3 position = oldObject.transform.position;
            Quaternion rotation = oldObject.transform.rotation;

            // Destroy the old object
            Destroy(oldObject);

            // Instantiate the new object at the same position and rotation
            Instantiate(newTile, position, rotation);

            Debug.Log("Swapped " + oldObject.name + " with " + newTile.name);
        }
        else
        {
            Debug.LogWarning("New prefab is not assigned!");
        }
    }
}

using System;
using UnityEngine;

public class PlaceableObject : MonoBehaviour
{
    public bool Placed { get; private set; }
    public Vector3Int Size { get; private set; }

    private Vector3[] Vertices;

    private void getColliderVertexPosLocal()
    {
        BoxCollider collider = gameObject.GetComponent<BoxCollider>();
        Vertices = new Vector3[4];
        Vertices[0] = collider.center + new Vector3(-collider.size.x, -collider.size.y, -collider.size.z) * 0.5f;
        Vertices[1] = collider.center + new Vector3(collider.size.x, -collider.size.y, -collider.size.z) * 0.5f;
        Vertices[2] = collider.center + new Vector3(collider.size.x, -collider.size.y, collider.size.z) * 0.5f;
        Vertices[3] = collider.center + new Vector3(-collider.size.x, -collider.size.y, collider.size.z) * 0.5f;
    }

    private void calcSizeInCells()
    {
        Vector3Int[] vertices = new Vector3Int[Vertices.Length];

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 worldPos = transform.TransformPoint(Vertices[i]);
            vertices[i] = BuildingSystem.buildsys.gridlayout.WorldToCell(worldPos);
        }
        //Debug.Log($"Vertices: {vertices[0]}, {vertices[1]}, {vertices[2]}, {vertices[3]}");
        //Debug.Log($"X: {Mathf.Abs((vertices[0] - vertices[1]).x)});");
        //Debug.Log($"Y: {Mathf.Abs((vertices[0] - vertices[3]).y)});");
        Size = new Vector3Int(Mathf.Abs((vertices[0] - vertices[1]).x), Mathf.Abs((vertices[0] - vertices[3]).y), 1);
    }

    public Vector3 getStartPos()
    {
        return transform.TransformPoint(Vertices[0]);
    }

    private void Start()
    {
        getColliderVertexPosLocal();
        calcSizeInCells();
        //Debug.Log($"Computed Starting Size: {Size}");
    }

    public virtual void place()
    {
        ObjectDrag drag = gameObject.GetComponent<ObjectDrag>();
        Destroy(drag);
        Placed = true;

        OnPlace();

        AnimalTypeComponent animal = gameObject.GetComponent<AnimalTypeComponent>();
        if (animal != null)
        {
            if (animal.type == AnimalType.Herbivore)
                GameProgressTracker.Instance.currentHerbivores++;
            else if (animal.type == AnimalType.Carnivore)
                GameProgressTracker.Instance.currentCarnivores++;
            GameProgressTracker.Instance.currentAnimals++;
        }

    }

    protected virtual void OnPlace() { return; }

    public void RecalculateSize()
    {
        getColliderVertexPosLocal();
        calcSizeInCells();
        //Debug.Log($"Computed Size: {Size}");
    }

}

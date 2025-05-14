using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BuildingSystem : MonoBehaviour
{
    public static BuildingSystem buildsys;

    public GridLayout gridlayout;
    private Grid grid;
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private TileBase tilebase;
    //public GameObject prefab;



    private PlaceableObject objectToPlace;


    private void Awake()
    {
        buildsys = this;
        grid = gridlayout.gameObject.GetComponent<Grid>();

    }

    private void Update()
    {
        if (!objectToPlace)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            var buyable = objectToPlace.GetComponent<BuyableObject>();
            int cost = buyable != null ? buyable.price : 0;

            if (MoneyManager.Instance.SpendMoney(cost))
            {
                if (TrytoPlace(objectToPlace))
                {
                    objectToPlace.place();
                    var animal = objectToPlace.GetComponent<AnimalTypeComponent>();
                    if (animal != null)
                    {
                        if (animal.type == AnimalType.Herbivore)
                            GameProgressTracker.Instance.currentHerbivores++;
                        else if (animal.type == AnimalType.Carnivore)
                            GameProgressTracker.Instance.currentCarnivores++;
                    }
                    GameProgressTracker.Instance.currentAnimals++;
                }
                else
                {
                    // Ha nem sikerül lehelyezni, visszaadjuk a pénzt
                    MoneyManager.Instance.AddMoney(cost);
                    Destroy(objectToPlace.gameObject);
                }
            }
            else
            {
                Debug.Log("Nincs elég pénzed a vásárláshoz.");
                Destroy(objectToPlace.gameObject);
            }

            objectToPlace = null;
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            Destroy(objectToPlace.gameObject);
            objectToPlace = null;
        }
    }

    public Tilemap GetTilemap()
    {
        return tilemap;
    }


    public static Vector3 getMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit raycasthit))
        {
            return raycasthit.point;
        }
        return Vector3.zero;
    }

    public Vector3 SnapToGrid(Vector3 pos)
    {
        Vector3Int cellpos = gridlayout.WorldToCell(pos);
        return grid.GetCellCenterWorld(cellpos);
    }

    private static TileBase[] GetTilesBlock(BoundsInt area, Tilemap tilemap)
    {
        TileBase[] array = new TileBase[area.size.x * area.size.y * area.size.z];
        int counter = 0;

        foreach (var v in area.allPositionsWithin)
        {
            Vector3Int pos = new Vector3Int(v.x, v.y, 0);
            array[counter] = tilemap.GetTile(pos);
            counter++;
        }
        return array;
    }

    public void initWithObject(GameObject prefab)
    {
        Debug.Log("initWithObject called");
        if (objectToPlace) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 hoverPoint = hit.point;

            GameObject obj = Instantiate(prefab, SnapToGrid(hoverPoint), Quaternion.identity);
            objectToPlace = obj.GetComponent<PlaceableObject>();
            obj.AddComponent<ObjectDrag>();

            // 🚨 Connect this road if it has a connector
            RoadConnector connector = obj.GetComponent<RoadConnector>();
            if (connector != null)
            {
                connector.AutoConnect();
            }

            foreach (var jeep in FindObjectsOfType<JeepMover>())
            {
                jeep.isPaused = true;
                Debug.Log($"Paused jeep: {jeep.gameObject.name}");
            }
        }
    }


    private bool TrytoPlace(PlaceableObject placeableObject)
    {
        BoundsInt area = new BoundsInt(
            gridlayout.WorldToCell(objectToPlace.getStartPos()),
            placeableObject.Size
            );
        Debug.Log($"Placement BoundsInt: pos={area.position}, size={area.size}");
        // area.position = gridlayout.WorldToCell(objectToPlace.getStartPos());
        // area.size = new Vector3Int(area.size.x + 2, area.size.y + 2, area.size.z);

        TileBase[] baseArray = GetTilesBlock(area, tilemap);
        Vector3Int[] positions = new Vector3Int[baseArray.Length];

        int counter = 0;
        foreach (var v in area.allPositionsWithin)
        {
            Vector3Int pos = new Vector3Int(v.x, v.y, 0);
            positions[counter] = pos;
            counter++;
        }

        for (int i = 0; i < baseArray.Length; i++)
        {
            if (baseArray[i] == tilebase)
            {
                return false;
            }
        }
        for (int i = 0; i < baseArray.Length; i++)
        {
            if (baseArray[i] == tilebase)
            {
                return false;
            }
            else
            {
                // baseArray[i] = tilebase;
                tilemap.SetTile(positions[i], tilebase);

            }
        }

        foreach (var jeep in FindObjectsOfType<JeepMover>())
        {
            jeep.isPaused = false;
            Debug.Log($"Resumed jeep: {jeep.gameObject.name}");
        }

        return true;
    }



}

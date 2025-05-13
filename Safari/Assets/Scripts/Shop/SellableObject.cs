using UnityEngine;

public class SellableObject : MonoBehaviour
{
    [Range(0f, 1f)]
    public float sellMultiplier = 0.5f;

    public void Sell()
    {
        // Pénz visszatérítés
        BuyableObject buyable = GetComponent<BuyableObject>();
        int refund = buyable != null ? Mathf.RoundToInt(buyable.price * sellMultiplier) : 0;
        MoneyManager.Instance.AddMoney(refund);
        Debug.Log($"Eladtál egy objektumot: +{refund} pénz");
        var tilemap = BuildingSystem.buildsys.GetTilemap();

        // 🧹 Felszabadítjuk a tilemap mezőket
        if (BuildingSystem.buildsys != null)
        {
            Vector3Int start = BuildingSystem.buildsys.gridlayout.WorldToCell(GetComponent<PlaceableObject>().getStartPos());
            PlaceableObject placeable = GetComponent<PlaceableObject>();
            if (placeable != null)
            {
                BoundsInt area = new BoundsInt(start, placeable.Size);
                foreach (Vector3Int pos in area.allPositionsWithin)
                {
                    tilemap.SetTile(pos, null);
                }
            }
        }
        
        AnimalTypeComponent animal = GetComponent<AnimalTypeComponent>();
        if (animal != null)
        {
            GameProgressTracker.Instance.currentAnimals--;
        }

        // Objektum törlése
        Destroy(gameObject);
    }

    private void OnMouseDown()
    {
        if (SellManager.Instance != null && SellManager.Instance.IsSellModeActive())
        {
            SellManager.Instance.SellObject(gameObject);
        }
    }
}

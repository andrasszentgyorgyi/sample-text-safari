using UnityEngine;

public class SellManager : MonoBehaviour
{
    public static SellManager Instance;
    private bool sellMode = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void ActivateSellMode()
    {
        sellMode = true;
        Debug.Log("Eladási mód aktiválva – kattints egy eladható állatra.");
    }

    public bool IsSellModeActive()
    {
        return sellMode;
    }

    public void SellObject(GameObject obj)
    {
        SellableObject sellable = obj.GetComponent<SellableObject>();
        if (sellable != null)
        {
            sellable.Sell();
        }
        else
        {
            Debug.LogWarning("Ez nem eladható objektum.");
        }

        sellMode = false;
    }
}

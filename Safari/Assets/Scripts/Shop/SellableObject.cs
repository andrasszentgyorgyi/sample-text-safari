using UnityEngine;

public class SellableObject : MonoBehaviour
{
    [Range(0f, 1f)]
    public float sellMultiplier = 0.5f;

    public void Sell()
    {
        BuyableObject buyable = GetComponent<BuyableObject>();
        if (buyable != null)
        {
            int refund = Mathf.RoundToInt(buyable.price * sellMultiplier);
            MoneyManager.Instance.AddMoney(refund);
            Debug.Log($"Eladtál egy objektumot: +{refund} pénz");
        }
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

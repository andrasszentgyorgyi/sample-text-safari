using UnityEngine;
using TMPro;
using Assets.Scripts.Rangers;

public class SellManager : MonoBehaviour
{
    public static SellManager Instance;

    private bool sellMode = false;

    [Header("UI")]
    public GameObject sellModeIndicator; // drag TMP text object here in Inspector

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        if (sellModeIndicator != null)
            sellModeIndicator.SetActive(false);
    }

    private void Update()
    {
        if (sellMode && Input.GetKeyDown(KeyCode.Escape))
        {
            CancelSellMode();
        }
    }

    public void ActivateSellMode()
    {
        sellMode = true;
        Debug.Log("Eladási mód aktiválva.");
        if (sellModeIndicator != null)
            sellModeIndicator.SetActive(true);
    }

    public void CancelSellMode()
    {
        sellMode = false;
        Debug.Log("Eladási mód megszakítva.");
        if (sellModeIndicator != null)
            sellModeIndicator.SetActive(false);
    }

    public bool IsSellModeActive()
    {
        return sellMode;
    }

    public void SellObject(GameObject obj)
    {
        if (!sellMode) return;

        SellableObject sellable = obj.GetComponent<SellableObject>();
        if (sellable != null)
        {
            if(obj.tag == "carnivore")
            {
                BuyableObject buyable = obj.GetComponent<BuyableObject>();
                int value = buyable != null ? Mathf.RoundToInt(buyable.price * sellable.sellMultiplier) : 0;
                RangerManager.manager.AddTarget(obj, value);
                return;
            }
            sellable.Sell();
        }
    }
}

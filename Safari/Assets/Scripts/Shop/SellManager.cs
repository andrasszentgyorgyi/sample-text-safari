using UnityEngine;
using TMPro;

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
            sellable.Sell();
        }
    }
}

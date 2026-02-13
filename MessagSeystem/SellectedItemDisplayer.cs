using UnityEngine;
using UnityEngine.UI;
using IInterfaces;
using Utile;
using Inventory.Manager;
using TMPro;

public class SellectedItemDisplayer : MonoBehaviour
{
    [SerializeField]
    Image sellectedItemIcone;

    [SerializeField]
    TextMeshProUGUI iconeName;
    [SerializeField]
    TextMeshProUGUI amountCollected;

    IItem selectedItem;
    PlayerInventory leukInventory;

    Color hideColor = new Color(1, 1, 1, 0);
    Color showColor = new Color(1, 1, 1, 1);

    private void Start()
    {
        leukInventory = HardAccessInstances.LeukInventory();
        leukInventory.OnItemSellected += ItemSellected;
        leukInventory.OnInventoryStatChanges += OnInventoryStatChanged;
        ClearIconeDisplayerZone();
    }

    private void OnInventoryStatChanged(_Collectable.ItemName obj)
    {
        if (selectedItem != null)
        {
            UpdatUI(selectedItem);
        }
    }

    private void ItemSellected(IItem obj)
    {
        selectedItem = obj;

        if (selectedItem != null)
            UpdatUI(selectedItem);
        else
            ClearIconeDisplayerZone();

    }

    private void UpdatUI(IItem obj)
    {
        sellectedItemIcone.color = showColor; ;
        sellectedItemIcone.sprite = obj.variables.data.icon;
        iconeName.text = obj.variables.itemNameToDisplay;
        amountCollected.text = obj.amountCollected.ToString();
    }
    private void ClearIconeDisplayerZone()
    {
        sellectedItemIcone.color = hideColor;
        sellectedItemIcone.sprite = null;
        iconeName.text = "";
        amountCollected.text = "";

    }


    private void OnDisable()
    {
        leukInventory.OnItemSellected -= ItemSellected;
        leukInventory.OnInventoryStatChanges -= OnInventoryStatChanged;

    }
}

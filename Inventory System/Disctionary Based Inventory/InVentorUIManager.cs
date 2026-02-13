using UnityEngine;
using Inventory.Manager;
using System.Collections.Generic;
using _Collectable;
namespace _UI.Inventory
{
    public class InVentorUIManager : MonoBehaviour
    {
        List<InventorySlotUI> slots;
    
        private void OnEnable()
        {

            // Creat and init InventorySlotUI
            var slotsPre = Resources.Load<GameObject>("Prefabs/UI/Inventory/Slote");
            var bee = 0;
            slots = new List<InventorySlotUI>();
            foreach (ItemName name in PlayerInventory.inventoryManager.DynamicInventory.initOrder)
            {
                var slot = Instantiate(slotsPre, transform, false). // Better juste give it the prefabe cuz this is hitting the hard drive/ ssd
                    GetComponent<InventorySlotUI>();
                slot.name = "Slot_" + bee; // just for debugPurpuse
                slot.pairedItem = name;
                slots.Add(slot);
                bee++;
            }
        }
    }
}

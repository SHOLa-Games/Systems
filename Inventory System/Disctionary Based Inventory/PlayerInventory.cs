namespace Inventory.Manager
{
    using UnityEngine;
    using IInterfaces;
    using _Collectable;
    using System;
    using Items;
    using Inputs;
    using UnityEngine.InputSystem;

    public class PlayerInventory : MonoBehaviour
    {

        public static PlayerInventory inventoryManager;
        public InventoryType inventoryType {  get; private set; }
        public InventoryValue value;
        public Inventory DynamicInventory {  get; private set; }
        public event Action<ItemName> OnInventoryStatChanges;
        public event Action<IItem> OnItemSellected;
        private ItemName lasteItemCollectedType;

        private void Awake()
        {
            inventoryManager = this;
            DynamicInventory = new Inventory(inventoryType, value);
        }

        private void Start()
        {
            Collectable.OnCollected += ItemCollected;
            ItemPrefab.OnPlayerRecollecte += ItemRecollected;
            CharacterInput._characterInput.leukControler.Motion.Jump.performed += EatButtonPressed;
        }

        private void EatButtonPressed(InputAction.CallbackContext context)
        {
            if(CharacterInput._characterInput.leukControler.Motion.ShowInventory.IsInProgress())
                EatItem();
        }

        void ItemRecollected(ItemName itemName)
        {
            ItemCollected(itemName);
        }
        public void ItemCollected(ItemName itemName, Collectable sender = null)
        {
            if (DynamicInventory.CanAddItem())
            {
                lasteItemCollectedType = itemName;
                DynamicInventory.Add(itemName);
                OnInventoryStatChanges?.Invoke(lasteItemCollectedType); // Update UI
            } else  if(sender !=  null) 
            {
                sender.Drop();
                // Message
            }
        }
        public bool RecievItem(ItemName itemName, int amount)
        {
            if (DynamicInventory.CanAddItem())
            {
                lasteItemCollectedType = itemName;
                DynamicInventory.Add(itemName, amount);
                OnInventoryStatChanges?.Invoke(lasteItemCollectedType); // Update UI
                return true;
            } 
            else
            {
                return false;
            }
        }
        public void UseItem()
        {
            DynamicInventory.ThrowSellectedItem();
            UpdateUI();
        }
        public void SellectItem(ItemName itemToSellect)
        {
            DynamicInventory.SelectItem(itemToSellect);
            OnItemSellected?.Invoke(DynamicInventory.sellectedItem);
        }


        private void EatItem()
        {
            var item = DynamicInventory.sellectedItem;

            if (item != null && item.amountCollected > 0)
            {
                item.Eat();
                DynamicInventory.ReduceCollectableAmount(DynamicInventory.sellectedItem.variables.__name, 1);
                UpdateUI();
            }
        }

        private void UpdateUI()
        {
            OnInventoryStatChanges?.Invoke(lasteItemCollectedType);
        }
        public bool NothingToThrow()
        {
            return DynamicInventory.sellectedItem != null && DynamicInventory.sellectedItem.amountCollected <= 0 ||
                DynamicInventory.sellectedItem == null;
        }
        private void OnDisable()
        {
            Collectable.OnCollected -= ItemCollected;
            ItemPrefab.OnPlayerRecollecte -= ItemRecollected;
            CharacterInput._characterInput.leukControler.Motion.Jump.performed -= EatButtonPressed;

        }
    }
}

namespace Inventory
{
    using System;
    using System.Collections.Generic;
    using _Collectable;
    using IInterfaces;
    using UnityEngine;

    [Serializable]
    public class Inventory
    {
        public readonly Dictionary<ItemName, IItem> storedItems;
        public List<ItemName> initOrder; // To inititlaize the visuale element that show the inventory (UI)
        InventoryValue value;
        [SerializeField]
        private int totaleAmoutOfItemCollected;
        public IItem sellectedItem {  get; private set; }

        public Inventory(InventoryType type, InventoryValue value)
        {
            this.value = value;
            storedItems = new Dictionary<ItemName, IItem>(this.value.transform.childCount);
            PopulateInventory(this.value.transform);
        }

        private void PopulateInventory(Transform transform)
        {
            initOrder = new List<ItemName>();
            foreach (var collectable in transform.GetComponentsInChildren<IItem>())
            {
                if (storedItems.Count > value.inventoryCapacity)
                {
                    throw new Exception("The iventory sise is lesse than the item type you want to add. InventoryConnot be initialized");
                }
                var key = collectable.variables.__name;
                storedItems.Add(key, collectable);
                initOrder.Add(collectable.variables.__name);
            }
        }
        public void Add(ItemName _key, int amount = 1)
        {
            if (GetItem(_key) != null)
            {
                IncreaseCollectedAmount(_key, amount);
            }
        }
        public void SelectItem(ItemName name)
        {
            sellectedItem = GetUsableItem(name);
        }
        public IItem ItemSelected()
        {
            return sellectedItem;
        }

        /// <summary>
        /// Return an item than have more than 0 amountCollected. its an item that the player can use. 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public IItem GetUsableItem(ItemName name)
        {
            IItem disiredItem = null;
            if (storedItems.ContainsKey(name))
            {
                disiredItem = storedItems[name];
                if( disiredItem.amountCollected > 0)
                {
                    return disiredItem;
                }
            } 

            return null;

        }
        /// <summary>
        /// Return an item regradless of the number collected. 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public IItem GetItem(ItemName name)
        {
            if (storedItems.ContainsKey(name))
            {
                return storedItems[name];
            } 

            return null;

        }
        public void ThrowSellectedItem()  // Throw the selected Item
        {
            if (sellectedItem != null && sellectedItem.amountCollected > 0)
            {
                sellectedItem.Throw();
                ReduceCollectableAmount(sellectedItem.variables.__name, 1);
            } else
            {
                Debug.Log("NoItem sellected or the item selected amount is 0");
            }
        }  

        private void IncreaseCollectedAmount(ItemName name, int amount)
        {
            GetItem(name).amountCollected += amount;
            totaleAmoutOfItemCollected += amount;
        }
        public void ReduceCollectableAmount(ItemName name, int amount)
        {
            GetItem(name).amountCollected -= amount;
            totaleAmoutOfItemCollected -= amount;
        }
        public bool CanAddItem()
        {
            return totaleAmoutOfItemCollected < value.inventoryCapacity;
        }

    }


    [Serializable]
    public struct InventoryValue
    {
        [Tooltip("The total amount of items the inventory can hold. \n " +
            "Its the total of  the amountColected of all items that the player have")]
        public int inventoryCapacity;
        public Transform transform;
    }
    public enum InventoryType
    {
        Dynamic, 
    }


}

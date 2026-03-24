using _Collectable;
using Inventory.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using IInterfaces;
using UnityEngine.EventSystems;

namespace _UI
{
    public class InventorySlotUI : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        public ItemName pairedItem {  get; set; }
        IItem _pairedItem;
        Color hideColor = new Color(1, 1, 1, 0.5f);
        Color showColor = new Color(1, 1, 1, 1);

        [SerializeField] Image icon;
        [SerializeField] TextMeshProUGUI amountCollected;
        [SerializeField] Image descritionBox;
        [SerializeField] TextMeshProUGUI descriptionBoxText;
        public bool initialized { get; private set; } = false;
        private void Awake()
        {
            icon = GetComponent<Image>();
            amountCollected = transform.GetChild(0).GetComponent<TextMeshProUGUI>();

        }
        private void Start(){
            PlayerInventory.inventoryManager.OnInventoryStatChanges += UpdateUI;
            _pairedItem = PlayerInventory.inventoryManager.DynamicInventory.GetItem(this.pairedItem);
            HideSlotOnEmpty();
            descritionBox.gameObject.SetActive(false);
        }

        public void UpdateUI(ItemName itemType){

            if(itemType != pairedItem) return;  

            if(_pairedItem != null && _pairedItem.amountCollected > 0)
            {
                initialized = true;
                SHowSlotOnCollected();
                amountCollected.text = _pairedItem.amountCollected.ToString();
                icon.sprite = _pairedItem.variables.data.icon;
            }
            else
            {
                if (!initialized)
                {
                    HideSlotOnEmpty();
                    amountCollected.enabled = false;
                }else
                {
                    amountCollected.text = "0";
                }
            }
        }
        public void OnSelect(BaseEventData eventData)
        {
            if(initialized == false) return;
            descritionBox.gameObject.SetActive(true);
            descriptionBoxText.text = _pairedItem.variables.data.description;
            SelectItem();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            descritionBox.gameObject.SetActive(false);
        }


        public void OnDisable()
        {
            if(PlayerInventory.inventoryManager != null)
                PlayerInventory.inventoryManager.OnInventoryStatChanges -= UpdateUI;
        }

        public void SelectItem()
        {
            PlayerInventory.inventoryManager.SellectItem(pairedItem);
        }


        public void HideSlotOnEmpty()
        {
            icon.color = hideColor;
        }
        public void SHowSlotOnCollected()
        {
            icon.color = showColor;
        }
    }

}

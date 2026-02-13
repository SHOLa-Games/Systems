using UnityEngine;
using DG.Tweening;
using Inputs;
using UnityEngine.EventSystems;
namespace _UI.Inventory
{
    public class MoveUIOnInput : MonoBehaviour
    {
        [SerializeField]
        EventSystem leukEventSystem;
        Vector3 startPos;
        [SerializeField]
        GameObject content;

        [SerializeField]
        float showSpeed = 0.5f;
        [SerializeField]
        float hideSpeed = 1;

        GameObject currentSellected;
        private void Awake()
        {
            startPos = transform.position;
        }
        public void Start()
        {
            CharacterInput._characterInput.leukControler.Motion.ShowInventory.performed += ShowInventory_performed;
            CharacterInput._characterInput.leukControler.Motion.ShowInventory.canceled += ShowInventory_canceled;
    /*        if(transform.childCount > 0)
                currentSellected = content.transform.GetChild(0).gameObject;*/
            Hide();
        }

        private void ShowInventory_canceled(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            if (Time.timeScale > 0) // I knwo that this is so stupid but i w juste dont have the mantale to do it better. 
            {
                Hide();
            }
        }

        private void ShowInventory_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            if (Time.timeScale > 0) // I knwo that this is so stupid but i w juste dont have the mantale to do it better. 
            {
                Show();
            }

        }

        public void Hide()
        {
            transform.DOMove(transform.position + new Vector3(0f, 300f, 0f), hideSpeed);
            if (currentSellected == null)
                currentSellected = content.transform.GetChild(0).gameObject;
            else if (leukEventSystem.firstSelectedGameObject)
                currentSellected = leukEventSystem.firstSelectedGameObject;
        }

        public void Show()
        {
            leukEventSystem.SetSelectedGameObject(currentSellected);
            transform.DOMove(startPos, showSpeed);
        }
    }

    /*public void Hide()
        {
            transform.DOMove(transform.position + new Vector3(0f, 300f, 0f), hideSpeed);
            if (currentSellected == null)
            {
                var slot = GetEndAddSlot(content.transform.GetChild(0).transform);
                if (slot.initialized)
                {
                    currentSellected = slot;
                }
            }
            else
            {
                var slot = GetEndAddSlot(leukEventSystem.firstSelectedGameObject.transform);
                if (slot != null && slot.initialized)
                {
                    currentSellected = slot;
                }
                else
                    currentSellected = GetEndAddSlot(content.transform.GetChild(0).transform);
            }

        }

        public void Show()
        {
            leukEventSystem.SetSelectedGameObject(currentSellected.gameObject);
            transform.DOMove(startPos, showSpeed);
        }

        private InventorySlotUI GetEndAddSlot(Transform t)
        {
            if (slots.ContainsKey(t))
                return slots[t];

            var slot = t.GetComponent<InventorySlotUI>();

            if (slot == null)
                Debug.LogWarning($"The UI Slot '{t.GetChild(0).transform.name}' don't have 'InventorySlotUI' component");

            slots.Add(t, slot);

            return slot;
        }*/
    }

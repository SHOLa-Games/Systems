using UnityEngine;
using System;
using UnityEngine.InputSystem;

namespace Inputs
{
    public class CharacterInput : MonoBehaviour
    {
        public static CharacterInput _characterInput;
        public LeukInput leukControler;
        public Action<bool> OnCroutchButtonHold;

        public GameObject focusedObject { get; set; }
        [field: SerializeField]public float throwKeyHoldTime {  get; private set; } 

        private void Awake()
        {
            leukControler = new LeukInput();
            _characterInput = this;
            leukControler.Motion.Croutch.canceled += Croutch_canceled;
            leukControler.Motion.Throw.performed += Throw_performed;
        }

        private void Throw_performed(InputAction.CallbackContext obj)
        {
            throwKeyHoldTime = 0;
        }

        private void Croutch_canceled(InputAction.CallbackContext obj)
        {
            OnCroutchButtonHold?.Invoke(false);
        }

        private void Update()
        {
            if (leukControler.Motion.Croutch.IsPressed() && !IsRollDisired)
            {
                OnCroutchButtonHold?.Invoke(true);
            }
            if (leukControler.Motion.Throw.IsInProgress())
            {
                throwKeyHoldTime += Time.deltaTime * 20;
            }
            /*if (focusedObject != null)  //  want to set the focused object as selected game object in event system but found the navigator option in BUtton Compoenent 
            {
                HardAccessInstances.EvetSystem().SetSelectedGameObject(focusedObject);
            }*/
        }

        public Vector2 stickDirection
        {
            get
            {
                return leukControler.Motion.move.ReadValue<Vector2>();
            }
            private set
            {
                stickDirection = value;
            }
        }
        public bool IsRollDisired
        {
            get
            {
                return leukControler.Motion.Croutch.IsPressed() && Mathf.Abs(stickDirection.magnitude) > 0.7f;
            }
        }
        public void ToggleInput(bool isGamepad)
        {
            var playerInput = GetComponent<PlayerInput>();

            if (isGamepad)
            {
                playerInput.SwitchCurrentActionMap("GamepadControls");
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                playerInput.SwitchCurrentActionMap("PCControls");
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        public void SwitchTo_GamplayControle()
        {
            leukControler.UI.Disable();
            leukControler.Motion.Enable();
        }
        public void SwitchTo_UIControle()
        {
            leukControler.UI.Enable();
            leukControler.Motion.Disable();
        }
        private void OnEnable()
        {
            leukControler.Enable();
            
        }

        private void OnDisable()
        {
            leukControler.Disable();
        }
    }
}

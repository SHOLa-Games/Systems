namespace LeukCamera.PathBasedMovement
{
    using UnityEngine;
    using System;

    public class CameraEnterTrigger : MonoBehaviour
    {
        public Action enterActions;
        public Action reset;
        public bool canExit;
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                // The order mathers
                canExit = true; 
                enterActions();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            reset();
        }
    }
}
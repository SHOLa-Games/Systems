namespace LeukCamera.PathBasedMovement
{
    using UnityEngine;
    using System;

    public class CameraExitTrigger : MonoBehaviour
    {
        public Action exitActions;
        public Action reset;
        public bool canExit;
        private void Start()
        {

        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && canExit)
            {
                exitActions();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            reset();
        }

    }
}
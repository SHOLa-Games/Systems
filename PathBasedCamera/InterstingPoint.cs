namespace LeukCamera.PathBasedMovement
{
    using UnityEngine;
    using Manager;
    using System;

    public class InterstingPoint : MonoBehaviour
    {

        [SerializeField] SingleCameraManager cameraManager;

        [SerializeField] [Range(0, 40)]  
        int triggerDitance = 10;

        [SerializeField] [Range(0, 5)]  // This range is harde coded. Read the SingleCameraManager to understance more
        float transitionSpeed = 3.5f;

      /*  private void OnValidate()
        {
            if (cameraManager == null)
            {
                cameraManager = FindAnyObjectByType<SingleCameraManager>();
            }
        }*/
        private void Update()
        {
            if (cameraManager == null) return; 
            cameraManager.SetLookAt(transform.position, triggerDitance, transitionSpeed);
        }

        private void OnBecameVisible()
        {
            enabled = true;
        }

        private void OnBecameInvisible()
        {
            enabled = false;
        }
    }
}
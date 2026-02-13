namespace LeukCamera.PathBasedMovement
{
    using UnityEngine;
    using Manager;
    using System;
    using Extension;
#if UNITY_EDITOR
    using UnityEditor;
    using LeukCamera.BoundBasedCamera;
#endif


    [RequireComponent(typeof(SphereCollider))]
    public class InterstingPoint : MonoBehaviour
    {
        public enum EvaluateDistance { WithPointToLookAt, WithTransform }


        [Header("              RequireReferances")]

        [SerializeField] SingleCameraManager cameraManager;
        [field: SerializeField] public Transform lookAtPoint {  get; private set; }
        [SerializeField] SphereCollider col;

        [Header("              Settings")]

        [field: SerializeField] public int priority {  get; private set; }
        [SerializeField] [Range(0, 40)]  
        int triggerDitance = 10;
        [Range(0, 5)]  // This range is harde coded. Read the SingleCameraManager to understance more
        [SerializeField] public float transitionSpeed = 0.5f;


        private void Awake()
        {
            enabled = false;
        }
#if UNITY_EDITOR
        private void OnValidate()
        {
            col.radius = triggerDitance;
        }
#endif

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
                enabled = true;
        }
        private void OnTriggerStay(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if (cameraManager == null || cameraManager.gameObject.activeSelf == false) return;
                if (lookAtPoint == null) throw new Exception($"No look at point set to '{transform.name}'");

                cameraManager.SetLookAt(this);
            }
        }
        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                cameraManager.ExitInterstingPoint();
                enabled = false;
            }
        }

        [ContextMenu("ResetLookAtPointPosition")]
        public void Rset()
        {
            lookAtPoint.transform.ResetTransform();
        }

        private void OnDrawGizmos()
        {

    #if UNITY_EDITOR
            var selectedObject = Selection.activeGameObject;
            var parent = cameraManager?.transform.parent.gameObject;

            if (selectedObject == parent ||
                selectedObject == gameObject || selectedObject == transform.parent.gameObject ||
                selectedObject == lookAtPoint.gameObject)
            {


                 Gizmos.color = Gizmos.color = new Color(Color.white.r, Color.white.g, Color.white.b, 0.3f);
                 Gizmos.DrawSphere(col.bounds.center, col.radius);


                 Handles.Label(col.bounds.center + Vector3.right * col.radius, "Trigger Ditance");
    

                Gizmos.color = Color.green;
                Gizmos.DrawSphere(transform.position, 1f);

                Handles.Label(transform.position + Vector3.up * (1 + 0.5f), "Trigger");


                Gizmos.color = Color.blue;
                Gizmos.DrawSphere(lookAtPoint.position, 0.5f);

                Handles.Label(lookAtPoint.position + Vector3.up * (0.5f + 0.5f), "LookAt");

                Gizmos.color = Color.white;
                Gizmos.DrawLine(transform.position, lookAtPoint.position);
            }
    #endif
        }
    }
}
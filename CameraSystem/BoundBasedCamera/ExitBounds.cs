namespace LeukCamera.BoundBasedCamera
{
#if UNITY_EDITOR
    using UnityEditor;
#endif
    using UnityEngine;

    [RequireComponent(typeof(BoxCollider))]
    public class ExitBounds : MonoBehaviour
    {
        [Header("              RequireReferances")]

        [SerializeField] Collider col;
        [SerializeField] CameraFocusZone _cameraZone;

        private void OnValidate()
        {
            if(col == null)
                col = GetComponent<BoxCollider>();
        }
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if(_cameraZone.triggerMethode == CameraFocusZone.TriggerMethode.UseSpecificEntryPoint)
                    _cameraZone.Exit(other.transform);    
            }

        }

        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            var selectedObject = Selection.activeGameObject;
            var debugger = _cameraZone?.showBoundsDebugger;
            if (_cameraZone.showBoundsDebugger || 
                 selectedObject == gameObject || selectedObject == transform.parent?.gameObject)
            {
                var pos = col.bounds.center;
                var size = col.bounds.size;
                Gizmos.color = Gizmos.color = new Color(Color.red.r, Color.red.g, Color.red.b, 0.5f);
                Gizmos.DrawCube(pos, size);

                Handles.Label(pos, "Exit Bounds");
            }
    #endif

        }
    }
}
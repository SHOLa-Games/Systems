namespace LeukCamera.BoundBasedCamera
{
    using UnityEngine;
#if UNITY_EDITOR
    using UnityEditor;
    using TMPro.EditorUtilities;
#endif

    [RequireComponent(typeof(BoxCollider))]
    public class EntryBounds : MonoBehaviour
    {

        [Header("           RequireReferances")]

        [SerializeField] Collider col;
        [SerializeField] CameraFocusZone _cameraZone;
        private void OnValidate()
        {
            if(col == null)
                col = GetComponent<Collider>();
        }
        private void Start()
        {
            col.isTrigger = true;
        }
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if(_cameraZone.triggerMethode == CameraFocusZone.TriggerMethode.UseSpecificEntryPoint)
                    _cameraZone.SwitchToThisCamera(other.transform);    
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
                Gizmos.color = Gizmos.color = new Color(Color.green.r, Color.green.g, Color.green.b, 0.3f);
                Gizmos.DrawCube(pos, size);

                Handles.Label(pos, "Entry Bounds");
            }
    #endif

        }
    }
}
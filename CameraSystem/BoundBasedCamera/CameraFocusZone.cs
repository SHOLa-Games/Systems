
namespace LeukCamera.BoundBasedCamera
{
    using System.Collections;
    using Unity.Cinemachine;
#if UNITY_EDITOR
    using UnityEditor;
#endif
    using UnityEngine;

    [RequireComponent(typeof(BoxCollider))]
    public class CameraFocusZone : MonoBehaviour
    {
        public enum TransitionMode { Late, SupperLate, Ontrigger, }
        public enum TriggerMethode { UseSpecificEntryPoint, UseTriggerOnly }
        [HideInInspector] [SerializeField] CinemachineCamera _camera;
        [HideInInspector] [SerializeField] CinemachineBrain cinemachinBrain;

        [Header("Trigger settings ")]
        [field: SerializeField] public TriggerMethode triggerMethode { get; private set; }

        [Header("Camera Settings")]
        [SerializeField] TransitionMode transitionMode;
        [SerializeField] CinemachineBlendDefinition.Styles transitionStyle;

        public bool showBoundsDebugger { get; private set; } = false;

        [Tooltip("Evaluate Trigger Distance using this object")]
        float waitTime = 1;

        [HideInInspector]
        [SerializeField] BoxCollider col;


#if UNITY_EDITOR
        private void OnValidate()
        {
            if (cinemachinBrain == null)
                cinemachinBrain = Camera.main.transform.GetComponent<CinemachineBrain>();

            if (_camera == null)
                _camera = transform.GetChild(0).GetComponent<CinemachineCamera>();

            if (col == null)
                col = GetComponent<BoxCollider>();

            if (triggerMethode == TriggerMethode.UseSpecificEntryPoint)
                col.enabled = false;
            else
                col.enabled = true;

        }
#endif
        private void Awake()
        {
            
        }

        private void Start()
        {
            
            
            //_camera.gameObject.SetActive(false);
            if (transitionMode == TransitionMode.Late)
                waitTime = 1f;
            else if (transitionMode == TransitionMode.SupperLate)
                waitTime = 2f;
            else if (transitionMode == TransitionMode.Ontrigger)
                waitTime = 0.1f;
            col.isTrigger = true;

            _camera.Priority = 0;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if (triggerMethode == TriggerMethode.UseTriggerOnly)
                {
                    SwitchToThisCamera(other.transform);
                }
            }
        }

        public void SwitchToThisCamera(Transform other)
        {
            StartCoroutine(ActivateCamera(other));
        }


        IEnumerator ActivateCamera(Transform t)
        {
            cinemachinBrain.DefaultBlend.Style = transitionStyle;
            yield return new WaitForSeconds(waitTime);
            var player = t;
            _camera.Follow = player;
            _camera.Priority = 20;
            _camera.Prioritize();
            //_camera.gameObject.SetActive(true);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if (triggerMethode == TriggerMethode.UseTriggerOnly)
                    Exit(other.transform);
            }
        }

        public void Exit(Transform other)
        {
            var player = other;
            _camera.Follow = player;
            StopAllCoroutines();
            _camera.Priority = 0;
            _camera.Priority.Enabled = false;
            //_camera.gameObject.SetActive(false);
        }


        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            showBoundsDebugger = Selection.activeGameObject == gameObject;
            if (showBoundsDebugger)
            {

                var pos = col.bounds.center;
                var size = col.bounds.size;
                Gizmos.color = new Color(Color.green.r, Color.green.g, Color.green.b, 0.5f);
                Gizmos.DrawCube(pos, size);


                Handles.Label(pos, "Exit Bounds");
            }
    #endif
        }
    }
}
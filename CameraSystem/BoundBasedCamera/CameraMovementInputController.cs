using Unity.Cinemachine;
using UnityEngine;
using Inputs;

public class CameraMovementInputController : MonoBehaviour
{
    CinemachineInputAxisController axisController;

    private void Awake()
    {
        axisController = GetComponent<CinemachineInputAxisController>();
    }

    private void FixedUpdate()
    {
        axisController.enabled = !CharacterInput._characterInput.leukControler.Motion.ShowInventory.IsInProgress();
        
    }

}

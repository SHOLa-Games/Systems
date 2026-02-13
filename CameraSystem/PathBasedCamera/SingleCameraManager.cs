namespace LeukCamera.PathBasedMovement.Manager
{
    using UnityEngine;
    using Unity.Cinemachine;
    using DG.Tweening;
    using System;

    public class SingleCameraManager : MonoBehaviour // Need to get automaticly the player and adds it to the follow of the camera 
    {

        public enum ExitMode { Soft, Hard }
        [Tooltip("Is use to difine the transition mode, when the camera stop looking at a interesting point." +
          " 'Hard' makes the transition happen rapidly use it to make the feedback strongger. 'Soft' is the invers of hard")]
        public ExitMode exitMode;
        public CinemachineCamera singleCamera {  get; private set; }
        Transform pointer;
        public CinemachineSplineDolly dolly {  get; private set; }
        public CinemachineRotationComposer rotationComposer {  get; private set; }
        public CameraPath lastCameraPath {  get; set; }
        CameraPath currentCameraPath;


        public bool canExit {  get; set; }
        public InterstingPoint currentInterstingPoint { get; set; }

        private void Awake()
        {
            singleCamera = GetComponent<CinemachineCamera>();
            dolly = GetComponent<CinemachineSplineDolly>();
            rotationComposer = GetComponent<CinemachineRotationComposer>();


        }

        private void Start()
        {
            CreatPointer();
            SwitchLookAtToPointer();
            canExit = true;
        }

        private void Update()
        {
            if (canExit)  
            {
                // This difine also how the pointer follow the playerand its bad
                if (exitMode == ExitMode.Hard)
                    SetPointerToPos(singleCamera.Follow.position);
                else if(exitMode == ExitMode.Soft)
                    LookAt(singleCamera.Follow.position, 3);
            }
        }

        /*public bool holdPos = false;
        bool checker1 = true;
        bool checker2= true;

        public void SetLookAtAtDistance(Vector3 lookAtPos, int triggerDistance, float transitionSpeed)
        {
            var distance = Vector3.Distance(lookAtPos, singleCamera.Follow.position);
            var interstingPointIsAtTriggerDistance = Mathf.Abs(distance)< triggerDistance;
            if (interstingPointIsAtTriggerDistance)
            {
                if (holdPos)
                    SetPointerToPos(lookAtPos);
                else if (checker1)
                {
                    SmoothLook(lookAtPos, transitionSpeed, () => { Debug.Log("PointerMoved"); holdPos = true; });
                    checker1 = false;
                    checker2 = true;
                }
            }
            else
            {
                var isCommingBackToMainTarget = (holdPos == true);
                if (isCommingBackToMainTarget && checker2)
                {
                    SmoothLook(leukLookAtPoint.position, transitionSpeed, () =>
                    {
                        Debug.Log("Returning");
                        isCommingBackToMainTarget = false; holdPos = false;
                    });
                    checker2 = false;
                    checker1 = true; 
                }
                else
                    SetPointerToPos(leukLookAtPoint.position);
            }
        }*/

        public void SetLookAt(InterstingPoint newInterestingPoint)
        {
            if (currentInterstingPoint == null)
            {
                currentInterstingPoint = newInterestingPoint; 
                canExit = false;
            }
            else if (newInterestingPoint.priority > currentInterstingPoint.priority)
            {
                currentInterstingPoint = newInterestingPoint;
                canExit = false;
            }

            LookAt(currentInterstingPoint.lookAtPoint.position, currentInterstingPoint.transitionSpeed);
        }


        public void ExitInterstingPoint()
        {
            currentInterstingPoint = null;
            canExit = true;
        }
        public void SetPointerToPos(Vector3 p)
        {
            pointer.position = p;
        }

        public void LookAt(Vector3 transiteTo, float transitionSpeed)  // Need to set a owner to the look at 
        {
            pointer.position = Vector3.Lerp(pointer.position, transiteTo, transitionSpeed * Time.deltaTime);
        }

        public void CreatPointer()
        {
            pointer = new GameObject("LookAtPointer").transform;
            pointer.transform.SetParent(transform.parent);
            singleCamera.LookAt = pointer;
        }

        public void SwitchLookAtToPointer()
        {
            var currentLookAt = singleCamera.LookAt;
            pointer.position = currentLookAt.position;
            singleCamera.LookAt = pointer;
        }

        /// <summary>
        /// Should Run Once
        /// </summary>
        /// <param name="pointToLook"></param>
        /// <param name="action"></param>
        public void SmoothLook(Vector3 pointToLook, float transitionSpeed, Action action)
        {
            var sequence = DOTween.Sequence();
           
            sequence.Append(pointer.DOMove(pointToLook, 5 - transitionSpeed));
                
            sequence.OnComplete(() => { action(); });
        }

        public void SetLastCameraPath(CameraPath cameraPath)
        {
            if(cameraPath == currentCameraPath) return;
            lastCameraPath = currentCameraPath;
            currentCameraPath = cameraPath;

        }
    }
}
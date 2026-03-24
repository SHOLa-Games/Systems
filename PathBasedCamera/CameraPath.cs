namespace LeukCamera.PathBasedMovement
{
    using UnityEngine;
    using Manager;
    using UnityEngine.Splines;


    // To make it verry goos i need to find a way to get the info of when the ransition finish
    public class CameraPath : MonoBehaviour
    {

        public enum TransitionMode { Cut, Slow/*, fast*/ }
        CameraEnterTrigger enter;
        CameraExitTrigger exit;
        [SerializeField] SingleCameraManager singleCameraManager;
        public SingleCameraManager SingleCamera => singleCameraManager;

        public SplineContainer path {  get; private set; }
        public TransitionMode transitionMode;



        private void Awake()
        {
            foreach (Transform t in transform)
            {
                if (t.TryGetComponent(out CameraEnterTrigger en))
                {
                    enter = en;
                }
                else if (t.TryGetComponent(out CameraExitTrigger ex))
                {
                    exit = ex;
                }
                else if (t.TryGetComponent(out SplineContainer spline))
                {
                    path = spline;
                }

            }
        }

        private void Start()
        {
            enter.enterActions += OnEnter;
            exit.exitActions += OnExit;
            exit.reset += ExitRese_t;
            enter.reset += EnterRese_t;
        }

        /// <summary>
        /// Triggered when the player enter the EnterCollider
        /// </summary>
        public void OnEnter()
        {
            if (transitionMode == TransitionMode.Cut)
                Cut();
            SetPath(path);
            exit.canExit = enter.canExit;
            SingleCamera.SetLastCameraPath(this);
        }

        /// <summary>
        /// What triggered when the player touche the xitCollider
        /// </summary>
        public void OnExit()
        {
            if (SingleCamera.lastCameraPath != null)
            {
                switch (SingleCamera.lastCameraPath.transitionMode)
                {
                    case TransitionMode.Cut: Cut();
                        break;
                   /* case TransitionMode.Slow: Slow();
                        break;*/
                }
            }else
            {
                switch (transitionMode)
                {
                    case TransitionMode.Cut:
                        Cut();
                        break;
                    /*case TransitionMode.Slow:
                        Slow();
                        break;*/
                }
            }

            SetPathToLastePath();
            exit.canExit = false;
        }

        public void Cut()
        {
            //SingleCamera.dolly.Damping.Position = Vector3.zero;
        }

       /* public void Slow()
        {
            SingleCamera.dolly.Damping.Position = Vector3.one * 3;
        }*/

        public void ExitRese_t()
        {
            //SingleCamera.dolly.Damping.Position = Vector3.one;
        }
        public void EnterRese_t()
        {
            //SingleCamera.dolly.Damping.Position = Vector3.one;

        }

        public void SetPathToLastePath()
        {
            if (SingleCamera.lastCameraPath == null) return;
                SetPath(SingleCamera.lastCameraPath.path);
        }
        SplineContainer lastPathSet;
        private void SetPath(SplineContainer path)
        {
            if (lastPathSet != path)
            {
                SingleCamera.dolly.Spline = path;
                lastPathSet = path;
            }
        }
    }
}
namespace Items.Effect
{
    using System.Collections;
    using UnityEngine;

    [Tooltip("The tree that will be growen")]
    public class GrowingTree : MonoBehaviour
    {
        public GameObject _thisObject { get; private set; }
        public Transform _thisTransform { get; private set; }
        private void Awake(){
            _thisObject = gameObject;
            _thisTransform = transform;
        }

        private void OnEnable(){
            StartCoroutine(StartCounter());
        }

        private void OnDisable(){
        }

        public void Hide(){
            gameObject.SetActive(false);
        }

        public void Show(){
            gameObject.SetActive(true);
            //Play animation
        }

        IEnumerator StartCounter(){
            Show();
            yield return new WaitForSeconds(2f);
            Hide();
        }
    }
}

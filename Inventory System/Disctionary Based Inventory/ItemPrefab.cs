namespace Items
{
    using UnityEngine;
    using System;
    using Items.Effect;
    using _Collectable;
    using Utile;
    using Object.Interaction;

    public class ItemPrefab : Interactable
    {
        public Rigidbody rb { get; private set; } 
        public string collisionTag;
        public GameObject treeToGrow;  
        public ItemName type; 

        public static event Action<ItemName> OnPlayerRecollecte;

        public GameObject _thisObject { get; private set; }
        public Transform _thisTransform { get; private set; }
        private void Awake(){
            interactionType = InteractionType.Pick;
            _thisObject = gameObject;
            _thisTransform = transform;
            rb = GetComponent<Rigidbody>();
        }
        private void Start()
        {
            ActivatThisObject();
        }

        private void OnCollisionEnter(Collision collision){
            if (string.IsNullOrEmpty(collisionTag)) return;

            if (collision.transform.CompareTag(collisionTag) && treeToGrow != null)
            {
                var hitPoint = collision.GetContact(0).point;
                var bee = CreatTreeAtPos(hitPoint);
                DestroyThisObject();
            }
        }

        public override void Interact()
        {
            base.Interact();
            OnPlayerRecollecte?.Invoke(type);
            DestroyThisObject();
        }
        public void ActivatThisObject()
        {
            _thisObject.SetActive(true);
            rb.isKinematic = false;
        }
        public void DestroyThisObject()
        {
            Destroy(gameObject);
        }
        public void Eaten()
        {
            MakeUncollectable();
        }
        void MakeUncollectable()
        {
            Destroy(gameObject);
        }
        public void Pausephysics()
        {
            rb.isKinematic = true;  
        }
        public void SetStartThrowingPos(Vector3 throwPos){
            rb.isKinematic = false;
            _thisTransform.position = throwPos;
        }
        public GrowingTree CreatTreeAtPos(Vector3 pos)
        {
            if (treeToGrow == null) return null;
            return Instantiate(treeToGrow, pos + HardAccessInstances.Leuk().transform.forward * 2, Quaternion.identity).GetComponent<GrowingTree>();
        }
    }
}

namespace Utile
{
    using UnityEngine;
    public class  Component<T> where T : MonoBehaviour
    {
        public GameObject _gameObject;
        public Transform _transform; 

        public Component(GameObject _object, Transform transform){
            _gameObject = _object;
            _transform = transform;
        }

    }
}

namespace _Collectable
{
    using System;
    using UnityEngine;
    using System.Collections;
    using Object.Interaction;
    using Utile;

    public enum ItemName
    {
        GoodMangoe,
        BadMangoe,
        GoodMushroom,
        BadMushroom,
        Stone,
        Egg,
    }
    [RequireComponent(typeof(Rigidbody))]
  
    public class Collectable : Interactable
    {
        private Rigidbody rb;  // Enable trigger 

        public ItemName linkedItemToIncrease; // Object to send so the inventory can know what item to enhence

        public static event Action<ItemName, Collectable> OnCollected;  // need event system so the collector can be specific. to avoid all collectables to interact with all collectors. i can use another parameter to solve this but...  
        Transform collecter;  

        public void Awake()
        {
            Init();
        }
        public void Start()
        {
            Activate();
            collecter = HardAccessInstances.LeukHealth().transform;
        }
        public void Init()
        {
            InitInteractable(); // it better to get the component in awake than in Start
            rb = GetComponent<Rigidbody>();
            sphereCollide.isTrigger = true;
            rb.isKinematic = true;
            Activate();
            interactionType = InteractionType.Pick;
        }


        public override void Interact()
        {
            OnCollected?.Invoke(linkedItemToIncrease, this);
            Deactivate();
        }
        /// <summary>
        /// Juste reactivate the Collector in an stylishe way. First version
        /// </summary>
        public void Drop()
        {
            rb.isKinematic = false;
            sphereCollide.isTrigger = false;
            Activate();
            var throwPos = collecter.forward + Vector3.one; // Use add force or something like that to make it more realistic.
            transform.position = throwPos;
            StartCoroutine(DroptTime());
        }

        IEnumerator DroptTime()
        {
            yield return new WaitForSeconds(1f);
            rb.isKinematic = true;
            sphereCollide.isTrigger = true;
        }
        public void Activate()
        {
            gameObject.SetActive(true);
        }
        public void Deactivate()
        {
            gameObject.SetActive(false);
        }
    }
}

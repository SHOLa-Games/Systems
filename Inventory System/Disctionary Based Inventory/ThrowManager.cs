namespace Managers
{
    using UnityEngine;
    using Inventor;
    using Items;
    using Inputs;
    using _Collectable.Item;

    public class ThrowManager : MonoBehaviour
    {
        [SerializeField] Transform throwPos;
        [SerializeField] Transform throwDirection;
        public static ThrowManager _throwManager;

        private void Awake()
        {
            _throwManager = this;
        }
        private void Start(){

        }
        /// <summary>
        /// Creat ANd throw AN Item 
        /// </summary>
        /// <param name="prefabe">The object to Trow Need to type of kernel</param>
        /// <param name="itemWeight">the weight of the objetc </param>
        public void CreatAndThrow(ItemVariables var)
        {
            var item = Instantiate(var.data.Prefabe, throwPos.position, Quaternion.identity).GetComponent<ItemPrefab>();
            item.type = var.__name;  // let the kernel know who hold he's data; 
            item.SetStartThrowingPos(throwPos.position);
            item.rb.AddForce(throwDirection.forward * (CharacterInput._characterInput.throwKeyHoldTime / (Mathf.Abs(var.data.itemWeight) + 1)), ForceMode.Impulse);
        }
        public void OnDisable()
        {
        }
    }
}
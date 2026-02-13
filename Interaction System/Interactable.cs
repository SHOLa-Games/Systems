namespace Object.Interaction
{
    
    using Inputs;
    using UnityEngine;

    public enum InteractionType
    {
        Talk, Pick, Examine, Push
    }

    [RequireComponent(typeof(SphereCollider))]
    public abstract class Interactable : MonoBehaviour
    {
        public InteractionType interactionType { get; protected set ; }
        [Range(0.0f, 1f)] public float minInteractionDistance = .5f;
        private GameObject highlignt;
        public bool inventoryIsOpen => CharacterInput._characterInput.leukControler.Motion.ShowInventory.IsInProgress();
        //public bool canHighlight { get; set; } = true;
        public SphereCollider sphereCollide { get; private set; }
        public bool isInteracting { get; set; } // used for long interaction

        /// <summary>
        /// Call it Only when you need to use the sphere collider.
        /// </summary>
        protected void InitInteractable()
        {
            if (sphereCollide == null)
            {
                sphereCollide = GetComponent<SphereCollider>();
                sphereCollide.isTrigger = true;
            }
        }

        public virtual void Interact() { }

        /// <summary>
        /// Set the interaction distance of a interactable
        /// </summary>
        /// <param name="distance">The diistance between the object and the player</param>
        /// <returns></returns>
        public bool InteractionMinDistance(float distance)
        {
            return distance >= minInteractionDistance;
        }
        public virtual void Highlight() {if(highlignt) { highlignt.SetActive(true); } }  // Imaging if there is only one object for highlignting And it just pull to the position of the curratinteracble and activated
        public virtual void DisableHighlight() { if (highlignt) { highlignt.SetActive(false); }}
        public bool IsPlayer(Collider other)
        {
            return other.CompareTag("Player");
        }
        public void ActivatUIInput()
        {
            CharacterInput._characterInput.SwitchTo_UIControle();
        }
        public void ActivatGameplayInput()
        {
            CharacterInput._characterInput.SwitchTo_GamplayControle();
        }

    }

   
}

// Need IInteractable and InteractionType enum. 
// The concret class of IInteractable interface will define an enum named InteractionType and a method named Interact().
// The InteractionType enum will have the following values: InteractionStrategie, Pick, Examine, Open, Close, Push. Its use to know if its the player who drive the action.

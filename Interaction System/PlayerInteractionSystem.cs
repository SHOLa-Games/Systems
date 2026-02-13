using System.Collections.Generic;
using Inputs;
using Object.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utile;

namespace Player.Interactions
{
    public class PlayerInteractionSystem : MonoBehaviour
    {
        // i can let the player stor a list of all the currentNpc  he meet and use that data when InitDialogueEntryState() for a currentNpc .
        // Its better i think to get the concrit class not the Interface. so we can keep track of the object sotred in the list.

        [SerializeField] TextMeshProUGUI buttonText;
        [SerializeField] Button startTalkButton;
        [SerializeField] [HideInInspector] SphereCollider spherCol;
        private Interactable facedInteractable;
        public List<Interactable> interactableObjectsInRange = new List<Interactable>();
        [SerializeField][Range(0.95f, -0.95f)] float interactionFOV;

#if UNITY_EDITOR
        private void Awake()
        {
            if (spherCol == null)
                spherCol = GetComponent<SphereCollider>();
        }
#endif
        private void Start()
        {
            startTalkButton.onClick.AddListener(() => InteractWithFacedObject());
            HideInteractionButton();
        }

        private void OnTriggerEnter(Collider other)
        {
        }
        private void OnTriggerStay(Collider other)  
        {
            if (other.TryGetComponent(out Interactable i))
            {
                if (!interactableObjectsInRange.Contains(i))
                    interactableObjectsInRange.Add(i);
            }
                //interactableObjectsInRange.RemoveAll(x => x == null);
                InteractableDetectionStrategie();
        }
        private void OnTriggerExit(Collider other)
        {
            AddOrRemoveToInteractableObjectInRange(other);
            HideInteractionButton();
        }


        void InteractableDetectionStrategie()
        {
            foreach (var interactable in interactableObjectsInRange)
            {
                if(interactable.isInteracting) continue; 
                var data = interactable.transform;
                var interactableObjectDirection = (data.position - transform.position);
                interactableObjectDirection.y = 0;
                var dotProd = Vector3.Dot(transform.forward, interactableObjectDirection.normalized);

                if (dotProd >= interactionFOV && interactable.InteractionMinDistance(interactableObjectDirection.magnitude) && 
                    CanActivateInteractionButton())
                {
                    buttonText.text = interactable.interactionType.ToString();
                    ShowInteractionButton();
                    facedInteractable = interactable;
                    facedInteractable.Highlight();
                    continue;
                }
                else
                {
                    HideInteractionButton();
                    if(facedInteractable != null)
                        facedInteractable.DisableHighlight();
                    continue;
                }
            }
        }
        public void InteractWithFacedObject()
        {
            // I should use the if statement only if the interactio need a reactionType of the player
            // like pickup or talk but if its examine or push
            // i can just call the interact method without the need to check the reactionType
            // because the player dont have a reactionType for these interactions.
            // To avoid long Statements.
            if (facedInteractable != null)
            {
                // I thing .ToString() coppy the string i'll  need to check. 

                if (Match(InteractionType.Pick))
                {
                    PickUpBehavioure();
                    return;
                }if (Match(InteractionType.Talk))
                {
                    DefaultInteraction();
                }

            }
        }


        #region Player Interaction Behaviour 

        void DefaultInteraction()
        {
            facedInteractable.Interact();
            HideInteractionButton();
            if (facedInteractable != null)
                facedInteractable.DisableHighlight();
            RemoveToInteractableObjectInRange(facedInteractable);
            facedInteractable = null;
        }
        void PickUpBehavioure()
        {
            facedInteractable.Interact();
            if (interactableObjectsInRange.Count == 1)
            {
                HideInteractionButton();
                RemoveToInteractableObjectInRange(facedInteractable);
                facedInteractable = null;   
                return;
            }
                RemoveToInteractableObjectInRange(facedInteractable);

        }
        #endregion

        #region Helper 
        public void AddOrRemoveToInteractableObjectInRange(Collider other)
        { 
           // if (!IsInteractable(other)) return;

            if (other.TryGetComponent(out Interactable i))
            {
                if (!interactableObjectsInRange.Contains(i))
                    interactableObjectsInRange.Add(i);

                else if (interactableObjectsInRange.Contains(i))
                    RemoveToInteractableObjectInRange(i);
            }
        }

        /// <param name="type"></param>
        /// <returns>Return true if the faced interactableObject's type matches the parametter type</returns>
        private bool Match(InteractionType type)
        {
            if (facedInteractable == null) return false;
            return facedInteractable.interactionType == type;
        }
        private bool CanActivateInteractionButton()
        {
            return !CharacterInput._characterInput.leukControler.Motion.ShowInventory.IsInProgress() &&
                !CharacterInput._characterInput.leukControler.Motion.Pause.IsInProgress() &&
                !HardAccessInstances.Leuk().isRolling;
        }
        public void RemoveToInteractableObjectInRange(Interactable i)
        {
            interactableObjectsInRange.Remove(i);
        }
      
        public void ShowInteractionButton()
        {
            startTalkButton.Select();
            startTalkButton.gameObject.SetActive(true);

            HardAccessInstances.EvetSystem().SetSelectedGameObject(startTalkButton.gameObject);
        }
        public void HideInteractionButton()
        {
            startTalkButton.gameObject.SetActive(false);
            HardAccessInstances.EvetSystem().SetSelectedGameObject(null);
        }
        #endregion  

        private void OnDisable()
        {
            startTalkButton.onClick.RemoveListener(() => InteractWithFacedObject());
        }

    }
}


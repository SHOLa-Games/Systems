namespace Interaction.Character
{
    using _UI.DialogueManager;
    using Interaction.Character.DialogueData;
    using UnityEngine;
    using Object.Interaction;



    public class NPC : Interactable
    {
        [SerializeField] public NpcDialogueData npcDialogueData;
        public bool meetPlayer { get; private set; } = false;

        private void Awake()
        {
            InitInteractable();
            npcDialogueData.Initialize(transform);
        }

        private void Start()
        {
            interactionType = InteractionType.Talk;
        }

        private void OnTriggerEnter(Collider other)  // No check because am uding collider layer to make sure that only the player can trigger it
        {
            npcDialogueData.InitDialogueEntryState();
        }


        private void OnTriggerExit(Collider other)
        {
        
        }

        public override void Interact()
        {
            ActivatUIInput();
            DialogueUIManager._dialogueManager.SwitcheCamera();
            DialogueUIManager._dialogueManager.action = Talk;
            DialogueUIManager._dialogueManager.ShowNPCName(npcDialogueData.npcName);
            DialogueUIManager._dialogueManager.ShownDialogueLine(NextNpcDialogueLine());
            DialogueUIManager._dialogueManager.ShowDialoguePanel();
            isInteracting = true;
        }

        private void Talk()
        {
            var lineToDisplay = NextNpcDialogueLine();
            if (lineToDisplay != "")
            {
                DialogueUIManager._dialogueManager.ShownDialogueLine(lineToDisplay);
            }
            else
            {
                ActivatGameplayInput();
                DialogueUIManager._dialogueManager.SwitcheCamera();
                DialogueUIManager._dialogueManager.HideDialoguePanel();
                isInteracting = false;
            }
        }

        public string NextNpcDialogueLine()
        {
            return npcDialogueData.GetDialogueLine();
        }
    }
}

namespace _UI.DialogueManager
{
    using System;
    using TMPro;
    using Unity.Cinemachine;
    using UnityEngine;
    using UnityEngine.UI;
    using Utile;

    // The selectable class insid UnityEngine.UI
    // is the base class for all the UI element that can be selected.
    // so its better to use it as a base class for the button instead of using the button class directly.
    // because if i want to change the button to another type of button i will not need to change the code in the dialogue manager.
    // Whatch tutorial about the selectable class in unity to understand it more.
    public class DialogueUIManager : MonoBehaviour
    {
        public static DialogueUIManager _dialogueManager;

        [SerializeField] GameObject dialoguePanel;
        [SerializeField] Button continueTalkButton;
        [SerializeField] TextMeshProUGUI textToShow;
        [SerializeField] TextMeshProUGUI npcName;
        [SerializeField] CinemachineCamera dialogueCam;

        public Action action { get; set; }

        private void Awake()
        {
            _dialogueManager = this;
        }
        private void Start()
        {
            continueTalkButton.onClick.AddListener(() => Talke());
            dialogueCam.Priority.Enabled = false;
            HideDialoguePanel();
        }

        public void Talke()
        {
            action();
            // call the next line in the dialogue system and show it in the textToShow
        }

        public void ShownDialogueLine(string line)
        {
            textToShow.text = line;
            continueTalkButton.Select();
        }
        public void ShowNPCName(string name)
        {
            npcName.text = name;
        }
        public void ShowDialoguePanel()
        {
            dialoguePanel.SetActive(true);
        }
        public void HideDialoguePanel()
        {
            dialoguePanel.SetActive(false);
        }
        public void SwitcheCamera()
        {
            dialogueCam.Priority.Enabled = !dialogueCam.Priority.Enabled;
        }

        private void OnDisable()
        {
            continueTalkButton.onClick.RemoveListener(() => Talke());

        }
    }
}

namespace Interaction.Character.DialogueData
{
    using UnityEngine;
    using System.Collections.Generic;
    using Ink.Runtime;
    using System;
    using Interaction.Character;
    using UnityEngine.Playables;
    using Unity.VisualScripting;
    

    [CreateAssetMenu(fileName = "NpcDialogueData", menuName = "NpcDialogueData /Dialogue", order = 1)]
    public class NpcDialogueData : ScriptableObject, ISerializationCallbackReceiver
    {
        public string npcName { get; private set; } = "Dummy";
        [SerializeField] TextAsset dialogueTextFile;
        [SerializeField] string mainDialogue = "Main";
        [SerializeField] string lastDialogue = "Last";
        [SerializeField] public MiddleDialogueCameraMovement middleDialogueCameraMovement;
        //[SerializeField] public List<DialogueCondition> dialogueTree;
        public bool taskDone {  get; set; }

        public Story story { get; private set; }


        /// <summary>
        /// Called in awake
        /// </summary>
        public void Initialize(Transform t)
        {
            story = new Story(dialogueTextFile.text);
            story.ChoosePathString(mainDialogue);
            taskDone = false;
            InitNpcCinematicStuff(t);
        }



        // I need to chesk if player already triggered a conditionaleKnote.
        // I way i cheak it the knot can only be triggered once
        public void InitDialogueEntryState() 
        {
             if (taskDone)
                    story.ChoosePathString(lastDialogue);
                else
                    story.ChoosePathString(mainDialogue);
        }

        public string GetDialogueLine()
        {
            if (story.canContinue)
            {
                var nextLine = story.Continue();
                foreach (var tag in story.currentTags)
                {
                    if (tag == "PlayOnShotCinematic")
                    {
                        var cinematicIndex = (int)story.variablesState["cinematicIndex"];
                        middleDialogueCameraMovement.PlayOnSHotCinematic(cinematicIndex);
                    }
                    else if (tag == "#ExitOnShotCinematic")
                    {
                        middleDialogueCameraMovement.ExitOnSHoCinematic();
                    }
                }
                return nextLine;
            }else
            {
                
                story.ChoosePathString(lastDialogue);

                taskDone = true;
                return "";
            }
        }

        public void InitNpcCinematicStuff(Transform t)
        {
            middleDialogueCameraMovement.cinematiquePlayer = t.GetComponent<PlayableDirector>();

            if (middleDialogueCameraMovement.cinematiquePlayer == null)
            {
                middleDialogueCameraMovement.cinematiquePlayer = t.AddComponent<PlayableDirector>();

                Debug.LogWarning("No PlayableDirector assigned to play the cinematic. A new has beed created and assigned");
            }
        }
        public void UnLoadDialogue()
        {
            story.UnbindExternalFunction("PlayCinematique");
        }

        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
        }
    }

    [Serializable]
    public class MiddleDialogueCameraMovement
    {
        [Header("Settings")]
        public PlayableDirector cinematiquePlayer {  get; set; }

        [Tooltip("List of cinematics to play during the middle of a dialogue." +
            "The cinmatique that will play is define in the ink file variable 'cinematicIndex'")]
        public List<PlayableAsset> cinematics;

        [Header("Debug")]
        [Tooltip("Show the value of the 'cinematicIndex' witch represent the current cinematic playing io palyed")]
        public int currentIndex;

        public void PlayOnSHotCinematic(int index)
        {
            

            if (cinematics.Count <= index) 
                throw new Exception($"Cinematic not found at the '{cinematiquePlayer.transform.name}' 'NpcDialogueData '.");

            var cinematicToPlay = cinematics[index];
            
            cinematiquePlayer.playableAsset = cinematicToPlay;
            cinematiquePlayer.Play();
        }

        public void ExitOnSHoCinematic()
        {
            if (cinematiquePlayer == null)
                throw new Exception("No PlayableDirector assigned to play the cinematic.");

            cinematiquePlayer.Stop();
            cinematiquePlayer.time = 0;

        }

        public void OnDisable()
        {
        }
    }

    

    [Serializable]
    public class DialogueCondition
    {
        public List<GameObject> npcToBeAwearOf;
        //public NPCState conditionToMet; it was a enum
        public string dialogueKnot;
        [SerializeField] public List<NPC> npcs { set; get; }
        public bool triggered { get; set; } = false;
    }
}

namespace MessageSystem.Hint
{
    using UnityEngine;
    using EventType = LeukEventSystem.EventType;
    using Utile;

    [RequireComponent(typeof(BoxCollider))]
    public class HintCollector : MonoBehaviour
    {
        [SerializeField]
        float additionalDisplayTime;

        [SerializeField]
        string hintToDisplay;

        bool showne; 
        private void OnTriggerEnter(Collider other)
        {
            if (showne == false)
            {
                if (!other.CompareTag("Player")) return;
                HardAccessInstances.hintManager_.Queue(hintToDisplay, additionalDisplayTime);  // pass the hint to display
                showne = true;
            }
        }
    }
}

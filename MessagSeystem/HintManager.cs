



namespace MessageSystem.Hint
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class HintManager : MonoBehaviour
    {
        private Queue<string> hints;

        const float displayTime = 3;
        float addisionalDisplayTime;


        bool allHintDisplayed = true;
        private void Awake()
        {
            hints = new Queue<string>();
        }

        private void Start()
        {
        }


        /// <summary>
        /// Queue a hint to display and try to restarte the coroutine to display hints
        /// </summary>
        /// <param name="hint"></param>
        public void Queue(string hint, float displayeTime)
        {
            addisionalDisplayTime = displayeTime;
            hints.Enqueue(hint);
            StartToDisplay();
        }

        void StartToDisplay()
        {
            if(allHintDisplayed)
            StartCoroutine(DisplayHint());
        }
        IEnumerator DisplayHint()
        {
            allHintDisplayed = false;
            while(hints.Count > 0)
            {
                var hint = hints.Dequeue();
                DisplayHint(hint);
                yield return new WaitForSeconds(displayTime + addisionalDisplayTime);
            }

            ClearHintDisplayer();  // May be useless
            allHintDisplayed = true;
        }

        void ClearHintDisplayer()
        {
            MUIDisplayer.Clear();
        }
        void DisplayHint(string hint)
        {
            MUIDisplayer.Display(hint);
        }

    }
}

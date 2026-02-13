


namespace MessageSystem
{
    using UnityEngine;
    using TMPro;

    public class MUIDisplayer : MonoBehaviour
    {
        [SerializeField]
        static TextMeshProUGUI uiTextElement;

        private void Awake()
        {
            uiTextElement = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        }

        public static void Display(string message)
        {
            uiTextElement.text = message;
        }

        public static void Clear()
        {
            uiTextElement.text = "";
        }
    }
}

namespace _Collectable
{
    using System.Text.RegularExpressions;
    using UnityEngine;

    [CreateAssetMenu(fileName = "Collectable", menuName = "Collectable/DialogueData", order = 1)]
    public class ColectableData : ScriptableObject
    {
        public ItemName _name;
        [Tooltip("The image to desplay on the UI ")]
        public Sprite icon;
        [Tooltip("The description of the item ")]
        public string description;
        [Tooltip("The weight of the item. It enfluences the throw distance")]
        public float itemWeight;

        [HideInInspector] [SerializeField] public string itemName { get; private set; }

        [Header("The settings bellow concern the prefabe of the item. \n The object that will be created when the player throw")]
        [Tooltip("The object To Spown in the scene ")]
        public GameObject Prefabe;  // typeof Kernel
        public FruteEffectOnEat fruteEffectOnEat;


        private void OnValidate()
        {
            string rawName = _name.ToString();
            itemName = Regex.Replace(rawName, "([a-z])([A-Z])", "$1 $2");
        }

    }

    [System.Serializable]
    public struct FruteEffectOnEat
    {
        [Tooltip("This value will always be positive when it's applyed. Even if you set it negative")]
        public float amount;
        [Tooltip(" With ability of leuk the amout set should affect ")]
        public EffectAbility effetType;
    }

    public enum EffectAbility
    {
        ReduceHealth,
        AddHealth, 
        ReduceSpeed, 
        AddSpeed,

    }
}

namespace _Collectable.Item
{
    using IInterfaces;
    using UnityEngine;
    using System;
    using Managers; 
    using Utile; 
    using HealthSystem; 

    /// <summary>
    /// Stored in an inventory and only holde data related to the item
    /// </summary>
    public class ColectableItemStorage : MonoBehaviour, IItem
    {
        [SerializeField]
        ItemVariables _variables;
        public int amountCollected { get; set; }

        public ItemVariables variables { get { return _variables; } }
    
        public void Throw()  // maybe the use will juste return the prefabe to spown
        {
            // Need To Integrate a factoryFor creating onject
            //Instantiate(variables.data.Prefabe, new Vector3(0,10,0), Quaternion.identity);   

            ThrowManager._throwManager.CreatAndThrow(variables);
        }

        /// <summary>
        /// Consumes food to restore health, with an optional bonus amount.
        /// </summary>
        /// <param name="bonusAMount">An optional bonus amount of health to restore. Defaults to 0.</param>
        /// <returns>The total health amount after consuming the food.</returns>
        public void Eat()
        {
            Debug.Log("Eaten frute ");
            if (_variables.data.fruteEffectOnEat.effetType == EffectAbility.AddHealth)
            {
                var leukHealth = HardAccessInstances.LeukHealth();
                if (leukHealth != null)
                {
                    leukHealth.Heal(Mathf.Abs(_variables.data.fruteEffectOnEat.amount));
                }
            }
            if (_variables.data.fruteEffectOnEat.effetType == EffectAbility.ReduceHealth)
            {
                var leukHealth = HardAccessInstances.LeukHealth();
                if (leukHealth != null)
                {
                    leukHealth.Damage(Mathf.Abs(_variables.data.fruteEffectOnEat.amount));
                }
            }
           /* if (_variables.data.fruteEffect.effetType == EffectAbility.ReduceSpeed)
            {
                if ()
                {
                }
            }
            if (_variables.data.fruteEffect.effetType == EffectAbility.AddSpeed)
            {
                if ()
                {
                }
            }*/
        }
    }


    [Serializable]
    public struct ItemVariables
    {
       /* [SerializeField]
        ItemName _type;*/

        [SerializeField]
        ColectableData _data;
        public ColectableData data { get { return _data; } }
        public ItemName __name { get { return _data._name; } }  // Used as a key 
        public string itemNameToDisplay { get { return _data.itemName; } }   // Used as a key 
    }
}

namespace IInterfaces
{
    using _Collectable.Item;
    using UnityEngine;

    public interface IItem
    {
        public int amountCollected { get; set; }
        public ItemVariables variables { get; }

        public void Throw();
        public void Eat();

    }

    public interface IDamagable
    {
        /// <summary>
        /// Deal damage or return the player current health 
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public float Damage(float amount = 0);
        public float Heal(float healAmount = 0);
    }

    public interface Killable
    {
        public void Kille();
    }

    public interface IDisplayable
    {
        public float AmountToDisplay();
    }


    public interface ICunObject
    {
        public float Increase(float amount = 0);
        public float Reduce(float healAmount = 0);
    }

    public interface UseWay
    {

    }
}


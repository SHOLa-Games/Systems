namespace LeukEventSystem
{
    using UnityEngine;
    using System.Collections.Generic;

    using System;

    public enum EventType
    {
        QueuHint
    }

    public class Events : MonoBehaviour
    {

        private Dictionary<string, Action> allEvents;

        private void Awake()
        {
            allEvents = new Dictionary<string, Action>();
        }

        private bool EventAlreadyRegistrer(string type)
        {
             return allEvents.ContainsKey(type);
        }

        /// <summary>
        /// Registrer a new event 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="action"></param>
        /// <returns>Return true if the event succesfully registred</returns>
        public bool Register(string type, Action action)
        {
            if (EventAlreadyRegistrer(type) == false)
            {
                allEvents[type] = action;
                return true;
            }
            return false;
        }


        /// <summary>
        /// Fire action 
        /// </summary>
        /// <param name="actionTypeTofire">Action type to fire</param>
        /// <returns></returns>
        public bool FireEvent(string actionTypeTofire)
        {
            if (allEvents.TryGetValue(actionTypeTofire, out Action action))
            {
                action?.Invoke();
                return true;
            }
            return false;
        }
    }
}
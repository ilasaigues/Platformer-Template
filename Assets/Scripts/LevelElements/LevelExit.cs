
using System;
using UnityEngine;
using Zenject;
using Game.Player;
namespace Game.LevelElements
{
    public class LevelExit : MonoBehaviour
    {
        public event Action<PlayerController> OnExitTriggered;

        bool triggered = false;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!triggered && other.GetComponent<PlayerController>() is PlayerController traveller)
            {
                triggered = true;
                traveller.TravellingLevel = true;
                OnExitTriggered(traveller);
            }
        }
    }
}
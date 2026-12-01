using System;
using Game.Player;
using UnityEngine;

public class WorldExit : MonoBehaviour
{
    public event Action<PlayerController> OnWorldExitTriggered;

    bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!triggered && other.GetComponent<PlayerController>() is PlayerController traveller)
        {
            triggered = true;
            OnWorldExitTriggered(traveller);
        }
    }
}

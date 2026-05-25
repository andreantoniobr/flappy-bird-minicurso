using System;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    public static event Action PlayerCollisionEvent;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // é player?
        if (IsPlayer(collision))
        {
            PlayerCollisionEvent?.Invoke();
            
        }        
    }

    private bool IsPlayer(Collider2D collision)
    {
        if (collision && collision.GetComponent<PlayerController>())
        {
            return true;
        }

        return false;
    }
}

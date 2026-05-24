using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float gravity = 20f;
    [SerializeField] private float speed = 6f;
    [SerializeField] private float flapStrength = 10f;

    private float verticalVelocity = 0f;

    void Update()
    {        
        Vector3 currentPosition = transform.position;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            verticalVelocity = flapStrength; 
        }

        // Aplica gravidade na velocidade
        verticalVelocity -= gravity * Time.deltaTime;

        currentPosition.y += verticalVelocity * Time.deltaTime;
        currentPosition.x += speed * Time.deltaTime;

        transform.position = currentPosition; 
    }
}
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float gravity = 20f;
    [SerializeField] private float speed = 6f;
    [SerializeField] private float flapStrength = 10f;

    public static event Action PlayerFlapEvent;
    public static event Action PlayerDeathEvent;

    private bool isDead = false;

    private float verticalVelocity = 0f;

    private void Awake()
    {
        CollisionDetector.PlayerCollisionEvent += OnDeath;
    }

    void Update()
    {  
        Vector3 currentPosition = transform.position;

        if (!isDead && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            verticalVelocity = flapStrength; 
            PlayerFlapEvent?.Invoke();
        }

        // Aplica gravidade na velocidade
        verticalVelocity -= gravity * Time.deltaTime;

        currentPosition.y += verticalVelocity * Time.deltaTime;
        currentPosition.x += speed * Time.deltaTime;

        transform.position = currentPosition; 
    }

    private void OnDeath()
    {
        if (!isDead)
        {
            isDead = true;
            PlayerDeathEvent?.Invoke();
            Debug.Log("Morte do player");
        } 
    }
}
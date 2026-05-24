using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float gravity = 9.8f;
    [SerializeField] private float speed = 6f;

    void Update()
    {        
        Vector3 currentPosition = transform.position;
        currentPosition.y -= gravity * Time.deltaTime;
        currentPosition.x += speed * Time.deltaTime;
        transform.position = currentPosition;
    }
}
using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float gravity = 9.8f;

    void Update()
    {        
        Vector3 currentPosition = transform.position;
        currentPosition.y -= gravity * Time.deltaTime;
        transform.position = currentPosition;
    }
}
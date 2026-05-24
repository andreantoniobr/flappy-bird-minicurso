using UnityEngine;

public class FollowPlayerController : MonoBehaviour
{
    [SerializeField] private Transform target;

    // Update is called once per frame
    void LateUpdate()
    {
        // Pega posição atual desse objeto
        Vector3 currentPosition = transform.position;

        // Atribui  posição X a mesma posição X do target
        currentPosition.x = target.transform.position.x;

        // Atribui ao objeto a posição calculada
        transform.position = currentPosition;        
    }
}

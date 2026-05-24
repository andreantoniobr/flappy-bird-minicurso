using UnityEngine;

public class PlayerAudioController : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip flapAudioClip;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        // Inscrição no evento de Flap
        PlayerController.FlapEvent += Flap;
    }

    private void Flap()
    {
        audioSource.PlayOneShot(flapAudioClip);
    }
}

using UnityEngine;

public class PlayerAudioController : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip flapAudioClip;
    [SerializeField] private AudioClip deathAudioClip;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        // Inscrição no evento de Flap
        PlayerController.PlayerFlapEvent += OnFlap;
        PlayerController.PlayerDeathEvent += OnDeath;
    }

    private void OnFlap()
    {
        audioSource.PlayOneShot(flapAudioClip);
    }

    private void OnDeath()
    {
        audioSource.PlayOneShot(deathAudioClip);
    }
}

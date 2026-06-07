using UnityEngine;

public class DragonFire : MonoBehaviour
{
    private Animator animator;
    private AudioSource audioSource;

    [SerializeField] private AudioClip fireSound;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    public void BreatheFire()
    {
        animator.SetTrigger("Fire");

        if (fireSound != null)
        {
            audioSource.PlayOneShot(fireSound);
        }
    }
}
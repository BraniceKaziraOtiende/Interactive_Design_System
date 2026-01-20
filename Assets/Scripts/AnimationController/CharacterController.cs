using UnityEngine;

public class CharacterController : MonoBehaviour
{
    [Header("Animation")]
    private Animator animator;
    public int animIndex = 0;
    public bool isActive = false;

    [Header("Audio - Match Animation Count")]
    [Tooltip("Drag 2 audio clips (one for each dance animation)")]
    public AudioClip[] danceSounds = new AudioClip[2]; // ← CHANGED TO 2
    private AudioSource audioSrc;

    [Header("Animation Count")]
    [Tooltip("How many dance animations does this character have?")]
    public int totalAnimations = 2; // ← SET TO 2

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError($"[{gameObject.name}] Animator component missing!");
        }

        audioSrc = gameObject.AddComponent<AudioSource>();
        audioSrc.playOnAwake = false;
        audioSrc.loop = false;

        RouteToAudioMixer();
    }

    public void CycleAnimation()
    {
        if (!isActive)
        {
            return;
        }

        // Cycle through available animations (0, 1 for 2 animations)
        animIndex = (animIndex + 1) % totalAnimations; // ← Uses totalAnimations

        // Trigger animation
        animator.SetInteger("animationIndex", animIndex);
        animator.SetBool("isDancing", true);

        // Play corresponding sound
        if (danceSounds != null && animIndex < danceSounds.Length && danceSounds[animIndex] != null)
        {
            if (audioSrc.isPlaying)
            {
                audioSrc.Stop();
            }

            audioSrc.clip = danceSounds[animIndex];
            audioSrc.Play();

            Debug.Log($"[{gameObject.name}] Animation {animIndex} - Playing sound");
        }
        else
        {
            Debug.LogWarning($"[{gameObject.name}] No sound for animation {animIndex}");
        }
    }

    public void SetIdle()
    {
        if (animator != null)
        {
            animator.SetBool("isDancing", false);
            animator.SetInteger("animationIndex", 0);
        }

        StopAudio();
    }

    public void StopAudio()
    {
        if (audioSrc != null)
        {
            audioSrc.Stop();
            audioSrc.clip = null;
        }
    }

    private void RouteToAudioMixer()
    {
        if (AudioManager.Instance == null) return;
        if (AudioManager.Instance.mainMixer == null) return;

        var sfxGroups = AudioManager.Instance.mainMixer.FindMatchingGroups("SFX");
        if (sfxGroups != null && sfxGroups.Length > 0)
        {
            audioSrc.outputAudioMixerGroup = sfxGroups[0];
        }
    }
}
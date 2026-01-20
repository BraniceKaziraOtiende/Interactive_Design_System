using UnityEngine;

public class CharacterController : MonoBehaviour
{
    private Animator animator;
    public AudioClip[] danceSounds = new AudioClip[3]; // Drag SFX in Inspector for this character

    private AudioSource audioSrc;
    public int animIndex = 0;
    public bool isActive = false;

    void Awake()
    {
        // Get Animator
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError($"Animator component missing on {gameObject.name}!");
        }

        // Create AudioSource for this character's dance SFX
        audioSrc = gameObject.AddComponent<AudioSource>();
        audioSrc.playOnAwake = false;

        // ────────────────────────────────────────────────
        // SAFE AUDIO MIXER ROUTING 
        // ────────────────────────────────────────────────
        if (AudioManager.Instance == null)
        {
            Debug.LogWarning($"[{gameObject.name}] AudioManager.Instance is null – SFX not routed to mixer");
        }
        else if (AudioManager.Instance.mainMixer == null)
        {
            Debug.LogWarning($"[{gameObject.name}] AudioManager.mainMixer is not assigned in Inspector – SFX not routed");
        }
        else
        {
            var sfxGroups = AudioManager.Instance.mainMixer.FindMatchingGroups("SFX");

            if (sfxGroups != null && sfxGroups.Length > 0)
            {
                audioSrc.outputAudioMixerGroup = sfxGroups[0];
                Debug.Log($"[{gameObject.name}] Successfully routed SFX to mixer group");
            }
            else
            {
                Debug.LogWarning($"[{gameObject.name}] No 'SFX' group found in mixer – using default output");
            }
        }
    }

    public void CycleAnimation()
    {
        if (!isActive)
        {
            // Debug.Log($"{gameObject.name} is not active – ignoring Spacebar");
            return;
        }

        animIndex = (animIndex + 1) % 3;
        animator.SetInteger("animationIndex", animIndex);
        animator.SetBool("isDancing", true);

        if (danceSounds[animIndex] != null && audioSrc != null)
        {
            audioSrc.PlayOneShot(danceSounds[animIndex]);
            Debug.Log($"[{gameObject.name}] Playing dance sound {animIndex}");
        }
    }

    public void SetIdle()
    {
        animator.SetBool("isDancing", false);
        if (audioSrc != null)
        {
            audioSrc.Stop();
        }
    }
}
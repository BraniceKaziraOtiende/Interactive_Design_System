using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Assign in Inspector")]
    [Tooltip("Drag your AudioMixer asset here (required for volume control)")]
    public AudioMixer mainMixer;

    [Tooltip("Drag your background music clip here (looping song)")]
    public AudioClip backgroundMusicClip;

    [SerializeField]
    private AudioSource musicSource; // reference - will auto-create if missing

    private void Awake()
    {
        // Singleton pattern – make sure only one exists and survives scene changes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[AudioManager] Singleton created and set to DontDestroyOnLoad");
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Create or get AudioSource for background music
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            Debug.Log("[AudioManager] Created new AudioSource component");
        }

        // Safety: check if we have a mixer assigned
        if (mainMixer == null)
        {
            Debug.LogError("[AudioManager] mainMixer is NOT assigned in Inspector! " +
                           "Drag your AudioMixer asset into this field.");
        }
        else
        {
            // Try to route to "Music" group (or change name to match your mixer)
            AudioMixerGroup[] musicGroups = mainMixer.FindMatchingGroups("Music");

            if (musicGroups != null && musicGroups.Length > 0)
            {
                musicSource.outputAudioMixerGroup = musicGroups[0];
                Debug.Log("[AudioManager] Background music routed to 'Music' group successfully");
            }
            else
            {
                Debug.LogWarning("[AudioManager] No group named 'Music' found in mixer. " +
                                 "Using default output. Check mixer group names.");
            }
        }

        // Set up the clip and play (with safety check)
        if (backgroundMusicClip != null)
        {
            musicSource.clip = backgroundMusicClip;
            musicSource.loop = true;
            musicSource.playOnAwake = false; // we control Play() manually
            musicSource.Play();
            Debug.Log("[AudioManager] Background music started playing");
        }
        else
        {
            Debug.LogWarning("[AudioManager] No backgroundMusicClip assigned – no music will play");
        }
    }

    // Optional: public methods for volume control from UI (call from your settings script)
    public void SetMusicVolume(float normalizedValue) // 0.0 to 1.0
    {
        if (mainMixer == null) return;

        float dB = normalizedValue <= 0.001f ? -80f : Mathf.Log10(normalizedValue) * 20f;
        mainMixer.SetFloat("MusicVolume", dB); // change "MusicVolume" to your exposed parameter name
    }

    public void SetMasterVolume(float normalizedValue)
    {
        if (mainMixer == null) return;

        float dB = normalizedValue <= 0.001f ? -80f : Mathf.Log10(normalizedValue) * 20f;
        mainMixer.SetFloat("MasterVolume", dB); // change to your exposed parameter
    }

    public void ToggleMute(bool mute)
    {
        if (mainMixer == null) return;

        mainMixer.SetFloat("MasterVolume", mute ? -80f : 0f);
    }
}
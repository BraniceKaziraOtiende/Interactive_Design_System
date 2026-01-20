using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Mixer")]
    public AudioMixer mainMixer;

    [Header("Audio Sources")]
    public AudioSource backgroundMusicSource;
    public AudioSource sfxSource;

    [Header("Default Music")]
    public AudioClip openingSceneMusic;

    private void Awake()
    {
        // Singleton pattern with DontDestroyOnLoad
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("✓ AudioManager initialized");

            InitializeAudioSources();
        }
        else
        {
            Debug.LogWarning("Duplicate AudioManager destroyed");
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // Play opening scene music if available
        if (openingSceneMusic != null)
        {
            PlayBackgroundMusic(openingSceneMusic);
        }
    }

    /// <summary>
    /// Initializes audio sources if they don't exist
    /// </summary>
    private void InitializeAudioSources()
    {
        // Background Music Source
        if (backgroundMusicSource == null)
        {
            backgroundMusicSource = gameObject.AddComponent<AudioSource>();
            backgroundMusicSource.loop = true;
            backgroundMusicSource.playOnAwake = false;
            Debug.Log("Background music AudioSource created");
        }

        // SFX Source (optional, for UI sounds etc.)
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            Debug.Log("SFX AudioSource created");
        }

        // Route to mixer groups if available
        if (mainMixer != null)
        {
            var musicGroups = mainMixer.FindMatchingGroups("Music");
            if (musicGroups != null && musicGroups.Length > 0)
            {
                backgroundMusicSource.outputAudioMixerGroup = musicGroups[0];
            }

            var sfxGroups = mainMixer.FindMatchingGroups("SFX");
            if (sfxGroups != null && sfxGroups.Length > 0)
            {
                sfxSource.outputAudioMixerGroup = sfxGroups[0];
            }
        }
    }

    /// <summary>
    /// Plays background music. Stops current music if different clip.
    /// </summary>
    public void PlayBackgroundMusic(AudioClip clip)
    {
        if (backgroundMusicSource == null || clip == null)
        {
            Debug.LogWarning("Cannot play background music - source or clip is null");
            return;
        }

        // Don't restart if already playing this clip
        if (backgroundMusicSource.clip == clip && backgroundMusicSource.isPlaying)
        {
            Debug.Log("Background music already playing: " + clip.name);
            return;
        }

        backgroundMusicSource.Stop();
        backgroundMusicSource.clip = clip;
        backgroundMusicSource.Play();
        Debug.Log("Playing background music: " + clip.name);
    }

    /// <summary>
    /// Stops background music completely
    /// </summary>
    public void StopBackgroundMusic()
    {
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.Stop();
            backgroundMusicSource.clip = null;
            Debug.Log("Background music stopped");
        }
    }

    /// <summary>
    /// Sets background music volume (0.0 to 1.0)
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.volume = Mathf.Clamp01(volume);
        }
    }

    /// <summary>
    /// Sets SFX volume via mixer (if available) or direct volume
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        if (mainMixer != null)
        {
            // Convert 0-1 to decibels (-80 to 0)
            float db = volume > 0 ? Mathf.Log10(volume) * 20 : -80f;
            mainMixer.SetFloat("SFXVolume", db);
        }
        else if (sfxSource != null)
        {
            sfxSource.volume = Mathf.Clamp01(volume);
        }
    }

    /// <summary>
    /// Mutes or unmutes all audio
    /// </summary>
    public void SetMuteAll(bool muted)
    {
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.mute = muted;
        }

        if (sfxSource != null)
        {
            sfxSource.mute = muted;
        }

        Debug.Log($"Audio muted: {muted}");
    }

    /// <summary>
    /// Plays a one-shot SFX (UI sounds, etc.)
    /// </summary>
    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    /// <summary>
    /// Toggles background music pause/play
    /// </summary>
    public void ToggleBackgroundMusic()
    {
        if (backgroundMusicSource == null) return;

        if (backgroundMusicSource.isPlaying)
        {
            backgroundMusicSource.Pause();
            Debug.Log("Background music paused");
        }
        else
        {
            backgroundMusicSource.UnPause();
            Debug.Log("Background music resumed");
        }
    }
}

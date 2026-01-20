using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Settings UI References")]
    [Tooltip("Assign these ONLY in SettingsScene")]
    public Slider volumeSlider;
    public Toggle muteToggle;
    public Toggle backgroundMusicToggle;
    public Slider sfxVolumeSlider;

    [Header("Scene Transition")]
    [Tooltip("Optional: Canvas Group for fade effects")]
    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 1f;

    private void Start()
    {
        // Setup settings listeners if we're in SettingsScene
        SetupSettingsListeners();

        Debug.Log($"UIManager initialized in scene: {SceneManager.GetActiveScene().name}");
    }

    // ═══════════════════════════════════════════════════
    // SCENE TRANSITION METHODS (Call from buttons)
    // ═══════════════════════════════════════════════════

    /// <summary>
    /// Load Opening/Main Menu scene
    /// Call this from BACK buttons
    /// </summary>
    public void LoadOpeningScene()
    {
        Debug.Log("Loading OpeningScene...");

        // Optionally restart opening music
        if (AudioManager.Instance != null && AudioManager.Instance.openingSceneMusic != null)
        {
            AudioManager.Instance.PlayBackgroundMusic(AudioManager.Instance.openingSceneMusic);
        }

        SceneManager.LoadScene("OpeningScene");
    }

    /// <summary>
    /// Load Settings scene
    /// Call from SETTINGS button in OpeningScene
    /// </summary>
    public void LoadSettingsScene()
    {
        Debug.Log("Loading SettingsScene...");
        SceneManager.LoadScene("SettingsScene");
    }

    /// <summary>
    /// Load Character Dance scene
    /// Call from PLAY button in OpeningScene
    /// </summary>
    public void LoadCharacterDanceScene()
    {
        Debug.Log("Loading CharacterDance scene...");

        // CRITICAL: Stop opening scene music before loading dance scene
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopBackgroundMusic();
            Debug.Log("✓ Stopped opening scene background music");
        }

        SceneManager.LoadScene("CharacterDance");
    }

    /// <summary>
    /// Quit the application
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Quitting game...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ═══════════════════════════════════════════════════
    // SETTINGS FUNCTIONALITY
    // ═══════════════════════════════════════════════════

    /// <summary>
    /// Setup listeners for settings UI elements
    /// </summary>
    private void SetupSettingsListeners()
    {
        // Only setup if UI elements are assigned (i.e., we're in SettingsScene)

        if (volumeSlider != null)
        {
            // Load saved volume
            float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
            volumeSlider.value = savedVolume;

            // Add listener
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

            // Apply initial volume
            OnVolumeChanged(savedVolume);

            Debug.Log("✓ Volume slider listener added");
        }

        if (muteToggle != null)
        {
            // Load saved mute state
            bool isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;
            muteToggle.isOn = isMuted;

            // Add listener
            muteToggle.onValueChanged.AddListener(OnMuteToggled);

            // Apply initial state
            OnMuteToggled(isMuted);

            Debug.Log("✓ Mute toggle listener added");
        }

        if (backgroundMusicToggle != null)
        {
            // Load saved state
            bool bgEnabled = PlayerPrefs.GetInt("BackgroundMusicEnabled", 1) == 1;
            backgroundMusicToggle.isOn = bgEnabled;

            // Add listener
            backgroundMusicToggle.onValueChanged.AddListener(OnBackgroundMusicToggled);

            Debug.Log("✓ Background music toggle listener added");
        }

        if (sfxVolumeSlider != null)
        {
            // Load saved SFX volume
            float savedSFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
            sfxVolumeSlider.value = savedSFXVolume;

            // Add listener
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);

            // Apply initial volume
            OnSFXVolumeChanged(savedSFXVolume);

            Debug.Log("✓ SFX volume slider listener added");
        }
    }

    /// <summary>
    /// Called when volume slider changes
    /// </summary>
    private void OnVolumeChanged(float value)
    {
        Debug.Log($"Volume changed to: {value}");

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(value);
        }
        else
        {
            Debug.LogWarning("AudioManager.Instance is null - cannot change volume");
        }

        // Save the setting
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Called when mute toggle changes
    /// </summary>
    private void OnMuteToggled(bool isMuted)
    {
        Debug.Log($"Mute toggled: {isMuted}");

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMuteAll(isMuted);
        }
        else
        {
            // Fallback: Use Unity's AudioListener
            AudioListener.volume = isMuted ? 0f : 1f;
            Debug.LogWarning("Using AudioListener.volume as fallback");
        }

        // Save the setting
        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Called when background music toggle changes
    /// </summary>
    private void OnBackgroundMusicToggled(bool isEnabled)
    {
        Debug.Log($"Background music toggled: {isEnabled}");

        if (AudioManager.Instance != null)
        {
            if (isEnabled)
            {
                // Play opening scene music if available
                if (AudioManager.Instance.openingSceneMusic != null)
                {
                    AudioManager.Instance.PlayBackgroundMusic(AudioManager.Instance.openingSceneMusic);
                }
            }
            else
            {
                AudioManager.Instance.StopBackgroundMusic();
            }
        }

        PlayerPrefs.SetInt("BackgroundMusicEnabled", isEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Called when SFX volume slider changes
    /// </summary>
    private void OnSFXVolumeChanged(float value)
    {
        Debug.Log($"SFX volume changed to: {value}");

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(value);
        }

        PlayerPrefs.SetFloat("SFXVolume", value);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Reset all settings to default values
    /// Can be called from a "Reset" button
    /// </summary>
    public void ResetSettings()
    {
        Debug.Log("Resetting all settings to defaults...");

        if (volumeSlider != null) volumeSlider.value = 1f;
        if (muteToggle != null) muteToggle.isOn = false;
        if (backgroundMusicToggle != null) backgroundMusicToggle.isOn = true;
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = 1f;

        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Debug.Log("✓ Settings reset complete");
    }

    // ═══════════════════════════════════════════════════
    // CLEANUP
    // ═══════════════════════════════════════════════════

    private void OnDestroy()
    {
        // Remove listeners to prevent memory leaks
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);

        if (muteToggle != null)
            muteToggle.onValueChanged.RemoveListener(OnMuteToggled);

        if (backgroundMusicToggle != null)
            backgroundMusicToggle.onValueChanged.RemoveListener(OnBackgroundMusicToggled);

        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
    }
}
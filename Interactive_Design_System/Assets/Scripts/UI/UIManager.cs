using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Audio - Assign in Inspector")]
    public AudioMixer mainMixer; // Drag your AudioMixer asset here

    private float currentVolume = 1f; // 0 to 1
    private bool isMuted = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("UIManager initialized and set to DontDestroyOnLoad");
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Load saved volume and mute state
        currentVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;

        ApplyVolume();
        ApplyMuteState();
    }

    // ────────────────────────────────────────────────
    // VOLUME CONTROLS
    // ────────────────────────────────────────────────
    public void SetVolume(float value)
    {
        currentVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("MasterVolume", currentVolume);
        ApplyVolume();
    }

    private void ApplyVolume()
    {
        if (mainMixer == null)
        {
            Debug.LogWarning("mainMixer not assigned in UIManager – volume won't work");
            return;
        }

        float dB = (currentVolume <= 0.001f) ? -80f : Mathf.Log10(currentVolume) * 20f;
        mainMixer.SetFloat("MasterVolume", dB); // Change to your exposed parameter name if different
    }

    // ────────────────────────────────────────────────
    // MUTE CONTROLS – now with SetMute for Toggle
    // ────────────────────────────────────────────────
    public void ToggleMute()
    {
        isMuted = !isMuted;
        ApplyMuteState();
    }

    public void SetMute(bool mute)
    {
        isMuted = mute;
        ApplyMuteState();
    }

    private void ApplyMuteState()
    {
        if (mainMixer == null) return;

        mainMixer.SetFloat("MasterVolume", isMuted ? -80f : 0f);

        // Save state
        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
    }

    public float GetCurrentVolume() => currentVolume;
    public bool IsMuted() => isMuted;

    // ────────────────────────────────────────────────
    // SCENE LOADING METHODS – using your exact scene names
    // ────────────────────────────────────────────────
    public void LoadDancingScene()
    {
        string sceneName = "CharacterDance";
        Debug.Log($"Play button clicked → Loading scene: {sceneName}");
        SceneManager.LoadScene(sceneName);
    }

    public void LoadSettingsScene()
    {
        string sceneName = "SettingsScene";
        Debug.Log($"Menu/Settings button clicked → Loading scene: {sceneName}");
        SceneManager.LoadScene(sceneName);
    }

    public void LoadOpeningScene()
    {
        string sceneName = "OpeningScene";
        Debug.Log($"Back button clicked → Returning to: {sceneName}");
        SceneManager.LoadScene(sceneName);
    }
}
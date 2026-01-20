using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsUI : MonoBehaviour
{
    [Header("UI Elements - Assign these in the Inspector")]
    [Tooltip("The volume control slider")]
    public Slider volumeSlider;

    [Tooltip("The mute/unmute toggle (recommended) or button")]
    public Toggle muteToggle;         // ← Preferred: Use Toggle for clear on/off

    [Tooltip("If using Button instead of Toggle for mute")]
    public Button muteButton;         // ← Optional fallback

    [Tooltip("The button to go back to the main menu/home scene")]
    public Button backButton;

    [Header("Visual feedback (optional)")]
    [Tooltip("Text inside the mute button that says 'Mute' or 'Unmute'")]
    public Text muteButtonText;       // Drag Text child of muteButton here (if using Button)

    private void Start()
    {
        // Critical safety check
        if (UIManager.Instance == null)
        {
            Debug.LogError("UIManager.Instance is null in SettingsUI! " +
                           "Make sure UIManager is in OpeningScene with DontDestroyOnLoad.");
            return;
        }

        Debug.Log("[SettingsUI] Start() - UIManager found. Initializing controls...");

        // ────────────────────────────────────────────────
        // VOLUME SLIDER
        // ────────────────────────────────────────────────
        if (volumeSlider != null)
        {
            // Set current saved volume
            volumeSlider.value = UIManager.Instance.GetCurrentVolume();
            Debug.Log($"[SettingsUI] Volume slider set to: {volumeSlider.value}");

            // Connect to UIManager
            volumeSlider.onValueChanged.RemoveAllListeners();
            volumeSlider.onValueChanged.AddListener(UIManager.Instance.SetVolume);
        }
        else
        {
            Debug.LogError("[SettingsUI] volumeSlider is NOT assigned in Inspector!");
        }

        // ────────────────────────────────────────────────
        // MUTE CONTROL – Prefer Toggle, fallback to Button
        // ────────────────────────────────────────────────
        if (muteToggle != null)
        {
            // Set initial state
            muteToggle.isOn = UIManager.Instance.IsMuted();
            Debug.Log($"[SettingsUI] Mute toggle set to: {muteToggle.isOn}");

            // Connect
            muteToggle.onValueChanged.RemoveAllListeners();
            muteToggle.onValueChanged.AddListener(UIManager.Instance.SetMute);
        }
        else if (muteButton != null)
        {
            // Button fallback
            muteButton.onClick.RemoveAllListeners();
            muteButton.onClick.AddListener(UIManager.Instance.ToggleMute);

            // Visual update (text)
            UpdateMuteButtonVisual();
            Debug.Log("[SettingsUI] Mute button connected (fallback mode)");
        }
        else
        {
            Debug.LogWarning("[SettingsUI] Neither muteToggle nor muteButton assigned!");
        }

        // ────────────────────────────────────────────────
        // BACK BUTTON
        // ────────────────────────────────────────────────
        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(UIManager.Instance.LoadOpeningScene);
            Debug.Log("[SettingsUI] Back button connected to LoadOpeningScene");
        }
        else
        {
            Debug.LogError("[SettingsUI] backButton is NOT assigned in Inspector!");
        }
    }

    // Visual update for mute button (if using Button instead of Toggle)
    private void UpdateMuteButtonVisual()
    {
        if (muteButtonText != null)
        {
            muteButtonText.text = UIManager.Instance.IsMuted() ? "Unmute" : "Mute";
        }
    }

    // Optional cleanup
    private void OnDestroy()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(UIManager.Instance.SetVolume);
        }
        if (muteToggle != null)
        {
            muteToggle.onValueChanged.RemoveListener(UIManager.Instance.SetMute);
        }
        if (muteButton != null)
        {
            muteButton.onClick.RemoveListener(UIManager.Instance.ToggleMute);
        }
    }
}



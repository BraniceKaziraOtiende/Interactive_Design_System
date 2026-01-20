using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Character References")]
    [Tooltip("Drag exactly 3 characters here in order")]
    public CharacterController[] characters = new CharacterController[3];

    [Header("Camera Follow")]
    [Tooltip("Drag your Main Camera here (must have CameraFollowCharacter script)")]
    public CameraFollowCharacter cameraFollow;

    [Header("Audio Settings")]
    [Tooltip("Optional: Background music for dance scene")]
    public AudioClip characterDanceBackgroundMusic;

    private int activeIndex = 0;

    void Start()
    {
        // Validate character array
        if (characters.Length != 3)
        {
            Debug.LogError("GameManager: Assign EXACTLY 3 characters in the Inspector!");
            return;
        }

        // Check for null references
        for (int i = 0; i < characters.Length; i++)
        {
            if (characters[i] == null)
            {
                Debug.LogError($"GameManager: Character slot {i} is empty!");
                return;
            }
        }

        // Check camera reference
        if (cameraFollow == null)
        {
            Debug.LogWarning("GameManager: Camera Follow not assigned - camera won't move");
        }

        // Handle background music
        if (AudioManager.Instance != null)
        {
            if (characterDanceBackgroundMusic != null)
            {
                AudioManager.Instance.PlayBackgroundMusic(characterDanceBackgroundMusic);
            }
            else
            {
                AudioManager.Instance.StopBackgroundMusic();
            }
        }

        // Initialize all characters to idle
        for (int i = 0; i < characters.Length; i++)
        {
            characters[i].isActive = false;
            characters[i].SetIdle();
        }

        // Activate first character
        SwitchToCharacter(0);

        Debug.Log("GameManager started - Active character: " + characters[activeIndex].gameObject.name);
        Debug.Log("Controls: Arrow Keys = Switch | Spacebar = Dance");
    }

    void Update()
    {
        // Left Arrow - Previous Character
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            SwitchToCharacter(activeIndex - 1);
        }

        // Right Arrow - Next Character
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            SwitchToCharacter(activeIndex + 1);
        }

        // Spacebar - Cycle active character's animation
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (characters[activeIndex] != null)
            {
                characters[activeIndex].CycleAnimation();
            }
        }
    }

    /// <summary>
    /// Switches to a different character
    /// NOW INCLUDES: Stop dancing when switching away
    /// </summary>
    public void SwitchToCharacter(int newIndex)
    {
        // Wrap index to valid range (0-2)
        newIndex = (newIndex + characters.Length) % characters.Length;

        // Don't do anything if already on this character
        if (newIndex == activeIndex)
        {
            return;
        }

        // ═══════════════════════════════════════════════════
        // Deactivate current character - STOPS DANCING
        // ═══════════════════════════════════════════════════
        if (characters[activeIndex] != null)
        {
            characters[activeIndex].isActive = false;
            characters[activeIndex].SetIdle();      // Stops animation
            characters[activeIndex].StopAudio();    // Stops sound
            Debug.Log($"Deactivated & stopped dancing: {characters[activeIndex].gameObject.name}");
        }

        // Update active index
        activeIndex = newIndex;

        // ═══════════════════════════════════════════════════
        // Activate new character
        // ═══════════════════════════════════════════════════
        if (characters[activeIndex] != null)
        {
            characters[activeIndex].isActive = true;
            Debug.Log($"Activated: {characters[activeIndex].gameObject.name}");
        }

        // ═══════════════════════════════════════════════════
        // Move camera to new character
        // ═══════════════════════════════════════════════════
        if (cameraFollow != null && characters[activeIndex] != null)
        {
            cameraFollow.SetTarget(characters[activeIndex].transform);
        }
    }

    /// <summary>
    /// UI Button: Next character
    /// </summary>
    public void NextCharacter()
    {
        SwitchToCharacter(activeIndex + 1);
    }

    /// <summary>
    /// UI Button: Previous character
    /// </summary>
    public void PrevCharacter()
    {
        SwitchToCharacter(activeIndex - 1);
    }

    /// <summary>
    /// Returns active character name
    /// </summary>
    public string GetActiveCharacterName()
    {
        if (characters[activeIndex] != null)
        {
            return characters[activeIndex].gameObject.name;
        }
        return "Unknown";
    }
}
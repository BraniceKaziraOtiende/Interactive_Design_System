// 3. UPDATED GAME MANAGER
// Attach to empty "GameManager" in DANCING SCENE
// Fixes switching "stuck", all dancing on start, ensures only active responds
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Drag 3 characters here (Size=3)")]
    public CharacterController[] characters = new CharacterController[3];

    private int activeIndex = 0;

    void Start()
    {
        if (characters.Length != 3)
        {
            Debug.LogError("GameManager: Assign EXACTLY 3 characters!");
            return;
        }

        // FORCE all to idle on start (fixes "all dancing immediately")
        for (int i = 0; i < characters.Length; i++)
        {
            characters[i].isActive = false;
            characters[i].SetIdle();
        }

        // Activate first
        SwitchToCharacter(0);
        Debug.Log("GameManager ready – Arrows to switch, Space to cycle dance");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            SwitchToCharacter(activeIndex - 1);
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            SwitchToCharacter(activeIndex + 1);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (characters[activeIndex] != null)
            {
                Debug.Log($"Space → cycling {characters[activeIndex].gameObject.name}");
                characters[activeIndex].CycleAnimation();
            }
        }
    }

    public void SwitchToCharacter(int newIndex)
    {
        newIndex = (newIndex + characters.Length) % characters.Length; // wrap 0-2

        // Deactivate old (stops clash)
        if (activeIndex != newIndex && characters[activeIndex] != null)
        {
            characters[activeIndex].isActive = false;
            characters[activeIndex].SetIdle();
            Debug.Log($"Deactivated {characters[activeIndex].gameObject.name}");
        }

        activeIndex = newIndex;

        // Activate new
        characters[activeIndex].isActive = true;
        Debug.Log($"Activated {characters[activeIndex].gameObject.name}");
    }

    // For UI buttons
    public void NextCharacter() { SwitchToCharacter(activeIndex + 1); }
    public void PrevCharacter() { SwitchToCharacter(activeIndex - 1); }
}
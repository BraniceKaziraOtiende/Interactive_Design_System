# Dance Studio

A Unity interactive dance experience built with Mixamo characters, animated UI transitions, and audio management.

**Project for [Course/Assignment Name] – [Your Name / Student ID]**

## Project Description

Groove Switch Party is an interactive rhythm/dance showcase where the player controls three unique characters (Ninja, Sporty Granny, Michelle) on a shared stage.  

Features:
- Switch between characters using arrow keys or UI buttons
- Cycle through 3 dance animations per character using Spacebar
- Background music + character-specific dance sound effects
- Volume slider and mute toggle in Settings
- Smooth scene transitions between Opening, Settings, and CharacterDance scenes
- Clean central manager architecture

Built with Unity + DOTween for UI animations.

## Controls & Interactions

### Keyboard (Direct Input)
- **Left Arrow / Right Arrow** → Switch to previous/next character
- **Spacebar** → Cycle to the next dance animation for the currently active character

### UI Interactions
- **Play button** (OpeningScene) → Go to CharacterDance scene
- **Settings button** (OpeningScene) → Go to SettingsScene
- **Volume slider** (SettingsScene) → Adjust background music volume
- **Mute toggle** (SettingsScene) → Mute/unmute all audio
- **Back button** (SettingsScene) → Return to OpeningScene

## System Architecture

### Central Control Architecture (GameManager)

The project uses a **single GameManager** (attached in the CharacterDance scene) that follows good separation of concerns and acts as the central coordinator:

- **Tracks the active character**  
  `private int activeIndex` + `characters[]` array (references to all 3 CharacterController components)

- **Coordinates animation, UI, and audio behavior**  
  - Arrow keys call `SwitchToCharacter()` → deactivates old character (`isActive = false`, `SetIdle()` → stops SFX + idle anim)
  - Activates new character (`isActive = true`)
  - Spacebar only triggers `CycleAnimation()` on the **currently active** character
  - Ensures only one character responds at a time (prevents multiple animations/sounds)

- **Clear structure & reusability**  
  - One `CharacterController.cs` script reused on all three characters  
  - `isActive` boolean prevents inactive characters from responding  
  - All input handling centralized in GameManager.Update()  
  - Loose coupling: GameManager talks to CharacterController instances, not vice versa

This manager-based approach ensures clean, reusable code and meets the requirement that **only one character/system state is active at a time**.

## Folder Organization
Assets/
├── Characters/
│   ├── Ninja/
│   ├── SportyGranny/
│   └── Michelle/
├── Scripts/
│   ├── UIManager.cs
│   ├── GameManager.cs
│   ├── CharacterController.cs
│   └── AudioController.cs (if separate)
├── Scenes/
│   ├── OpeningScene.unity
│   ├── SettingsScene.unity
│   └── CharacterDance.unity
├── Audio/
│   ├── Music/
│   └── SFX/
└── UI/
└── (Canvas prefabs, sprites, etc.)


## How to Run

1. Clone the repository
2. Open the project in Unity [your version]
3. Open **OpeningScene**
4. Press Play

## Credits

- Animations: Adobe Mixamo
- UI animations: DOTween (free asset)
- Music & SFX: [Unity Assets: https://assetstore.unity.com/packages/audio/music/lo-fi-chillout-music-for-games-213270  ]

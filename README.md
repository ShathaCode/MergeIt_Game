# Merge It – 2D Physics Merge Puzzle

A Suika-style merge game made in Unity. Drop items into the box; two identical items merge into the next, bigger one. Reach the biggest item without letting the box overflow!

### 🎮 [Play the Game Live in Your Browser](https://shathacode.github.io/MergeIt_Game/)

---

## Credits

Course project for **[Course name & code]** at **[University]**.
Thanks to **[Instructor name]** for the guidance throughout the course.

| Team member | Main work |
|---|---|
| **[Friend's name]** | Core game system, Fruits theme, menus & UI, audio |
| **Shatha [last name]** | Space theme (planets, background, UFO, stars), Solar Wind challenge, multi-screen support |

---

## Features

- **Two themes, one game system**
  - 🍉 **Fruits** – 11 fruits from cherry to watermelon.
  - 🪐 **Space** – 10 planets from the Moon to the Sun, plus the **Solar Wind** challenge.
- **Solar Wind challenge (Space)** – a blinking warning, then a gust pushes every planet left or right. Gusts get stronger and more frequent as your score rises.
- **Merge physics** – items fall with 2D physics, merge on contact and play a merge effect.
- **Menus** – Main menu, Theme select, Settings (music / sound / volume), Game Over with score summary.
- **Score & best score** – saved separately for each theme.
- **Evolution wheel** – shows every item of the current theme in order.
- **Pause, mute and restart** during gameplay.
- **Works on any screen size** – UI and backgrounds scale to fit.

---

## Tech Stack

- **Engine:** Unity 6 (6000.5.10f1)
- **Language:** C#
- **Systems used:** ScriptableObjects (data-driven themes), 2D Physics (Rigidbody2D / CircleCollider2D), uGUI, Input Manager, PlayerPrefs
- **Hosting:** GitHub Pages (WebGL build)

### How themes work
Each theme is a `GameThemeSO` data file (`Assets/Themes/`) that holds the item sprites, sizes, colliders, masses, points, background, dropper, colours, sounds and optional challenge settings.
The single gameplay scene (`04_Gameplay`) reads the active theme and builds everything from it. Adding a new theme means adding a new data file — no new scene and no copied code.

### Scripts

| Script | Role |
|---|---|
| `GameThemeSO` | Theme data: items (tiers), visuals, audio, Solar Wind settings |
| `ThemeRegistrySO` | List of all themes |
| `ThemeManager` | Keeps the selected theme and the best score of each theme |
| `GameSettings` / `AudioManager` | Saved settings, music and sound effects |
| `GameManager` | Score, pause, game over, applies the theme to the scene |
| `FruitSelector` | Picks the current / next item and builds it from theme data |
| `ThrowFruitController` | Holds and drops the item |
| `PlayerController` / `UserInput` | Moves the dropper with mouse, touch or keyboard |
| `FruitCombiner` / `FruitInfo` / `ColliderInformer` | Detects equal items touching and merges them |
| `MergeJuiceFX` | Merge particles and score pop-ups |
| `AimLineController` | Aim line below the held item |
| `TriggerLoss` | Game over when an item stays above the danger line |
| `SolarWindChallenge` | Space challenge: warning + wind gusts that scale with score |
| `BackgroundFitter` | Makes any theme background cover every screen size |
| `MainMenuController` / `ThemeSelectController` / `SettingsController` / `GameOverController` | Menu screens |
| `RadialLayoutGroup` / `BubbleFloat` | UI layout and animation helpers |

---

## Run It Locally

1. Install **Unity 6000.5.10f1** from Unity Hub.
2. Clone this repository and open the folder in Unity Hub (**Add → Add project from disk**).
3. Open `Assets/Scenes/01_MainMenu` and press **Play**.

### Rebuild the web version
1. Unity Hub → Installs → add the **Web Build Support** module.
2. **File → Build Profiles → Web → Switch Platform**.
3. **Player Settings → Publishing Settings → Compression Format: Disabled** (needed for GitHub Pages).
4. **Build** into the `docs` folder in the project root, then commit and push.

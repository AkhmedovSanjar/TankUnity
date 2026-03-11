# Snake (Unity, C#)

Minimal classic Snake implementation lives under `Assets/Snake`.

## Run
1. Open `C:\\Repos\\Games\\TankUnity` in Unity Hub/Editor.
2. In Unity, run `Tools > Snake > Create Snake Scene` once.
3. Open `Assets/Snake/Scenes/Snake.unity` (created by the menu action).
4. Press Play.

## Controls
- Keyboard: Arrow keys or `W/A/S/D`
- On-screen: `Up/Down/Left/Right` buttons
- HUD: `Pause/Resume` and `Restart`

## Manual verification checklist
- Direction changes work for keyboard and on-screen buttons.
- Opposite-direction instant reversal is blocked.
- Food consumption increases score and snake length by 1.
- Boundary behavior is soft-block (snake does not leave grid and does not game over on wall hit).
- Self-collision triggers game over.
- Pause halts movement and Resume continues.
- Restart works from running, paused, and game-over states.

## Files added
- `Assets/Snake/Scripts/Core` deterministic game state and logic.
- `Assets/Snake/Scripts/Runtime` Unity controller, renderer, HUD, touch controls.
- `Assets/Snake/Editor` one-click scene generator.
- `Assets/Snake/Tests/EditMode` core logic EditMode tests.

# Roll-a-Ball Unity

Starter project for the Computer Graphics assignment, made for Unity 6.7 (6000.7.0f1).

## Included
- Rigidbody-based rolling player controller (WASD / arrow keys)
- Follow camera
- 10 collectible cubes and score UI
- Win message after collecting all pickups
- Custom modification: green Speed Boost pickup (1.8x speed for 5 seconds)
- Arena boundary walls
- Editor setup script that generates `Assets/Scenes/MainScene.unity` on first project open if it does not exist

## First run
1. Open this folder from Unity Hub using Unity 6.7.
2. Wait for the first import/compilation to finish.
3. If the scene was not generated automatically, use **Tools > Roll-a-Ball > Generate Demo Scene**.
4. Open `Assets/Scenes/MainScene.unity`.
5. Press Play and use WASD or arrow keys.
6. If Unity reports that the old Input Manager is disabled, go to **Edit > Project Settings > Player > Other Settings > Configuration > Active Input Handling**, select **Both** (or Input Manager (Old)), then restart the Editor.

## GitHub
Upload the project root containing `Assets`, `Packages`, `ProjectSettings`, and `.gitignore`.
Do not upload `Library`, `Temp`, or `Logs`.

## Important
This is a generated starter implementation, not a verified copy of every step in the official Unity Learn tutorial. Open it in your installed Unity Editor, allow Unity to generate/import files, test Play Mode, and fix any version-specific issues before submitting. The Windows `NiceIO.dll` Application Control issue from the original machine may still affect Build and must be resolved separately if it persists.

# gameDev-Team-project

## About 

**distorted** is a university 2D game made by a team of six students. Each team member owns exactly one of the six levels, keeping level work separate and reducing merge conflicts.

## Requirements

- Unity **2021.3.10f1**
- Git LFS

## Clone and open

```sh
git clone <repository-url>
```

Replace `<repository-url>` with the HTTPS URL copied from the repository's **Code** button. In Unity Hub, choose **Add project from disk** and select the cloned project folder. Use Unity version **2021.3.10f1**.

## Project layout

All game code and assets live under `Assets/`.

- `Assets/Shared/` — shared scripts, prefabs, art, audio, and UI; team lead only.
- `Assets/Scenes/Main/` — MainMenu and Game scenes; team lead only.
- `Assets/Levels/Level_01/` through `Level_06/` — each level owner's scenes, scripts, prefabs, art, and audio. Do not work in another owner's folder.
- `docs/levels/` — one planning/status document per level.
- `.github/` — Pull Request template and Copilot instructions.

Read [CONTRIBUTING.md](CONTRIBUTING.md) for ownership, Git, and Pull Request rules.
# Instructions for AI coding agents

- First, read `OWNERS.md`. If the level is not obvious from the branch name, ask the user which level they own.
- Only modify files inside the user's `Assets/Levels/Level_0N/` folder (and the matching folder `.meta` file) and `docs/levels/level_0N.md`.
- Never edit other levels, `Assets/Shared/**`, `Assets/Scenes/**`, `ProjectSettings/**`, `Packages/**`, `.github/**`, `.gitignore`, `.gitattributes`, or root documentation without explicit confirmation from the user.
- If a task needs a shared-code change, stop, explain, and suggest opening an Issue or using a `shared/` branch.
- Never hand-edit `.unity` or `.prefab` YAML files. Never edit or delete `.meta` files or change GUIDs. Scene and prefab changes must be made in the Unity Editor by the owner.
- Put level C# scripts in that level's `Scripts/` folder, use namespace `Levels.LevelN`, and do not reference code in another level's folder. Shared code may only be used through `Assets/Shared/`.
- Before work: run `git status`, `git fetch origin`, make sure the branch is named `level-N/...` (never work on `main`), and merge `origin/main`.
- Before committing: run `git diff --name-only origin/main` and verify every path is allowed; unstage anything outside the allowed folders. Check that every new asset has its `.meta` file included.
- Stage specific paths only. Use commit format `level-N: <summary>`.
- Before pushing, fetch and merge `origin/main` again. If conflicts occur outside the user's folder, take `origin/main`'s version. Do not hand-merge scene or prefab files; ask the user instead. Push the branch, never `main`, then give the user a Pull Request title and description.
- Never use `--force`, `git reset --hard`, `git clean -fd`, or delete branches without asking.
- Finish by reporting the branch name, files changed, Pull Request title, and anything refused.

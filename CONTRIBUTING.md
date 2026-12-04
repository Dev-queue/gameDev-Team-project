# Contributing

This project is split into six independently owned levels. Read [OWNERS.md](OWNERS.md) before changing files.

## Rules

- Do not commit directly to `main`. Open a Pull Request and get 1 approval.
- Name level branches `level-N/<short-description>` (for example, `level-3/enemy-ai`). Use `shared/<description>` for shared work.
- Edit only your own `Assets/Levels/Level_0N/` folder and `docs/levels/level_0N.md`.
- Each level owns its scene in that level's `Scenes/` folder. Only its owner may open or edit it. Do not edit another person's scene or prefab, even to test; Unity can re-save files automatically.
- Changes to `Assets/Shared/`, `Assets/Scenes/`, `ProjectSettings/`, or `Packages/manifest.json` need a GitHub Issue first and a Pull Request reviewed by the team lead.
- Commit each `.meta` file with its asset. Never delete a `.meta` file by hand.
- Do not rename or move folders after work starts.
- Use commit messages in the format `level-N: <imperative summary>`.
- Stage specific paths only. Never use `git add .`.
- Never force push. Never commit `Library`, `Temp`, `Logs`, `UserSettings`, or secrets.
- At the start of each work session, fetch and merge `origin/main` into your branch.
- Close Unity before pulling, merging, or switching branches.
- Every week, each level must be playable and merged into `main`.
- Use Squash and merge for Pull Requests, then delete the branch.

## Daily workflow

Replace `N` with your level number, and use your own short branch description and file paths.

1. Close Unity. Check the current state and update your level branch:

   ```sh
   git status
   git switch level-N/<short-description>
   git fetch origin
   git merge origin/main
   ```

   If you have not created your branch yet, start from an updated `main`:

   ```sh
   git switch main
   git fetch origin
   git merge origin/main
   git switch -c level-N/<short-description>
   ```

2. Open the project in Unity and work only in your level's folders. Close Unity before changing branches or merging.
3. Review your work and stage only the intended files, including `.meta` files:

   ```sh
   git status
   git add Assets/Levels/Level_0N/Scripts/YourScript.cs Assets/Levels/Level_0N/Scripts/YourScript.cs.meta docs/levels/level_0N.md
   git diff --cached
   git commit -m "level-N: <imperative summary>"
   ```

4. Before pushing, close Unity and update from `main` again:

   ```sh
   git fetch origin
   git merge origin/main
   git push -u origin level-N/<short-description>
   ```

5. Open a Pull Request into `main`, request 1 approval, and include Unity test steps and screenshots. After it is approved, use Squash and merge and delete the branch.

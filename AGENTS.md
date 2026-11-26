# Instructions for AI coding agents

You are working on **Sheru Bhai: Billionaire City**, an original Unity 6 URP open-world lifestyle simulator.

## Non-negotiable workflow

1. Read `README.md`, `Docs/PRODUCT_REQUIREMENTS.md`, `Docs/ARCHITECTURE.md`, `Docs/IMPLEMENTATION_GUIDE.md`, and `Docs/ROADMAP.md` before editing.
2. Inspect the existing project before creating or replacing files.
3. Implement one roadmap milestone at a time. Do not generate a giant untested code dump.
4. Keep systems modular, documented, and testable.
5. Prefer Unity built-in APIs and installed packages. Do not invent package names or APIs.
6. Do not claim a feature works until it has been compiled and tested in Unity.
7. If Unity Editor is unavailable, state clearly that compilation and play-mode validation could not be performed.
8. Preserve user-created work. Never overwrite scenes, prefabs, assets, or project settings without checking first.
9. Use original or properly licensed assets only. Do not copy GTA content, maps, missions, branding, or proprietary assets.
10. For each milestone, report changed files, setup steps, test results, known limitations, and next steps.

## Git rules

- Use local Git only.
- After a coherent, tested milestone, run `git status`, inspect the diff, then `git add .` and `git commit -m "<clear message>"`.
- **NEVER run `git push`, `git push --all`, `git push --tags`, or any command that uploads the repository.**
- Do not create or change a remote unless explicitly asked.
- Do not commit secrets, API keys, credentials, personal data, generated Unity `Library/`, `Temp/`, `Obj/`, `Build/`, or `Logs/` directories.
- If a commit fails, explain why; do not pretend it succeeded.
- Do not amend or rewrite existing commits unless explicitly requested.

## Engineering constraints

- Use ScriptableObjects for tunable configuration when useful.
- Use events for decoupled gameplay notifications.
- Avoid expensive per-frame work across every NPC.
- Use object pooling for repeated effects and money pickups.
- Use additive/chunked scene loading for world expansion.
- Keep PC and Android quality profiles separate.
- Build a small playable vertical slice before expanding.

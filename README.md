# SHERU BHAI: BILLIONAIRE CITY — Unity Development Kit

A structured starter repository for building an original 3D open-world billionaire lifestyle game featuring Sheru Bhai, an anthropomorphic white lion in a luxury suit.

> This is a development foundation and production specification, not a finished GTA-scale game. It contains project structure, starter C# systems, implementation plans, acceptance tests, and AI-coding-agent instructions. Art, animations, scenes, licensed audio, and complete gameplay still need to be created and tested in Unity.

## Recommended baseline

- Unity 6 LTS (use the latest patch available in Unity Hub)
- Universal Render Pipeline (URP)
- C#
- Unity Input System
- NavMesh AI
- Windows PC first; Android only after profiling and optimization

## Quick start

1. Install Unity Hub and a Unity 6 LTS editor with Windows Build Support.
2. In Unity Hub, choose **Add > Add project from disk** and select this folder.
3. Let Unity resolve packages and generate its Library folder.
4. Create a new URP 3D scene named `PrototypeCity`.
5. Add a ground plane, a few buildings, a directional light, and a camera.
6. Add the `SheruBootstrap` component to an empty GameObject.
7. Add the `Wallet` component to the same GameObject.
8. Create and assign the player prefab and UI references as described in `Docs/IMPLEMENTATION_GUIDE.md`.
9. Follow `Docs/ROADMAP.md` phase by phase. Do not try to build the whole city at once.

## Repository layout

- `Assets/Scripts/` — starter C# systems, separated by responsibility
- `Assets/Scenes/` — scene setup instructions; create scenes in Unity
- `Assets/Prefabs/` — prefab authoring instructions
- `Assets/Art/` — place original/licensed art here
- `Assets/Audio/` — place original/licensed audio here
- `Docs/` — architecture, requirements, testing, optimization and roadmap
- `Prompts/` — coding-agent prompts for incremental implementation
- `References/` — visual reference images supplied for the concept, where available

## Important scope limits

- A full open world with traffic, aircraft, hundreds of NPCs, interiors, and realistic vehicle physics is a large production effort.
- The included scripts are intentionally small starter components. They are not a complete game and may need adaptation to the exact Unity version and project setup.
- Do not use copyrighted GTA assets, maps, sounds, UI, missions, or branding.
- Use fictional vehicle brands or properly licensed vehicle models.
- Treat the supplied Sheru Bhai imagery as visual direction. Create an original character model and do not assume the image grants rights to reproduce a third-party creator's assets.

## Git workflow

This starter kit is initialized as a local Git repository and contains an initial commit. No remote is configured and **nothing has been pushed**.

After extracting the ZIP:
```bash
git status
git log --oneline -1
```

After making changes:
```bash
git add .
git commit -m "Implement prototype city gameplay"
```

Do not run `git push` unless the project owner explicitly asks for it. To connect your own remote later, add it yourself with `git remote add origin <YOUR_REPOSITORY_URL>`. Adding a remote does not push anything.


## Version 2.0 — story and content expansion

Added:
- `Docs/STORY_BIBLE.md`: original three-act family/business story with wife, children, mother, Chintu, rival and multiple endings.
- `Docs/REEL_ACTIVITY_CATALOG.md`: 110 distinct optional reel-inspired playable activities.
- `Docs/TECH_STACK_AND_SETUP.md`: languages, software, engine choice and practical build order.
- `Docs/CONTENT_PRODUCTION_TRACKER.md`: production checklist.
- `Prompts/MASTER_AGENT_PROMPT_V2.md`: expanded AI coding-agent prompt.

Main story target is 3–4 hours by design; actual runtime must be measured in playtests. The 110 activities are a backlog/specification, not finished gameplay.

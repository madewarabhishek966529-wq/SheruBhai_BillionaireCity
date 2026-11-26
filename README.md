# SHERU BHAI: BILLIONAIRE CITY — Android Development Kit

An original stylized high-quality 3D, single-player open-world story game for Android. The player controls Sheru Bhai, a fictional anthropomorphic white lion billionaire, exploring Navapur, driving luxury vehicles, managing properties, helping citizens and navigating family and business drama.

> This repository is a production foundation and specification, not a finished game. The 3–4 hour campaign and 110 optional activities are content targets/backlog, not implemented or playtested gameplay.

## Locked project direction
- **Platform:** Android only (no PC/console release target in this project plan).
- **Engine:** Unity 6 LTS, Universal Render Pipeline (URP).
- **Visuals:** Stylized high-quality 3D with controlled polygon counts, baked lighting, authored LODs and mobile-friendly materials.
- **Mode:** Offline single-player story. No multiplayer, account system or always-online requirement.
- **Primary language:** C# for gameplay; ShaderLab/HLSL only for selected custom shaders; JSON for save/config data.
- **Input:** Touch-first controls, with optional Bluetooth controller support if tested.

## Android target strategy
Build for Android phones in landscape orientation. Establish a minimum device tier before production; initial engineering target is a modern mid-range Android phone, with scalable Low/Medium/High presets. Do not promise a fixed FPS or compatibility range until profiling on real devices. Keep graphics, NPC count, view distance, shadows and traffic scalable. The game should pause safely on app backgrounding and save at checkpoints.

## Quick start
1. Install Unity Hub and one Unity 6 LTS editor version with **Android Build Support**, Android SDK & NDK Tools, and OpenJDK modules selected through Unity Hub.
2. Open this folder in Unity Hub and allow package resolution.
3. In Unity, set **File > Build Profiles > Android** (or the equivalent Android build target in the installed editor), landscape orientation, IL2CPP and ARM64 for device builds. Confirm the exact settings against the chosen Unity 6 LTS patch.
4. Create `Bootstrap` and `PrototypeCity` scenes as described in `Docs/IMPLEMENTATION_GUIDE.md`.
5. Build and install a tiny test APK on a real Android phone before adding content.
6. Follow `Docs/ROADMAP.md` one milestone at a time.

## Repository layout
- `Assets/Scripts/` — starter C# systems.
- `Assets/Scenes/`, `Assets/Prefabs/` — scene and prefab setup notes.
- `Assets/Art/`, `Assets/Audio/` — original/licensed assets.
- `Docs/` — requirements, story, architecture, mobile plan, tests and roadmap.
- `Prompts/` — incremental AI coding-agent prompts.
- `References/` — visual references supplied for this concept.

## Scope and performance reality
A 3–4 hour story, 10 districts and 110 side activities are ambitious for a solo developer, especially on Android. Use a compact, stylized, district-based world with additive scene loading rather than attempting a seamless AAA-scale city. Start with one polished 10–15 minute vertical slice. Add activities as reusable data-driven content. Measure memory, thermal behaviour, battery use, loading times and frame time on actual devices throughout development.

## IP and content rules
Do not copy GTA maps, characters, missions, UI, music, logos or assets. Use original dialogue, models, animation, sound and fictional vehicle brands. Do not use third-party Sheru videos, voices or logos without permission.

## Git workflow
Local Git only. `git add .` and `git commit` after coherent milestones. **Never run `git push`** and do not configure a remote unless explicitly asked. Never commit Unity-generated folders or credentials.

## Expanded content
- `Docs/STORY_BIBLE.md` — original story and characters.
- `Docs/REEL_ACTIVITY_CATALOG.md` — 110 original activity concepts.
- `Docs/ANDROID_PRODUCTION_PLAN.md` — Android scope, performance targets and release gates.
- `Prompts/MASTER_AGENT_PROMPT_ANDROID.md` — current implementation prompt.

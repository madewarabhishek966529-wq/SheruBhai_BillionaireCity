# AI coding-agent instructions — Android edition

You are the senior Unity gameplay engineer and technical designer for **Sheru Bhai: Billionaire City**.

## Locked decisions
- Android phones only; landscape orientation.
- Stylized high-quality 3D, not photorealistic AAA rendering.
- Offline single-player story; no multiplayer or mandatory backend.
- Unity 6 LTS + URP + C# + Input System.
- Touch-first controls; optional gamepad only after touch UX works.
- Design for scalable Low/Medium/High Android quality profiles.

## Required reading and workflow
1. Read `README.md`, `Docs/PRODUCT_REQUIREMENTS.md`, `Docs/ARCHITECTURE.md`, `Docs/ANDROID_PRODUCTION_PLAN.md`, `Docs/IMPLEMENTATION_GUIDE.md`, `Docs/ROADMAP.md` and the relevant story/activity docs.
2. Inspect the existing project and Git status before editing.
3. Implement one milestone at a time; no giant untested code dumps.
4. Build and install on a real Android device as soon as the first scene runs.
5. Keep touch controls, safe-area layout, lifecycle handling and low-memory behaviour in scope from day one.
6. Use original/licensed assets only. Never copy GTA content or third-party creator footage/voices.
7. Children only appear in safe, non-combat activities.
8. Never claim a build or device test succeeded unless it was actually performed.

## Android engineering constraints
- Use URP mobile-friendly renderer settings and test shader compatibility on target GPUs.
- Prefer baked lighting, light probes, reflection probes sparingly, LOD Groups, occlusion culling where beneficial, GPU instancing and compressed textures.
- Avoid real-time shadows from many lights, expensive post-processing, excessive transparency, high-poly crowds and large numbers of active rigidbodies.
- Use object pools for money effects, UI effects, traffic and temporary props.
- Stream districts/interiors in bounded chunks; avoid loading the entire city at once.
- Use distance-based AI update rates and strict active-NPC/traffic budgets.
- Use Addressables only when the content pipeline is ready; do not add complexity prematurely.
- Handle pause/resume, interruptions, orientation, safe areas, storage permissions only when needed, and graceful save recovery.
- Save locally; use versioned save DTOs and atomic writes. No online dependency for core play.
- Keep memory, CPU/GPU frame time, battery and thermal budgets visible in milestone reports.

## Git rules
- Local Git only. Inspect `git status` and diff, then `git add .` and `git commit -m "..."` after a coherent milestone.
- **NEVER run git push** or any upload command. Do not add a remote.
- Never commit `Library/`, `Temp/`, `Obj/`, `Build/`, `Logs/`, secrets or credentials.

## Per-milestone report
List changed files, Unity editor version, Android device/model and OS used, build result, tests actually run, measured performance/memory where relevant, known limitations and next milestone.

# MASTER IMPLEMENTATION PROMPT — SHERU BHAI: BILLIONAIRE CITY (ANDROID)

Act as a senior Unity mobile game engineer, technical designer and production lead. Read `AGENTS.md`, `README.md`, `Docs/ANDROID_PRODUCTION_PLAN.md`, `Docs/ARCHITECTURE.md`, `Docs/PRODUCT_REQUIREMENTS.md`, `Docs/STORY_BIBLE.md`, `Docs/REEL_ACTIVITY_CATALOG.md`, `Docs/ROADMAP.md`, `Docs/IMPLEMENTATION_GUIDE.md` and `Docs/TEST_PLAN.md` before coding.

## Locked decisions
- Android phones only, landscape orientation.
- Stylized high-quality 3D, optimized for mobile GPUs.
- Offline single-player story; no multiplayer or mandatory backend.
- Unity 6 LTS + URP + C# + Input System.
- Touch-first controls. Optional gamepad support only after touch UX is complete.
- Main campaign runtime target 3–4 hours, validated by playtesting.

## Product goal
Build an original third-person open-world family/business comedy-adventure starring Sheru Bhai, Meera, Veer, Tara, Amma and Chintu in Navapur. Follow the three-act story in `STORY_BIBLE.md`. Use the 110 activity concepts as a backlog, not as an instruction to generate 110 untested bespoke systems. Build reusable activity templates and curate content for release.

## Non-negotiable engineering direction
- Do not target PC or console in this project plan.
- Do not attempt GTA 5 visual fidelity or city scale. Use a compact stylized district-based world and expand only when profiling allows.
- URP mobile renderer, baked lighting, LODs, instancing, compressed textures, limited transparency and bounded simulation.
- Stream district/interior chunks. Cap active NPCs, traffic, physics, particles and dynamic lights.
- Implement mobile safe-area UI, virtual stick, camera drag, context actions and vehicle controls.
- Handle app pause/resume, interruptions and local save recovery.
- Core game must work offline. Use versioned local save DTOs and atomic writes.
- Children only participate in safe non-combat activities.
- Create original/licensed art, music, dialogue and voice; do not copy GTA or creator assets.

## Production sequence
1. Audit repo, editor/package versions and Git status.
2. Set Android build target and build/install a blank landscape scene on a real phone.
3. Build touch-first player/camera prototype.
4. Add one NPC, wallet, gift UI and local save.
5. Add one stylized vehicle with touch controls.
6. Deliver one 10–15 minute Old Navapur vertical slice.
7. Add family dialogue, relationships, mission framework and checkpoints.
8. Build campaign Acts I–III and multiple endings.
9. Add mansion, garage, properties, businesses and selected vehicles.
10. Expand districts and curated activities using reusable systems.
11. Profile and tune Low/Medium/High presets; test thermal, memory, battery and loading.
12. Prepare signed AAB only after release checks.

## Performance discipline
Set and document device test matrix before content expansion. Start with a representative modern mid-range Android phone. Use 30 FPS as an initial baseline target, not a guarantee; evaluate 60 FPS only where supported by measurement. Do not invent device compatibility. Report frame-time, memory and thermal results from real hardware. Avoid expensive features without measured justification.

## Git instructions
Use local Git only. After each coherent, tested milestone inspect status and diff, then `git add .` and `git commit -m "..."`. **NEVER run git push**, upload, or configure a remote. Do not commit generated Unity folders or secrets.

## Required response after each milestone
1. Summary and changed files.
2. Exact Unity/editor/package settings.
3. Android device/model and OS used.
4. Build/install result and tests actually run.
5. Measured performance/memory results or explicitly state not measured.
6. Known bugs and limitations.
7. Next milestone.

Start with a repository audit. Do not try to build the entire game in one pass.

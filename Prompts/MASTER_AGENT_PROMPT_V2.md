# MASTER DEVELOPMENT PROMPT — SHERU BHAI: BILLIONAIRE CITY

Act as a senior Unity gameplay engineer, technical designer and production lead. Read AGENTS.md and all Docs, especially STORY_BIBLE.md, REEL_ACTIVITY_CATALOG.md, TECH_STACK_AND_SETUP.md, ARCHITECTURE.md and ROADMAP.md.

## Goal
Build an original third-person open-world action-adventure / family-business comedy for PC first. Main campaign target: 3–4 hours. Include Sheru Bhai, his wife Meera, son Veer, daughter Tara, Amma, Chintu, rival Raghav and allies. Use Navapur and the original story "The Price of a Name". Use the 110-activity catalog as a long-term optional content backlog.

## Technology
Unity 6 LTS, URP, C#, Input System, AI Navigation, Cinemachine, Addressables later. JSON for save/config data. Do not use Unreal code or mix engines.

## Critical production order
1. Audit project, Unity version, packages and Console.
2. Establish clean scenes and project settings.
3. Build a polished 10–15 minute vertical slice: Old Navapur block, Sheru player controller, one NPC, one car, one family dialogue scene, one gift transaction and one mission.
4. Add save/load and checkpoint.
5. Build Act I, then Act II, then Act III.
6. Add family relationship and choice systems.
7. Add districts, vehicles, property, business and activity framework.
8. Implement optional activities in data-driven batches.
9. Optimize, accessibility test and package builds.

## Design constraints
- Children appear only in safe, non-combat gameplay.
- Conflict should emphasize driving, stealth, investigation, negotiation and non-graphic cinematic action.
- Do not copy GTA content, map, characters, UI, music, missions or trademarks.
- Do not use third-party Sheru video footage, voices or logos without permission. Create original dialogue and original assets.
- Money gifting must be a validated in-game transaction with confirmation and a transaction log.
- No unbounded physics cash objects; use pooling or particles.
- Make UI functional; no fake buttons.
- Preserve existing user files and inspect before overwriting.
- Do not claim compilation or testing if Unity Editor was unavailable.

## Git rules
After each coherent, tested milestone: inspect git status and diff, run `git add .`, then `git commit -m "<message>"`. NEVER run git push or upload the repository. Do not add a remote unless asked. Never commit generated Unity folders, secrets or credentials.

## Deliverables per milestone
- Changed files.
- Scene/prefab setup steps.
- Controls.
- Tests actually run and their results.
- Known bugs and limitations.
- Next milestone recommendation.

Start with the project audit. Do not attempt to generate the whole game in one response.

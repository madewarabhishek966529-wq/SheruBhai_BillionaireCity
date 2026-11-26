# Android-Only Development Roadmap

## Milestone 0 — Android project health
- Confirm exact Unity 6 LTS editor patch and compatible package versions.
- Install Android Build Support, SDK/NDK and OpenJDK via Unity Hub.
- Set Android build target, landscape orientation, package ID placeholder and URP mobile renderer.
- Create Bootstrap and compact PrototypeCity scenes.
- Build, install and launch a blank scene on a real Android phone.
- Commit: `chore: establish Android Unity baseline`

## Milestone 1 — Touch-first character prototype
- CharacterController movement using Input System.
- On-screen virtual stick, camera drag zone and context action button.
- Safe-area responsive HUD and touch sensitivity settings.
- Third-person camera with mobile-friendly collision and smoothing.
- Basic walk/run/sprint; avoid unnecessary jump if the environment does not need it.
- Test different aspect ratios and real device touch latency.
- Commit: `feat: add Android touch character controls`

## Milestone 2 — NPC interaction and economy
- One optimized NPC with idle/wander and distance-based updates.
- Wallet, transaction history and local save DTO.
- Give-money interaction with amount presets, confirmation and transaction validation.
- Pooled money visual effect.
- Commit: `feat: add mobile NPC gifting and wallet`

## Milestone 3 — One mobile vehicle
- One stylized car with simplified arcade physics.
- Touch steering, throttle, brake and handbrake controls.
- Enter/exit, camera transition and garage ownership.
- Tune on-device; test frame time and heat during repeated driving.
- Do not add more vehicles until one is stable.
- Commit: `feat: add mobile vehicle driving`

## Milestone 4 — First district vertical slice
- One compact Old Navapur district with authored roads, sidewalks, landmarks and one interior.
- Small capped pedestrian population and limited traffic.
- Day/night lighting variant; defer dynamic weather if expensive.
- One complete 10–15 minute mission with dialogue, checkpoint and reward.
- Build/install/profile on baseline Android device.
- Commit: `feat: deliver first Android vertical slice`

## Milestone 5 — Family and story systems
- Meera, Veer, Tara, Amma and Chintu dialogue scenes.
- Family relationship values and authored consequences.
- Mission framework, objectives, dialogue and checkpoint save/load.
- Keep children in safe, non-combat activities.
- Commit: `feat: add family story and mission framework`

## Milestone 6 — Mansion, garage and progression
- One mansion exterior/interior, purchase/ownership and customization subset.
- Vehicle garage, outfits and inventory basics.
- Fame, reputation, business and property loops.
- Commit each coherent feature separately.

## Milestone 7 — Campaign content
- Build Acts I–III from STORY_BIBLE.md.
- Target 3–4 hours total campaign runtime; measure with playtest sessions.
- Implement multiple endings based on evidence and family/community choices.
- Add subtitles, audio, accessibility and skip/recap options.

## Milestone 8 — World expansion and optional activities
- Add districts as streamed chunks only when memory and loading budgets allow.
- Prioritize a curated subset of the 110 activities for first release.
- Build activities from reusable templates (delivery, photo, timing, dialogue, driving, puzzle).
- Add more vehicles/properties only after profiling.

## Milestone 9 — Android optimization and release
- Profile CPU/GPU, memory, thermal behaviour, battery, load time and frame pacing.
- Tune Low/Medium/High presets on representative physical devices.
- Test app background/resume, interruptions, local save recovery and install/update.
- Produce signed release AAB after package ID, icon, version and signing configuration are confirmed.
- Commit: `perf: optimize Android release build`

## Definition of done for every milestone
- Compiles in the chosen Unity editor.
- Relevant EditMode/PlayMode tests pass.
- Installs and runs on at least one physical Android device for Android-facing work.
- Report actual device, Android version, build settings, measured performance and known issues.
- `git status` and diff inspected; local `git add .` and `git commit` performed. Never push.

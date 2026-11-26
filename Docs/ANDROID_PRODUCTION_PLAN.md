# Android Production Plan — locked project direction

## Product configuration
- Platform: Android phones only.
- Orientation: landscape.
- Genre: third-person open-world action-adventure / lifestyle comedy.
- Mode: offline single-player story.
- Art direction: stylized high-quality 3D with readable silhouettes, strong colour design, expressive character animation and simplified materials.
- Story target: 3–4 hours for the main campaign, to be verified by playtesting.
- Optional content backlog: 110 original short activities; not all required for first release.

## Important scope correction
Do not attempt to reproduce GTA 5 scale or visual fidelity on mobile. Keep the broad open-world structure (districts, driving, missions, family story and side activities) but use a smaller, authored city with stylized assets and controlled simulation. Ten districts are a long-term world map concept; the first playable release should start with one dense district and expand only when streaming and performance are stable.

## Android device tiers
Use three scalable profiles. Exact device eligibility must be decided after profiling representative phones; do not publish a minimum spec based on guesswork.

| Profile | Intended device class | Quality policy |
|---|---|---|
| Low | Older/entry-level supported devices | Lower render scale, shorter view distance, fewer NPCs/traffic, baked lighting, minimal shadows, reduced effects |
| Medium | Main baseline target | Balanced render scale, moderate NPC/traffic caps, selective shadows, medium texture quality |
| High | Modern higher-performance devices | Higher render scale and effects, still bounded NPCs and shadows; no expensive feature without measured benefit |

Initial engineering objective: make a stable, playable build on a representative modern mid-range Android phone. Treat 30 FPS as the initial minimum performance goal for the baseline profile; investigate a 60 FPS mode only if device testing supports it. These are goals, not guarantees.

## Rendering and asset rules
- URP with a mobile renderer configuration.
- Prefer baked or mixed lighting; avoid many real-time shadow-casting lights.
- Use LOD Groups for characters, vehicles and buildings.
- Keep material count low; use texture atlases where practical and GPU instancing for repeated props.
- Use ASTC texture compression where supported and a tested fallback for devices without it.
- Limit transparent surfaces, particles, screen-space effects and overdraw.
- Use simple stylized shaders; custom HLSL is optional and must have a mobile fallback.
- Keep character rigs and animation counts economical; use animation LOD / reduced update rates for distant NPCs.

## World and simulation
- Use district-based scenes or additive chunks with explicit load/unload boundaries.
- Keep only nearby NPCs, traffic and physics active. Distant populations can be represented by lightweight ambience or static set dressing.
- Use capped traffic lanes and deterministic spawn/despawn zones; no unlimited traffic simulation.
- Keep interiors as separate scenes or bounded streamed spaces.
- Limit interactive physics objects. Money throwing uses pooled particles/visual tokens, not hundreds of rigidbody notes.
- Use simplified collision meshes and avoid complex mesh colliders on moving objects.

## Mobile controls and UX
- Landscape touch HUD with left virtual stick, right-side camera drag, context action button, jump/sprint where needed, and vehicle-specific throttle/brake/steering controls.
- Buttons must have adjustable size/opacity and avoid Android gesture/navigation areas.
- Use safe-area anchors and support common aspect ratios/notches.
- Include sensitivity, camera inversion, vibration toggle, subtitles, text size and graphics settings.
- Pause on app interruption/backgrounding. Save safely at mission checkpoints and important state transitions.
- Optional Bluetooth controller support is secondary and must not compromise touch input.

## Offline and save architecture
- Core story and systems must work without login or network access.
- Store saves locally using versioned serializable DTOs, atomic write/backup and corruption recovery.
- Do not store secrets or depend on cloud saves. Cloud backup can be a future optional feature, not a release dependency.

## Android build settings to verify in the chosen Unity patch
- Android Build Support, SDK & NDK Tools and OpenJDK installed through Unity Hub.
- Landscape orientation.
- IL2CPP scripting backend and ARM64 for production device builds.
- Development Build only for profiling/debugging; disable for release.
- Configure package identifier, app version, icon, splash screen and signing key before release.
- Use Android App Bundle (AAB) for Google Play distribution; APK for local testing.
- Validate graphics API/device compatibility, stripping, managed code, texture compression and minimum API level against current Unity and Play requirements.

## Release gates
1. **Prototype gate:** install and launch on a real phone; touch movement/camera works; no blocking crashes.
2. **Vertical-slice gate:** one compact district, one mission, one car, one NPC interaction, local save/load; profile on Low/Medium/High.
3. **Content gate:** full main campaign integrated; timed playtest confirms 3–4 hour target; optional activities are prioritized by quality, not raw count.
4. **Performance gate:** profile representative low/mid/high devices; test long sessions for thermal throttling, battery drain, memory growth and loading stalls.
5. **Release gate:** interruption/resume, save corruption recovery, permissions, audio focus, device rotation policy, install/update and release signing tested.

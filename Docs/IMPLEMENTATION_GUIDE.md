# Implementation Guide — Android

## 1. Unity and Android setup
Install Unity Hub and one Unity 6 LTS patch with Android Build Support, Android SDK & NDK Tools and OpenJDK. Open the project, resolve packages, switch to Android and make a blank landscape build. Confirm it installs on a physical phone before implementing game systems.

## 2. First scene
Create a compact `PrototypeCity` scene with a small ground area, a few low-poly blockout buildings, baked lighting, player spawn, camera and `GameSystems`. Do not create a huge terrain or full city at this stage.

## 3. Touch input
Create Input System action maps: OnFoot, Vehicle, UI and Menu. Add a left virtual stick, right-side camera drag area and context action button. Use safe-area anchors and configurable control size/opacity. Keep gameplay independent of UI implementation so optional gamepad support can map to the same actions later.

## 4. Player
Start with a capsule and CharacterController. Implement walk/run, camera orbit, interaction and optional sprint. Tune acceleration, camera smoothing and collision on a phone, not only in Editor. Add the original rigged lion model later.

## 5. Economy and NPC interaction
Add Wallet to a persistent GameObject. Use a mobile-friendly gift panel with preset amounts, custom amount, confirm/cancel and transaction log. Validate balance and range in gameplay code. Use pooled particles or a small number of pooled visual cash props.

## 6. Vehicle prototype
Start with one stylized car and simplified arcade physics. Touch steering/throttle/brake controls should be large and responsive. Use a camera mode transition and safe enter/exit placement. Avoid complex suspension simulation until profiling proves it is affordable.

## 7. NPCs and world
Use a small capped NPC population. Bake NavMesh where suitable; update distant agents less often or disable them. Use authored spawn zones and district boundaries. Avoid simulating city-wide traffic continuously.

## 8. UI and lifecycle
All screens must support landscape safe areas and common aspect ratios. Add pause/settings, subtitle size, camera sensitivity, vibration toggle and graphics presets. Pause simulation on app interruption and save at checkpoints. Test background/resume and low-memory behaviour.

## 9. Android build and tests
Use development APKs for local device testing. Confirm ARM64/IL2CPP and release settings for production in the selected Unity editor version. Verify signing, package identifier, app version, icon and AAB before store release. Test install/update and local save recovery.

## 10. Common failure prevention
- Do not assume Input Actions are configured; create and test them.
- Do not use screen coordinates without safe-area handling.
- Do not perform expensive `FindObjectOfType` calls every frame.
- Do not spawn unbounded money or particle objects.
- Do not keep all NPCs and traffic active across all districts.
- Do not serialize GameObject references.
- Do not claim Android compatibility without testing on real devices.

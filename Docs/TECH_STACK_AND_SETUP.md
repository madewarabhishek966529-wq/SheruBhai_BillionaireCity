# TECH STACK & WHAT YOU NEED TO DO

## Recommended engine and languages

### Main choice: Unity 6 LTS + C#
- **C#**: all gameplay systems — player, camera, vehicles, NPCs, missions, dialogue, economy, inventory, save/load, UI and world events.
- **ShaderLab/HLSL**: optional custom shaders for water, glass, vehicle paint, outlines and visual effects. Do not start here.
- **JSON**: configuration, save data and data exchange.
- **Python**: optional external tools for batch-renaming assets, validating dialogue/activity data, or generating reports. It is not the runtime game language.
- **Git**: version control.
- **Blender**: 3D modelling, rigging and animation.
- **Audacity / Reaper**: audio editing.
- **Krita / Photoshop**: textures and UI artwork.

Do not mix Unreal Blueprints/C++ into this Unity project. If you choose Unreal instead, that is a separate rewrite and the existing Unity C# starter scripts will not run there.

## Software to install
1. Unity Hub.
2. Unity 6 LTS editor (choose one exact installed patch and keep the team on it).
3. Visual Studio Community with Game development with Unity, or Rider.
4. Git for Windows.
5. Blender.
6. Optional: Android Build Support only if Android is a target. A GTA-like 3D world is much harder to run on mobile; PC first is strongly recommended.

## Unity packages
- Universal Render Pipeline.
- Input System.
- AI Navigation.
- Cinemachine (recommended for production camera rigs).
- Addressables (when world streaming begins).
- Unity Test Framework.

Check package compatibility in Package Manager for the exact Unity editor version. Do not blindly pin a package version from an older Unity release.

## Recommended target
- First target: Windows PC, keyboard + controller.
- Later target: Android high-end devices only after performance profiling and redesigning controls, world density and graphics.
- Avoid promising console/mobile parity before a playable PC vertical slice exists.

## Your order of work
1. Extract the ZIP and open the folder in Unity Hub.
2. Allow package resolution. Fix all compile errors before adding features.
3. Create Bootstrap and PrototypeCity scenes.
4. Implement Milestone 0 and commit.
5. Implement player movement and camera.
6. Add one NPC and one interaction.
7. Add wallet and gift transaction.
8. Add one car with enter/exit.
9. Add one compact district and one mission.
10. Playtest the vertical slice. Only then expand story chapters and activities.
11. Create original/licensed character, city and vehicle assets.
12. Add save/load, UI, audio, accessibility and optimization.
13. Make builds and test on actual target hardware.

## Minimum team reality
A single developer can build a small stylized prototype, but a polished open-world game with 3–4 hours of story, many vehicles, interiors, NPC schedules and 100 side activities is a substantial project. The catalog in this kit is a content plan, not 110 finished missions. Build a vertical slice and expand incrementally.

## Performance rules
- Use LODs, occlusion culling, baked lighting and GPU instancing where appropriate.
- Use object pools for VFX and money particles.
- Limit active NPCs and update distant NPCs less often.
- Use additive scene loading / Addressables for district streaming.
- Profile CPU, GPU, memory and frame time early.
- Avoid spawning individual rigidbody banknotes. Use particle systems or pooled visuals.
- Use a fixed budget for traffic, physics and AI.

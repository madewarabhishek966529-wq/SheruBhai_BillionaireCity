# Implementation Guide

## 1. Create the first scene

Create `Assets/Scenes/PrototypeCity.unity`:
- Ground plane or terrain.
- Directional light and skybox.
- Player start point.
- Camera.
- A few blockout buildings and roads.
- NavMesh surface and baked navigation for NPCs.
- Empty `GameSystems` GameObject.

Do not use a giant terrain yet. Start with a compact blockout district.

## 2. Player setup

- Create a temporary capsule player.
- Add `CharacterController`.
- Add `ThirdPersonMotor`.
- Create a camera rig and assign it.
- Add an Animator later when the character model is ready.
- Replace the capsule with an original rigged white-lion model once available.

## 3. Economy setup

- Add `Wallet` to a persistent GameObject.
- Configure starting cash and bank balance in the Inspector.
- Connect wallet events to HUD text.
- Add a transaction log UI.
- Use `TryGiveCash` for gifts; never subtract money directly from UI code.

## 4. Interaction setup

- Add `PlayerInteractor` to the player.
- Set an interaction camera or view transform.
- Put interactable NPCs on a dedicated layer.
- Implement `IInteractable` on NPC and object components.
- Use a raycast or overlap query and display the current target prompt.

## 5. Vehicle prototype

Start with one car:
- Rigidbody with sensible mass and center of mass.
- Four wheel colliders.
- Separate visual wheel meshes.
- Input mapping for throttle, brake, steering and handbrake.
- Enter/exit interaction.
- Camera follow mode switch.
- Test on flat ground before adding ramps or traffic.

The included `SimpleArcadeVehicle` is a deliberately basic placeholder controller. It is not a realistic vehicle simulation.

## 6. NPC prototype

- Bake NavMesh.
- Add NavMeshAgent to NPC prefab.
- Add `NpcWander` with bounded patrol points or a wander radius.
- Add `IInteractable` implementation.
- Add personality and reaction variants as data, not hard-coded branches.

## 7. UI

Minimum HUD:
- Cash / bank.
- Interaction prompt.
- Mission objective.
- Vehicle speed when driving.
- Pause/settings.

Use safe areas and scalable layouts for mobile, even if PC is the first target.

## 8. Testing

Before each commit:
- Compile in Unity Editor.
- Check Console for errors and warnings.
- Test the feature in Play Mode.
- Test save/load after closing and reopening Play Mode.
- Test edge cases: insufficient money, invalid target, destroyed object, repeated button clicks.
- Record known limitations.

## 9. Common failure prevention

- Do not put gameplay scripts inside `Editor/` folders.
- Do not rename serialized fields without migration or `[FormerlySerializedAs]`.
- Do not assume Input System actions exist until configured.
- Do not rely on scene object references in JSON saves.
- Do not instantiate unbounded money objects.
- Do not use `FindObjectOfType` every frame.
- Do not add all NPCs to the NavMesh at once.
- Keep project packages compatible with the installed Unity editor version.

# Architecture — Android Single-Player Edition

## Layers
- **Presentation:** touch HUD, virtual stick, camera drag, vehicle controls, phone, dialogue, map, garage, property and settings screens.
- **Gameplay:** player motor, interaction, wallet/gifting, missions, relationships, fame, property/vehicle ownership and progression.
- **Simulation:** capped nearby NPCs, bounded traffic, world events and time-of-day. Distant activity is simplified or inactive.
- **Content:** ScriptableObject definitions for vehicles, properties, NPCs, dialogue, missions and activities.
- **Infrastructure:** local save, scene/chunk streaming, audio, input abstraction, pooling, diagnostics and Android lifecycle handling.

## Folder structure
```text
Assets/
  Art/Characters|Environment|Vehicles|UI
  Audio/Music|SFX|Voice
  Prefabs/Characters|NPCs|Vehicles|Environment|UI
  Scenes/Bootstrap|PrototypeCity|Districts|Interiors
  ScriptableObjects/Vehicles|Properties|NPCs|Dialogue|Missions|Activities
  Scripts/Core|Player|Input|Interaction|Economy|NPC|Vehicles|Properties|Missions|UI|Save|World|Performance
  Tests/EditMode|PlayMode
```

## Input architecture
Use Unity Input System actions with separate action maps for OnFoot, Vehicle, UI and Menu. Touch UI feeds the same gameplay actions as a controller; gameplay systems must not read raw UI button state directly. Keep optional gamepad mappings separate and testable.

## Dependency direction
- UI invokes gameplay services; gameplay does not depend on concrete UI panels.
- Wallet validates and applies all money transactions.
- Purchase/gift systems call wallet services; they never mutate balance directly.
- NPCs communicate outcomes through interfaces/events.
- Save service serializes plain versioned DTOs, not scene object references.
- Content definitions are ScriptableObjects; runtime ownership is in save data.

## Events
`MoneyChanged`, `NpcInteractionStarted`, `GiftAccepted`, `VehiclePurchased`, `PropertyPurchased`, `MissionCompleted`, `FameChanged`, `RelationshipChanged`, `DistrictLoaded`, `CheckpointReached`.

## Save data
Persist stable IDs and plain values: schema version, player transform/checkpoint, selected outfit, cash/bank, owned vehicles and customizations, properties/upgrades, completed missions, relationship/fame values, settings and activity progress. Use atomic local writes with backup and recovery. Handle app pause/background and save at checkpoints; do not rely on network.

## World streaming and simulation
- One bootstrap scene plus bounded district/interior scenes or chunks.
- Load/unload with explicit transition triggers and memory checks.
- Keep active NPCs, vehicles, particles and physics objects capped.
- Distance-throttle AI and animation updates.
- Use simplified collision meshes and pooled effects.

## Android rendering/performance
- URP mobile renderer, baked lighting where practical, LODs, instancing and compressed textures.
- Scalable Low/Medium/High profiles.
- Avoid expensive real-time shadows, overdraw-heavy transparent effects and large numbers of dynamic lights.
- Instrument frame time, memory, draw calls, loading stalls and thermal behaviour on physical devices.
- Never optimize solely from Editor Play Mode; Editor performance is not representative of Android hardware.

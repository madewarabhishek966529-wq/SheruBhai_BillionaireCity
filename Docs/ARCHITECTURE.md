# Architecture

## High-level layers

### Presentation
HUD, interaction prompt, phone, garage, property menu, dialogue panel, map and settings.

### Gameplay
Player controller, interaction system, wallet, gifting, missions, reputation, property ownership, vehicle ownership and save orchestration.

### Simulation
NPC state machines, pedestrian navigation, traffic, world events, weather and time-of-day.

### Content
ScriptableObject definitions for items, vehicles, properties, NPC profiles, dialogue and missions.

### Infrastructure
Save files, scene loading, audio, pooling, input and diagnostics.

## Suggested folder structure

```text
Assets/
  Art/
    Characters/
    Environment/
    Vehicles/
    UI/
  Audio/
    Music/
    SFX/
    Voice/
  Prefabs/
    Characters/
    NPCs/
    Vehicles/
    Environment/
    UI/
  Scenes/
    Bootstrap.unity
    PrototypeCity.unity
    MansionInterior.unity
  ScriptableObjects/
    Vehicles/
    Properties/
    NPCs/
    Dialogue/
    Missions/
  Scripts/
    Core/
    Player/
    Interaction/
    Economy/
    NPC/
    Vehicles/
    Properties/
    Missions/
    UI/
    Save/
    World/
  Tests/
    EditMode/
    PlayMode/
```

## Dependency direction

- UI calls gameplay services; gameplay systems do not directly depend on concrete UI panels.
- NPCs use interfaces/events for interaction outcomes.
- Wallet owns money validation and balance changes.
- Property and vehicle purchase services request wallet transactions; they never directly modify the wallet balance.
- Save service serializes plain data DTOs, not Unity scene object references.
- Content definitions live in ScriptableObjects; runtime ownership lives in save data.

## Key events

- `MoneyChanged`
- `NpcInteractionStarted`
- `GiftAccepted`
- `VehiclePurchased`
- `PropertyPurchased`
- `MissionCompleted`
- `FameChanged`

## Save model

Persist stable IDs and plain values:
- Player position/rotation and selected outfit ID.
- Wallet cash and bank.
- Owned vehicle IDs and customization.
- Owned property IDs and upgrades.
- Completed mission IDs.
- NPC relationship / fame data.
- Settings.

Do not serialize GameObject references, Transform references, or scene instance IDs as durable ownership data.

## Performance model

- NPC AI updates at distance-based intervals.
- Use object pooling for cash effects, UI popups and temporary props.
- Use LOD groups and occlusion culling.
- Use baked lighting where suitable.
- Use Addressables or additive scenes for content streaming.
- Keep active physics objects bounded.
- Profile on minimum target hardware before increasing density.

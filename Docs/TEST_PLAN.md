# Test Plan

## Character
- Can walk, run, sprint and jump.
- Cannot move through solid walls.
- Camera does not flip or clip excessively.
- Character remains controllable after respawn / scene load.

## Wallet
- Reject negative transactions.
- Reject transactions exceeding available cash.
- Gift amount is deducted exactly once.
- Repeated input cannot double-spend.
- Save/load preserves cash and bank balances.

## NPC interaction
- Nearest valid NPC is selected.
- Out-of-range NPC cannot be interacted with.
- Destroyed or disabled target is handled safely.
- NPC reaction plays once per accepted gift.

## Vehicles
- Vehicle accelerates, brakes and steers.
- Player can enter and exit safely.
- Vehicle ownership persists.
- Vehicle cannot be purchased twice accidentally.
- Vehicle controls are disabled when player is on foot.

## Properties
- Insufficient balance blocks purchase.
- Successful purchase deducts correct amount.
- Owned property remains owned after restart.
- Locked interiors cannot be entered.

## Performance
- Profile CPU, GPU, memory and frame time.
- Check object counts during money effects.
- Verify distant NPCs update less frequently.
- Test quality presets on target devices.

## Release gate
No milestone is complete until it compiles, passes its relevant tests, and has no known blocking issue hidden from the project owner.

# Test Plan — Android

## Build and device
- Android development build compiles and installs on a physical device.
- Record device model, Android version, Unity editor patch and build settings.
- App launches in landscape and handles supported aspect ratios/notches.
- App resumes correctly after backgrounding, calls and interruptions.

## Touch and character
- Virtual stick supports diagonal movement and recentres correctly.
- Camera drag does not conflict with UI buttons.
- Context action only triggers valid in-range target.
- Touch targets remain usable around safe areas and navigation gestures.

## Wallet and NPC
- Reject negative and unaffordable transactions.
- Gift is deducted exactly once; repeated taps cannot double-spend.
- Transaction history and balance survive app restart.
- NPC reaction plays once per accepted gift.

## Vehicles
- Touch throttle, brake and steering respond consistently.
- Enter/exit places player safely.
- Vehicle ownership persists after restart.
- Vehicle control UI appears only while driving.

## Save and lifecycle
- Save/load preserves progress after force-close where safe.
- App pause/background triggers safe save behaviour.
- Corrupt or older save falls back to backup or safe new game.
- Checkpoints restore mission state without duplicate rewards.

## Performance and stability
- Measure CPU/GPU frame time, memory, draw calls, loading stalls and battery/thermal behaviour.
- Test Low/Medium/High presets on representative devices.
- Check for memory growth during a 30-minute soak test.
- Verify NPC, traffic, particle and physics caps.
- Test district transitions and repeated enter/exit loops.

## Release gate
No milestone is complete until it compiles, relevant tests pass, and Android-facing work is installed and tested on physical hardware. Report measured results; do not claim untested compatibility.

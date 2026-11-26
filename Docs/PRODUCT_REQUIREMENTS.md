# Product Requirements — Sheru Bhai: Billionaire City

## Product summary

A third-person 3D open-world billionaire lifestyle simulator. The player controls Sheru Bhai, an original anthropomorphic white lion character with a confident, humorous personality and a recognizable white luxury suit / gold-accessory look.

The core fantasy is exploration, driving, collecting luxury assets, interacting with a lively city, gifting money, hosting events, and building a business/property empire.

## Core player loop

1. Explore the city on foot or in a vehicle.
2. Meet NPCs and discover activities.
3. Complete challenges, missions, and businesses to earn in-game money.
4. Buy vehicles, properties, outfits, and experiences.
5. Improve fame, relationships, and city reputation.
6. Unlock new districts, events, and luxury experiences.

## MVP scope (first playable milestone)

Must be playable before adding more content:
- Third-person character movement, camera orbit, jump and interaction.
- One compact city district with a safe, walkable layout.
- Three drivable vehicles with enter/exit and basic driving.
- Ten NPCs with idle/wander behavior and interaction prompts.
- Wallet and bank balance.
- Give-money interaction with confirmation and transaction history.
- Money-throw action using pooled visual pickups/effects.
- One purchasable mansion with an explorable interior.
- One garage that stores owned vehicles.
- At least five Hindi/Roman-Hindi dialogue lines.
- Save/load for player money, owned assets, mission state and player transform.

## Post-MVP systems

### World
- Districts: Billionaire Hills, Downtown, Royal Street, Shopping District, Beach City, Airport, Industrial Area, Village, Entertainment District.
- Day/night cycle and weather.
- Pedestrian and traffic simulation.
- Streaming / additive scene loading.

### Character
- Walk, run, sprint, jump, idle, interact, gift, throw cash, sit, talk, celebrate and dance animations.
- Outfits, jewellery, sunglasses and accessory customization.

### Vehicles
- Hypercars, supercars, sedans, SUVs, off-road vehicles, motorcycles, trucks, helicopters, jets and boats.
- Customization, repairs, garage storage, vehicle delivery, fuel as an optional gameplay setting.
- Flight and watercraft handling are later milestones, not MVP blockers.

### Economy
- Cash, bank balance, asset value, expenses and income.
- Shops, property purchases, businesses, upgrades and passive income.
- Prevent negative balances and duplicate purchase exploits.

### NPCs
- Citizen archetypes, shopkeepers, drivers, security, staff, family and VIPs.
- Distinct reactions to gifts, fame, relationship and context.
- Avoid violent crowd pile-ups: use crowd avoidance, clear reaction states and capped agent density.

### Fame and events
- Recognition, selfies, invitations, public events, parties, convoy appearances and charity missions.
- Fame must unlock content, not just display a number.

## Design principles

- The city must feel active but remain performant.
- NPC reactions should be varied and readable.
- Money effects should look spectacular without spawning thousands of physics objects.
- Interactions must be context-sensitive and accessible.
- All important UI controls must perform real actions.
- Avoid pay-to-win mechanics and real-money gambling.
- The tone is comedic, extravagant and non-realistic in its wealth fantasy.

## Out of scope for MVP

- A huge seamless AAA city.
- Hundreds of fully simulated NPCs.
- Full aircraft, yacht, casino and business simulation.
- Online multiplayer.
- Real-money economy or gambling.
- Exact reproduction of any existing game or creator's assets.

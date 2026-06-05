# Taking Tina For A Walk - Implementation Checklist

Source design: `TakingTinaForAWalk_GDD_v0.2.md`

This document turns the GDD into an implementation plan for the Unity prototype. The goal is to build the dog-walking game in stages, starting with the smallest playable loop and expanding only after the core leash/dog systems feel good.

## 0. Current Prototype Baseline

- [x] Unity 6 URP project exists.
- [x] Simple Rigidbody first-person player controller exists.
- [x] WASD movement, mouse look, and jump work on a test plane.
- [ ] Decide whether the final game remains first-person only or supports an optional third-person/debug camera.
- [ ] Create a clean prototype scene for game systems, separate from temporary movement tests.

## 1. Core Game Definition

The playable game is a first-person dog-walking sim where the player walks Tina through self-contained location maps. Each walk has a start point, distance objective, return-home phase, hazards, dog encounters, poop objective, and score screen.

Core win conditions per walk:

- [ ] Reach the location distance objective.
- [ ] Return to the start/home trigger after the objective is met.
- [ ] Survive without Tina attacking another dog.
- [ ] Survive without the player or Tina being hit by traffic.
- [ ] Avoid leash break/failure state.

Core score goals per walk:

- [ ] 1 star: complete the walk and survive.
- [ ] 2 stars: complete the walk and Tina poops at least once.
- [ ] 3 stars: complete the walk, Tina poops, all poop is picked up, and no encounter failures occur.

## 2. Stage 1 - Player Controller Foundation

Purpose: make the player feel stable before attaching Tina.

- [x] Rigidbody player movement.
- [x] Mouse look.
- [x] Jump.
- [x] Prevent double/triple jumps before landing.
- [x] Add sprint with stamina drain.
- [ ] Add slow walk.
- [ ] Add crouch or reach-lower interaction pose for pickup/petting.
- [ ] Add input actions for keyboard/mouse using the Unity Input System.
- [x] Add basic UI for stamina.
- [ ] Add pause/menu input.
- [ ] Add sensitivity, invert Y, and FOV settings.

Implementation notes:

- Keep movement physics-based.
- Expose tuning values in the Inspector.
- Use the Input System package already installed in the project.

## 3. Stage 2 - Tina Prototype

Purpose: prove that walking a dog is the actual game, not just first-person movement.

- [x] Create a placeholder Tina GameObject.
- [x] Add simple dog follow behavior.
- [ ] Add idle/walk/run states.
- [x] Add leash anchor on player hand/camera area.
- [x] Draw a visible leash between player and Tina.
- [x] Add leash max distance.
- [x] Add Tina speed limits so she can lag, follow, or pull.
- [ ] Add basic Tina audio hooks: pant, bark, huff, whine.
- [ ] Add debug UI for Tina state.

Minimum success test:

- [x] Player can walk around a plane with Tina following on a visible leash.
- [x] Tina does not clip constantly through the player.
- [x] Tina does not jitter heavily when close to the player.

## 4. Stage 3 - Leash And Pull System

Purpose: implement the main tension mechanic.

- [x] Create Tina excitement meter.
- [x] Add passive excitement accumulation while walking.
- [x] Add excitement ranges: calm, alert, restless, highly stimulated.
- [x] Add pull triggers from world objects.
- [x] Add pull states: light, medium, heavy, spike.
- [x] Add mash-to-counter mechanic.
- [x] Add pull timer.
- [x] Drag player toward Tina's pull direction during active pull.
- [x] Resolve successful pull resistance.
- [x] Resolve failed pull.
- [x] Track consecutive pull failures.
- [x] Add leash break fail condition.
- [ ] Add debug controls for forcing pull events.

Initial tuning targets from GDD:

- Mash threshold: 100.
- Mash gain per press: 12.
- Default pull timer: 6 seconds plus 0-3 seconds variance.
- Player speed during pull: 0.4x to 1.0x.

Minimum success test:

- [x] A tennis ball, food smell, or animal trigger can make Tina pull.
- [x] The player can mash Space to regain control.
- [x] Failing the mash visibly lets Tina win the pull.

## 5. Stage 4 - Stamina System

Purpose: make the human walker limited and location-sensitive.

- [x] Add max stamina.
- [x] Drain stamina while sprinting.
- [x] Recover stamina while walking.
- [x] Recover faster while standing still.
- [ ] Add bench/rest interaction.
- [x] Prevent sprint below lockout threshold.
- [x] Add forced slow-walk at zero stamina.
- [x] Add exhausted recovery delay before stamina regenerates.
- [ ] Support location modifiers, such as hot sand and snowshoe drain.

Initial tuning targets from GDD:

- Max stamina: 100.
- Sprint drain: 22/sec.
- Walking recovery: 13/sec.
- Standing recovery: 20/sec.
- Bench recovery: 35/sec.
- Sprint lockout threshold: 5.

## 6. Stage 5 - Poop System

Purpose: implement the signature objective and scoring requirement.

- [ ] Add poop-needed state per walk.
- [ ] Trigger pre-poop ritual only when excitement is high enough.
- [ ] Add false alarm outcome.
- [ ] Add actual poop outcome.
- [ ] Spawn poop pickup object.
- [ ] Add contextual pickup interaction.
- [ ] Track all poop piles for scoring.
- [ ] Reset Tina excitement after actual poop.
- [ ] Add simple animation/audio placeholders for ritual and poop.

Initial tuning targets from GDD:

- Pre-poop trigger excitement: 70+.
- Pre-poop random chance: 0.3/sec while above threshold.
- Ritual duration: 3.5 seconds.
- False alarm chance: 40%.
- Actual poop chance: 60%.
- Pickup distance: 2 meters.

Minimum success test:

- [ ] Tina eventually performs a pre-poop ritual.
- [ ] Sometimes it is a false alarm.
- [ ] Sometimes poop is spawned and can be picked up.
- [ ] Score changes based on pickup.

## 7. Stage 6 - Distance Objective And Walk Flow

Purpose: turn free movement into a complete level loop.

- [ ] Add walk start point.
- [ ] Track distance walked away from the start or along valid walk paths.
- [ ] Add location distance objective.
- [ ] Hide return-home trigger until distance objective is met.
- [ ] Add anti-cheese behavior if player tries to return too early.
- [ ] Add level complete trigger.
- [ ] Add fail states.
- [ ] Add restart flow.
- [ ] Add temporary score screen.

Initial distance objectives:

- Suburbs: 300 m.
- New York: 400 m.
- Tokyo: 350 m.
- Tropical: 250 m.
- Mountain/Winter: 400 m.

## 8. Stage 7 - NPCs, Hazards, And Encounters

Purpose: make the walk reactive.

- [ ] Create base interactable/trigger system.
- [ ] Create base NPC class or component.
- [ ] Add NPC detection ranges.
- [ ] Add jogger/walker/light pull NPC.
- [ ] Add dog walker NPC.
- [ ] Add traffic hazard.
- [ ] Add food-on-ground hazard.
- [ ] Add small animal spike-pull hazard.
- [ ] Add near-miss detection.
- [ ] Add level fail detection for serious collisions.

General detection targets from GDD:

- Human walker: 8 m.
- Jogger: 5 m.
- Kid: 6 m.
- Dog walker: 13 m notice range, 4.5 m encounter range.
- Loose cat: 10 m.
- Skateboarder: 7 m.

## 9. Stage 8 - Barking Battle Minigame

Purpose: implement the high-risk dog encounter.

- [ ] Trigger battle when Tina reaches encounter range with another dog.
- [ ] Add pull bar.
- [ ] Add rage bar.
- [ ] Add Space mash contribution.
- [ ] Add timed Q/E/F prompts.
- [ ] Add correct input reward.
- [ ] Add wrong input rage penalty.
- [ ] Add pull-bar decay.
- [ ] Add rage build over time.
- [ ] Resolve win.
- [ ] Resolve loss as level fail.
- [ ] Award points for avoided encounters and won battles.

Initial tuning targets from GDD:

- Notice range: 13 m.
- Escape range: 15 m.
- Battle trigger range: 4.5 m.
- Pull-bar target: 100.
- Rage-bar target: 100.
- Space mash gain: 4.5.
- Timing key gain: 13.
- Wrong timing key penalty: +8 rage.
- Rage build rate: 5 + 0.7 x level number per second.
- Pull-bar decay: 5/sec.
- Prompt timer: 1.3 seconds.

## 10. Stage 9 - Scoring And Progression

Purpose: close the loop after each walk.

- [ ] Add score manager.
- [ ] Award points for distance objective.
- [ ] Award points for poop.
- [ ] Award points for poop pickup.
- [ ] Award points for avoided encounters.
- [ ] Award points for won barking battles.
- [ ] Award points for resisted pulls.
- [ ] Award points for visited landmarks.
- [ ] Apply penalties for unpicked poop, eaten food, failed pulls, near misses, and startled NPCs.
- [ ] Calculate 1/2/3 star result.
- [ ] Add bonus objective support.
- [ ] Save best score and best star result per location.
- [ ] Add replay unlock flags.

Initial scoring targets:

- Reach distance objective: +1000.
- Tina pooped: +500.
- Each poop picked up: +300.
- Encounter avoided peacefully: +200.
- Barking battle won: +150.
- Pull resisted: +25.
- Landmark visited: +50.
- Extra item picked up: +100.
- Bench used: +25.
- Unpicked poop: -400.
- Tina ate food: -200.
- Pull failed: -50.
- Near miss with car: -150.
- NPC startled: -25.

## 11. Stage 10 - Suburbs Vertical Slice

Purpose: build one complete playable level before making the other four.

Required areas:

- [ ] Home street.
- [ ] Neighbor block.
- [ ] Tennis courts.
- [ ] Basketball court.
- [ ] Playground.
- [ ] Treehouse.
- [ ] Bosque trail.
- [ ] Dog park.

Required landmarks/triggers:

- [ ] Tennis court excitement spike.
- [ ] Dog park excitement spike.
- [ ] Playground/kids mild excitement.
- [ ] Basketball court mild excitement.
- [ ] Bosque trail mild excitement.
- [ ] Treehouse landmark.
- [ ] Running driveway car trigger.
- [ ] Trash bin/food smell variant.

Required scenarios:

- [ ] Mailman drive-by heavy pull.
- [ ] Tennis ball moment.
- [ ] Sprinkler hazard.
- [ ] Garage-opening car hazard.
- [ ] Dog park unleash and recall intro.
- [ ] Dog Walker Brian and Gus encounter.

Suburbs completion criteria:

- [ ] Full walk can be started, completed, failed, restarted, and scored.
- [ ] At least one of every core mechanic appears in a low-stakes form.
- [ ] 3-star result is possible.
- [ ] Designer can tune major values without code changes.

## 12. Stage 11 - Remaining Locations

Purpose: reuse proven systems with location-specific twists.

New York:

- [ ] Dense crowds.
- [ ] Traffic crossings and walk signals.
- [ ] Central Park dog run.
- [ ] Hot dog/pretzel vendor food hazards.
- [ ] Subway rumble.
- [ ] Pigeon/squirrel events.

Tokyo:

- [ ] Narrow residential alleys.
- [ ] Shrine calming zone and etiquette penalty.
- [ ] Wall cat spike-pulls.
- [ ] Train overhead event.
- [ ] Scramble crossing crowd wave.
- [ ] Vending machine pause.

Tropical:

- [ ] Hot sand stamina modifier.
- [ ] Off-leash beach zone.
- [ ] Wild chicken chase.
- [ ] Water hazard and lifeguard warning.
- [ ] Tidepool/crab moment.
- [ ] Café treat stop.
- [ ] Waterfall vista pause.

Mountain/Winter:

- [ ] Faster snow stamina drain.
- [ ] Warming hut recovery.
- [ ] Tina excitement cap and reduced pull strength.
- [ ] Thin ice hazard.
- [ ] Deer hold-still event.
- [ ] Sled dog team bond moment.
- [ ] Icy paws behavior.
- [ ] Footprints in snow.

## 13. Stage 12 - Cutscenes And Meta Flow

Purpose: connect levels into the intended Hitman-style structure.

- [ ] Add main menu.
- [ ] Add level select.
- [ ] Add opening cutscene placeholder.
- [ ] Add pre-location cutscene placeholders.
- [ ] Add final cutscene placeholder.
- [ ] Add credits.
- [ ] Add skip logic for replayed cutscenes.
- [ ] Save completed locations.
- [ ] Unlock next location after completion.

Recommended cutscene style from GDD:

- Motion-comic/parallax illustration.
- Short, skippable after first viewing.
- Used for story and location setup, not mechanical teaching.

## 14. Stage 13 - Polish And Accessibility

- [ ] Add final dog model and animations.
- [ ] Add first-person hand/leash visuals.
- [ ] Add UI art for stamina, excitement, leash pull, barking battle, prompts, score, and stars.
- [ ] Add audio for Tina, leash tension, hazards, UI, and environments.
- [ ] Add camera shake toggle.
- [ ] Add head bob toggle.
- [ ] Add remappable keyboard controls.
- [ ] Add gamepad controls and prompt swapping.
- [ ] Add FOV slider.
- [ ] Add mouse/gamepad sensitivity sliders.
- [ ] Add invert Y.
- [ ] Add photo mode if kept in 1.0 scope.

## 15. Production Decisions To Lock Early

- [ ] Confirm final fifth location: Mountain/Winter or replacement.
- [ ] Confirm first-person only vs optional third-person mode.
- [ ] Confirm whether voice acting exists.
- [ ] Confirm cutscene production style.
- [ ] Confirm launch scope for bonus objectives.
- [ ] Confirm whether time-of-day variants are launch scope.
- [ ] Confirm whether weather variants are launch scope.
- [ ] Confirm whether photo mode is launch scope.
- [ ] Confirm target visual asset strategy: custom, Asset Store, or hybrid.

## 16. Suggested Build Order

1. Player + stamina.
2. Tina follow + visible leash.
3. Excitement + pull events.
4. Poop objective.
5. Distance objective + return-home loop.
6. Scoring + stars.
7. Suburbs graybox.
8. Suburbs vertical slice.
9. Barking battle.
10. Remaining locations.
11. Cutscenes/meta flow.
12. Polish, accessibility, optimization.

## 17. Immediate Next Tasks

- [ ] Create a dedicated prototype scene.
- [x] Add sprint and stamina to the current player controller.
- [x] Create placeholder Tina capsule/model.
- [x] Implement basic Tina follow.
- [x] Draw a simple leash line.
- [x] Add a debug excitement meter.
- [x] Add one test pull trigger on the plane.
- [ ] Add one test poop trigger/debug button.
- [ ] Add a temporary HUD for stamina, excitement, and objective text.

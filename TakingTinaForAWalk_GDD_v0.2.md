**TAKING TINA FOR A WALK**

*Gameplay Design Document*

First-person dog walking sim · 5 locations · Hitman-style structure

Version 0.2 — Gameplay Focus

# **0 — How to Use This Doc**

This is the gameplay design document. Story content lives elsewhere; this doc is for the mechanics, locations, and systems you and your coder will iterate on together.

## **Tabs**

Each numbered H1 section is designed to become its own Google Docs tab. Upload to Drive → open with Google Docs → click the tabs icon in the left sidebar → add one tab per H1.

## **Editing Mechanics**

All tweakable numbers live in tables with a center column highlighted yellow — those are the values to edit. Change the number in the yellow cell, that's the new game value. Examples: stamina drain rate, excitement gain per landmark, distance objective per level.

## **Conventions**

* **Yellow cell** \= editable parameter value

* **Blue callout** \= design rule or summary

* **Tina** \= the Samoyed (the player's dog)

* **Player** \= the human walker (first person, only hand visible)

# **1 — Game at a Glance**

## **Pitch**

Walk Tina, a willful Samoyed, through five different real-world locations. Each walk is its own self-contained level (Hitman-style hub map). Keep Tina from eating people or other dogs. Make sure he poops. Pick up after him. Earn stars based on how clean the walk goes.

## **Core Loop (per location)**

1. Cutscene plays — sets up where you are and why you're walking here.

2. Spawn at the location's start point with Tina on leash.

3. Walk through multiple zones in the level, encountering NPCs, landmarks, and other dogs.

4. Manage Tina's excitement so he doesn't attack other dogs, get hit by traffic, or pull free.

5. Make sure he poops at some point (and pick it up — bonus score).

6. Reach the level's distance objective.

7. Return-to-start trigger appears. Walk home.

8. Level ends → score screen → next cutscene → next location.

## **Main Player Goals — Every Walk**

* **Don't let Tina eat anyone.** Failing this fails the level.

* **Get Tina to poop.** Required for a 2-star+ result.

* **Pick up the poop.** Required for 3-star result. Worth bonus points per pickup.

* **Reach the distance objective.** Required to complete the level.

* **Don't get hit by a car / get Tina hit.** Fails the level.

## **Game Length**

5 walks at roughly 15–25 minutes each \= \~2 hours main story. Replay value comes from chasing 3-star results, hidden landmarks, and time-of-day variants per location.

| *Design pillar: every mechanic must reinforce that the player is on a leash with a willful dog. If a feature would fit in a generic walking sim, it doesn't belong here.* |
| :---- |

# **2 — Game Structure**

## **Flow Diagram**

The game is structured like Hitman: World of Assassination. Each location is bookended by short cutscenes. There is no open hub — you move from location to location via cutscene transitions.

| \# | What Plays | Approximate Length |
| :---- | :---- | :---- |
| 1 | Opening cutscene — game intro, meet Tina | 60–90 sec |
| 2 | Cutscene 1 — Suburbs intro | 30–45 sec |
| 3 | Location 1: Suburbs (gameplay) | 15–20 min |
| 4 | Cutscene 2 — transition to New York | 30–45 sec |
| 5 | Location 2: New York (gameplay) | 20–25 min |
| 6 | Cutscene 3 — transition to Japan | 30–45 sec |
| 7 | Location 3: Tokyo, Japan (gameplay) | 20–25 min |
| 8 | Cutscene 4 — transition to Tropical | 30–45 sec |
| 9 | Location 4: Tropical (gameplay) | 15–20 min |
| 10 | Cutscene 5 — transition to Mountain | 30–45 sec |
| 11 | Location 5: Mountain / Winter (gameplay) | 20–25 min |
| 12 | Final cutscene — story payoff | 90–120 sec |
| 13 | Credits | — |

## **Locations at a Glance**

| Level | Setting | Climate | Defining Mechanic Twist |
| :---- | :---- | :---- | :---- |
| 1 | Suburbs (Beacon Park / Irvine) | Mild / sunny morning | Tutorial. Cars in driveways. Tennis court excitement spike. |
| 2 | New York City | Cool / autumn | Dense crowds, traffic, subway grates, hot dog vendors. |
| 3 | Tokyo, Japan | Mild / evening neon | Polite-society pressure, vending machines, shrine etiquette. |
| 4 | Tropical (Hawaii / Bali) | Hot / humid | Hot sand mechanic, off-leash beach hours, wild chickens. |
| 5 | Mountain / Winter (suggested) | Cold / snow | Faster player stamina drain, icy paws, wildlife. |
| **5th location is a suggestion.** Snow/mountain gives the strongest mechanical contrast against the other four. Swap if you want — European city, desert, harbor town, etc. would all work. Just keep climate/biome variety as the principle. |  |  |  |

## **Cutscene Format**

Cutscenes are short (30–90 sec), non-interactive, and serve only to:

* Establish where the player has just arrived

* Set up Tina's mood / energy for this walk

* Carry the story (story content TBD by Gaurav — design doc covers structure only)

All cutscenes are skippable on second-and-later playthroughs.

# **3 — Core Mechanics**

Every value in the yellow column is editable. These are the levers your designer can pull when balancing.

## **Stamina (Player)**

The player has a stamina pool that depletes when sprinting and recovers when walking or stopped. Low stamina \= forced slow walk.

| Parameter | Value | Notes |
| :---- | :---- | :---- |
| Max stamina | **100** | Full bar |
| Walk drain | **0 / sec** | Walking doesn't cost stamina |
| Sprint drain | **22 / sec** | Holding Shift / R-trigger |
| Walking recovery | **13 / sec** | Recovery while walking at normal pace |
| Standing recovery | **20 / sec** | Recovery while standing still |
| Bench recovery | **35 / sec** | Recovery while sitting on a bench |
| Sprint lockout threshold | **5** | Can't start sprinting below this value |
| Forced slow-walk threshold | **0** | Sprint cuts off entirely |

## **Excitement (Tina)**

Tina has an excitement meter that builds from time and environmental triggers. Higher excitement \= more pulling, more sniffing, more likely to poop. Excitement resets after a poop.

| Parameter | Value | Notes |
| :---- | :---- | :---- |
| Max excitement | **100** | Full bar |
| Passive accumulation | **1.2 / sec** | Always rising while walking |
| Reset on poop | **→ 0** | Pooping fully clears the meter |
| Reset on successful pull-win | **−20** | Beating Tina in a pull tug drops it |
| Lost encounter spike | **→ 100** | Failed barking match maxes it out |

### **Excitement Effects (by current value)**

| Range | Behavior |
| :---- | :---- |
| 0 – 30 | Calm. Walks at player's pace. Occasional contented huff. |
| 30 – 60 | Alert. More frequent sniffing. Tail up. |
| 60 – 80 | Restless. Random pulls become more likely. Sniff events more frequent. |
| 80 – 100 | Highly stimulated. Will pull at any trigger. Pre-poop ritual becomes likely. Pulls are stronger. |

## **Leash & Pull System**

Tina has multiple pull states. When a pull triggers, the player must mash a key to counter it before a timer runs out. Different triggers have different intensities.

| Parameter | Value | Notes |
| :---- | :---- | :---- |
| Mash threshold | **100** | Total mash points needed to break the pull |
| Mash gain per press | **12** | How many points each press adds |
| Pull timer (default) | **6.0 sec** | How long player has to mash before pull resolves |
| Pull timer (random extra) | **\+0 to 3 sec** | Random variance per pull |
| Player speed during pull | **× 0.4 to × 1.0** | Drags player in pull direction |
| Leash break threshold | **120 consecutive pull-failures** | Game over for the walk |

### **Pull Types**

| Trigger | Intensity | Player Outcome on Failure |
| :---- | :---- | :---- |
| Distant scent of interest | Light | Tina drifts off course briefly, no real consequence |
| Direction Tina prefers | Light–Medium | Player diverted, mild path detour |
| Spotted another dog (far) | Medium | Player pulled toward dog, increases encounter risk |
| Spotted another dog (close) | Heavy | Forces encounter initiation |
| Squirrel / fast small animal | Spike | Brief but extreme pull, \~2 sec duration |
| Food on ground (DTLA-style) | Heavy | Tina will eat it if pull succeeds |

## **Poop System**

Tina needs to poop at least once per walk. The pre-poop ritual has tension — circling, intense sniffing — but it might be a false alarm. Picking up the poop earns bonus points.

| Parameter | Value | Notes |
| :---- | :---- | :---- |
| Pre-poop trigger excitement | **≥ 70** | Pre-poop ritual only starts above this |
| Pre-poop random chance (per sec, above threshold) | **0.3** | Probability of triggering when in range |
| Pre-poop ritual duration | **3.5 sec** | Tina sniffs intensely |
| False alarm chance | **40%** | Ritual resolves as just a pee/sniff |
| Actual poop chance | **60%** | Ritual resolves as actual poop |
| Poop animation duration | **2.5 sec** | Tina is vulnerable during this — exposed to traffic/NPCs |
| Poop pickup window | **Any time during walk** | Can be picked up later, doesn't time out |
| Poop pickup distance | **2.0 m** | Player must be within this range to pick up |

## **Distance & Anti-Cheese**

Each location has a minimum distance from start. Tina won't agree to return home until that's met. If the player tries to head home too early, Tina plants and pulls in the opposite direction.

| Parameter | Value | Notes |
| :---- | :---- | :---- |
| Suburbs distance | **300 m** | Tutorial level |
| NYC distance | **400 m** | Big city, longer walk |
| Tokyo distance | **350 m** | Dense, varied |
| Tropical distance | **250 m** | Hot climate fatigue |
| Mountain distance | **400 m** | Long trails |
| Anti-cheese threshold | **30 m** | Below this, going home is free (no protest) |
| Anti-cheese protest range | **30 – objective** | Tina pulls opposite direction |

## **Encounters with Other Dogs (Barking Battle)**

When Tina gets close enough to certain dogs, a barking-battle minigame triggers. The player must time key presses to win — pull Tina's attention back to the player. Losing means Tina attacks (level fail).

| Parameter | Value | Notes |
| :---- | :---- | :---- |
| Detection range (sees dog) | **13 m** | Tina starts pulling, can still avoid |
| Avoidance range (escape) | **15 m** | If player exits this, encounter cancels — bonus points |
| Encounter trigger range | **4.5 m** | Mandatory barking battle starts |
| Battle: pull-bar target | **100** | Win condition |
| Battle: rage-bar target | **100** | Loss condition |
| Battle: Space mash gain | **\+4.5** | Each Space press adds this to pull bar |
| Battle: timing key gain | **\+13** | Each correct Q/E/F press adds this to pull bar |
| Battle: wrong timing key penalty | **\+8 rage** | Pressing the wrong Q/E/F when prompted |
| Battle: rage build rate | **5 \+ 0.7 × level\# / sec** | Rage rises faster on later levels |
| Battle: pull-bar decay rate | **5 / sec** | Pull bar drops when not pressing |
| Battle: key prompt timer | **1.3 sec** | How long each Q/E/F prompt is active |

## **NPC Detection Ranges (General)**

| NPC Type | Tina React Range | Effect |
| :---- | :---- | :---- |
| Other walkers (humans) | 8 m | Tina notices, light excitement up |
| Jogger passing | 5 m | Tina alert, may light pull |
| Kid | 6 m | Tina curious, light pull toward |
| Dog walker (with dog) | 13 m / 4.5 m | Spot range / encounter trigger |
| Loose cat | 10 m | Spike pull, like squirrel |
| Skateboarder | 7 m | Tina alarm, may pull away |

# **4 — Scoring System**

Each location is scored 0–3 stars on the first completion. Hidden bonus stars unlock on replay. All point values below are editable.

## **Point Events**

| Event | Points | Notes |
| :---- | :---- | :---- |
| Reach distance objective | **\+1000** | Required to finish |
| Tina pooped (at least once) | **\+500** | Required for 2-star |
| Each poop pile picked up | **\+300** | Per pile, no cap |
| Encounter avoided peacefully | **\+200** | Walked away from a spotted dog before barking battle |
| Barking battle won | **\+150** | Beat the minigame |
| Pull resisted successfully | **\+25** | Per individual pull won |
| Visited a landmark | **\+50** | Per unique landmark visited per walk |
| Picked up extra item (treat bag, lost ball, etc.) | **\+100** | Per item |
| Used bench / rest stop | **\+25** | Once per bench per walk (encourages exploration) |

## **Point Penalties**

| Event | Penalty | Notes |
| :---- | :---- | :---- |
| Each unpicked poop pile | **−400** | Bigger penalty than pickup bonus — incentive to clean up |
| Tina ate food off ground | **−200** | Vet bill flavored |
| Pull failed (Tina won) | **−50** | Per failure |
| Near-miss with car | **−150** | Tina or player came too close |
| NPC startled (jogger near miss) | **−25** | Brief NPC reaction |
| Tina attacked another dog (FAIL) | **Level fail** | − |
| Got hit by a car (FAIL) | **Level fail** | − |
| Leash broke (FAIL) | **Level fail** | − |

## **Star Thresholds**

| Stars | Score Required | Conditions |
| :---- | :---- | :---- |
| ★ | **1000+** | Reached objective. Survived the walk. |
| ★★ | **2000+** | Above \+ Tina pooped at least once |
| ★★★ | **3500+** | Above \+ all poops picked up \+ no encounter failures |
| Bonus ★ | **Special** | Hidden objectives per location (see location sections) |

## **Replay Unlocks**

* Time-of-day variants per location (dawn / noon / dusk / night where appropriate)

* Weather variants (rain, fog, wind — affect mechanics, see location sections)

* Special bonus objectives revealed after first 3-star completion

* Cosmetics: leash colors, collar variants, player hand sleeves

# **5 — Controls**

Controls for both PC (keyboard \+ mouse) and console (gamepad — Xbox / PS5 / Switch Pro).

## **Movement & Camera**

| Action | PC | Gamepad |
| :---- | :---- | :---- |
| Walk | W A S D | Left stick |
| Sprint (hold) | Shift | Right trigger (R2 / RT) |
| Slow walk (hold, for quiet moments) | Right mouse button | Left trigger (L2 / LT) |
| Look | Hold Left Mouse \+ Mouse | Right stick |
| Crouch (for petting / pickup) | Ctrl | B / Circle |

## **Tina Interactions**

| Action | PC | Gamepad |
| :---- | :---- | :---- |
| Mash to counter pull / barking battle | Space | A / X (south button) |
| Timing keys during barking battle | Q / E / F | X / Y / B (face buttons) |
| Pet Tina (when close) | P | D-pad up |
| Recall whistle (off-leash zones) | G | D-pad down |
| Treat (if equipped) | T | D-pad left |

## **World Interactions**

| Action | PC | Gamepad |
| :---- | :---- | :---- |
| Pick up poop / item (contextual) | E | Y / Triangle |
| Talk to NPC / read sign (contextual) | F | X / Square |
| Sit on bench | E (when prompted) | Y / Triangle (when prompted) |
| Pause / menu | Esc | Start / Menu / Options |
| Journal / map peek | Tab | Back / View / Select |
| Photo mode | F12 (default, configurable) | L3 \+ R3 (click both sticks) |

## **Sensitivity & Accessibility**

* Mouse sensitivity slider (default 1.0, range 0.1–3.0)

* Gamepad sensitivity slider (default 1.0, range 0.1–3.0)

* Invert Y option (mouse and gamepad)

* FOV slider 60°–85° (default 70°)

* Head bob on/off

* Camera shake on/off

* Full remapping (PC) — gamepad layout uses standard prompts (Xbox by default, PS5 / Switch swap automatically)

# **6 — Cutscenes**

Cutscenes are short, non-interactive narrative beats between levels. The structure is fixed; the story content is TBD.

## **Cutscene Types**

| \# | Type | Length | Purpose |
| :---- | :---- | :---- | :---- |
| 1 | Opening cutscene | 60–90 sec | Game intro. Establish player \+ Tina. |
| 2–5 | Transition cutscenes | 30–45 sec each | One before each new location. Establishes setting. |
| 6 | Final cutscene | 90–120 sec | Story payoff. Plays after Mountain level. Leads to credits. |

## **Recommended Visual Style**

Motion-comic / parallax illustration style (like Hitman: World of Assassination's pre-mission briefings). Beautiful, hand-painted, evocative — but cheaper and faster to produce than full 3D animated cutscenes. Matches the painterly stylized look of the gameplay.

## **Skippable**

All cutscenes skippable on second-and-later playthroughs. First playthrough plays them in full.

# **7 — Location 1: The Suburbs (Beacon Park, Irvine)**

## **Overview**

Tutorial location. A planned community morning walk — quiet residential streets, manicured lawns, palm trees, tennis courts, parks. The level introduces every core mechanic in a low-stakes environment.

| Property | Value |
| :---- | :---- |
| Map size | \~500 × 500 m |
| Distance objective | 300 m from home |
| Time of day | 7:30 AM, late spring |
| Climate | Mild, light fog burning off |
| Estimated playtime | 15–20 min |

## **Areas to Explore**

| Area | Description |
| :---- | :---- |
| Home street | Starting block. Tina's house. Mailbox, driveway, porch with lamp. |
| Neighbor's block | Pastel stucco houses, driveways with parked cars (some drive off mid-walk). |
| Tennis Courts | Major excitement spike — Tina is obsessed with the ball sounds. |
| Basketball Court | Smaller excitement boost. Kids playing in some variants. |
| Playground | Kids climbing. Tina curious but well-behaved here. |
| Treehouse | Red slide, climb wall with colored grips, ladder. Visual landmark. |
| Bosque Trail | Curved path along the park. Hills, a tunnel, more natural terrain. |
| Dog Park | Off-leash zone. Tina can be unleashed in a fenced area. Recall mechanic intro. |

## **Landmarks & Excitement Modifiers**

Tina's excitement gets a boost when near these. Values are per-second while inside the landmark's radius.

| Landmark | Excitement / sec | Radius |
| :---- | :---- | :---- |
| Tennis courts (signature) | **\+2.0** | 25 m |
| Dog park (other dogs in zone) | **\+2.5** | 20 m |
| Playground (kids) | **\+0.8** | 15 m |
| Basketball court (game in progress) | **\+0.5** | 12 m |
| Bosque Trail (open path) | **\+0.2** | 5 m |
| Treehouse | **\+0.3** | 10 m |
| Driveway (car running) | **\+0.4** | 8 m |
| Trash day (Wednesdays only) | **\+1.0** | 5 m around bins |

## **Unique NPCs (only in this location)**

| NPC | Behavior |
| :---- | :---- |
| The Tennis Coach | Recurring NPC. Always near courts. Friendly to Tina. |
| Power Walker Couple | Pair walking briskly. Won't stop, will avoid Tina. |
| The Treehouse Kid | Always playing on the treehouse. Will wave at Tina. |
| Dog Walker Brian | Walking a black lab named Gus. The recurring barking-battle dog. |
| Mailman | Drives a small white truck. Tina's known enemy. |

## **Unique Interactions & Scenarios**

* Mailman drive-by: when the mail truck passes, Tina pulls hard. Avoiding a pull-failure gives bonus points.

* Trash day (in some variants): trash bins on the curb. Tina wants to sniff them. Some have food smells (heavy pull trigger).

* The tennis ball moment: at the tennis courts, a ball may roll out onto the sidewalk. Player must redirect Tina past it without him grabbing it.

* Sprinkler hazard: some lawns have sprinklers that turn on as Tina walks past. Tina hates getting sprayed.

* Garage opening: a parked car may suddenly start its engine and reverse out of a driveway. Near-miss potential.

* Dog park unleash: Tina can be unleashed inside the fenced dog park. New mechanic: whistle to recall. Off-leash time bonus if Tina comes back on first whistle.

## **Basic Activities (happen across all walks)**

* Tina sniffs at fire hydrants, shrubs, mailboxes

* Joggers pass by — light pull events

* Other dog walkers cross paths — encounter triggers

* Pre-poop ritual may start at any time (depends on excitement)

* Cars pass at intersections — stop sign etiquette

## **Hazards**

| Hazard | Consequence |
| :---- | :---- |
| Mail truck | Triggers heavy pull. Near-miss penalty if not controlled. |
| Garage-exiting car | Can hit player if not avoided. Level fail if struck. |
| Sprinkler | Wets Tina — mild excitement penalty, no real damage. |
| Skateboarder | Tina may bolt sideways. Light pull. |

## **Bonus Objectives (replay)**

* Visit all 6 landmarks in one walk

* Complete the walk without Tina pulling once

* Recall Tina on the first whistle in the dog park

* Pick up poop within 5 sec of Tina pooping ("clean walker" bonus)

# **8 — Location 2: New York City**

## **Overview**

Dense urban walk. Mix of Central Park's open space and Manhattan's tight street grid. The most chaotic location — lots of NPCs, traffic, food smells, subway sounds. Tina is overstimulated almost everywhere.

| Property | Value |
| :---- | :---- |
| Map size | \~600 × 600 m |
| Distance objective | 400 m from start |
| Time of day | Late afternoon, autumn |
| Climate | Cool, breezy, leaves on ground |
| Estimated playtime | 20–25 min |

## **Areas to Explore**

| Area | Description |
| :---- | :---- |
| Brownstone street | Starting area. Narrow tree-lined street, parked cars, stoops with sitters. |
| Avenue crossing | First major intersection. Heavy traffic, walk signals matter. |
| Central Park entrance | Iconic gates. Excitement jumps when entering. |
| Central Park lawn | Open grass area. Frisbees, picnickers, kids playing. |
| Bow Bridge area | Calmer water-side path. Lower excitement zone. |
| Dog Run | Fenced off-leash dog area. Multiple dogs — encounter density is high here. |
| Hot dog vendor row | Strong food smells. Tina pulls. Chicken bones on ground (hazard). |
| Subway grate stretch | Periodic loud underground rumbles. Tina spooks. |

## **Landmarks & Excitement Modifiers**

| Landmark | Excitement / sec | Radius |
| :---- | :---- | :---- |
| Hot dog vendor | **\+2.5** | 10 m |
| Central Park dog run | **\+3.0** | 30 m |
| Pretzel vendor | **\+1.8** | 10 m |
| Subway grate (active) | **\+1.5** | 5 m (loud rumble) |
| Bow Bridge / quiet path | **−0.3 (calming)** | 20 m |
| Street musician | **\+0.8** | 15 m |
| Pigeon flock | **\+1.5 burst** | Wherever pigeons gather |
| Squirrel sighting | **\+5.0 spike** | Spawns dynamically in park |

## **Unique NPCs**

| NPC | Behavior |
| :---- | :---- |
| Hot dog vendor | Won't stop you, but Tina wants what he's selling. |
| Park busker | Plays saxophone. Stops Tina (curious). |
| Carriage horse driver | Carriage with horse on park road. Tina nervous, may pull away. |
| Park ranger | Will scold the player if Tina behavior is bad (audio cue, no real penalty). |
| Reactive small-dog owner | Has an aggressive Pomeranian. Recurring barking battle. |
| The skateboarder kid | Whips past — Tina may bolt. |

## **Unique Interactions & Scenarios**

* Chicken bone hazard: dropped chicken bones on the sidewalk (especially near vendors). If Tina pulls and reaches one, he eats it — point penalty \+ brief consequence.

* Subway rumble: every 60–90 seconds a train passes underground. Tina freezes or bolts depending on excitement level.

* Pigeon explosion: walk into a flock of pigeons. They scatter dramatically. Tina goes high alert.

* Off-leash dog run: enter the dog run, optionally unleash Tina. Multiple dogs at varying friendliness. Recall mechanic.

* Crosswalk timing: at intersections, the walk signal counts down. Crossing on red triggers a near-miss event.

* The squirrel chase: random spawn in the park. Tina pulls hard. Stopping him in time \= bonus.

* Horse carriage encounter: passing a carriage horse. Tina nervous — a different kind of pull (pulling AWAY).

## **Basic Activities**

* Joggers everywhere in the park

* Pretzel cart smells trigger sniffs

* Other dog walkers — high density

* Pre-poop ritual triggers (often, given high excitement environment)

* Cars at every intersection — stop signs and lights

## **Hazards**

| Hazard | Consequence |
| :---- | :---- |
| Chicken bone / dropped food | Tina eats if reached — penalty |
| Traffic on avenues | Heavy. Crossing wrong \= level fail |
| Cyclist on park path | Near miss — penalty if too close |
| Subway rumble | Spooks Tina, may pull sideways into traffic |
| Aggressive small dog | Encounter, can escalate |

## **Bonus Objectives**

* Walk through Central Park without entering the dog run (avoid the easy chaos)

* Survive 3 squirrel spawns without a pull-failure

* Cross 5 intersections at the walk signal (no near-misses)

* Avoid all chicken bones across the whole walk

# **9 — Location 3: Tokyo, Japan**

## **Overview**

A dusk walk through a residential Tokyo neighborhood (think Daikanyama or Shimokitazawa) into a small shrine and out to a busy crossing. Cultural pressure: NPCs are very polite, very quiet, and Tina's misbehavior is socially loud here in a way it isn't in NY.

| Property | Value |
| :---- | :---- |
| Map size | \~550 × 550 m |
| Distance objective | 350 m from start |
| Time of day | Dusk → early evening, neon lighting up |
| Climate | Mild, slight humidity, falling cherry blossom petals (season-locked spring) |
| Estimated playtime | 20–25 min |

## **Areas to Explore**

| Area | Description |
| :---- | :---- |
| Residential alley | Starting area. Narrow streets, vending machines, low fences with cats on top. |
| Cherry tree park | Small park with cherry trees. Locals having hanami (picnics) at sunset. |
| Shrine entrance | Quiet stone steps leading up to a small shrine. Etiquette zone. |
| Shrine grounds | Tranquil. Tina must be controlled — excitement penalty zone. |
| Back-street shopping arcade | Small shops, restaurants, food smells (yakitori, ramen). |
| Scramble crossing | Mini Shibuya-style crossing. Crowds in waves on the walk signal. |
| Convenience store front | Konbini. Bright fluorescent light, automatic doors, food smells. |
| Train-line bridge underpass | Trains pass overhead periodically — loud. |

## **Landmarks & Excitement Modifiers**

| Landmark | Excitement / sec | Radius |
| :---- | :---- | :---- |
| Yakitori grill (in arcade) | **\+2.2** | 12 m |
| Ramen restaurant doorway | **\+1.8** | 10 m |
| Cherry blossom park | **\+0.5** | 20 m |
| Shrine grounds (REVERSE — calming) | **−0.5 (calming)** | 25 m |
| Konbini doorway | **\+1.5** | 8 m |
| Scramble crossing (waiting) | **\+1.2** | during wait |
| Train overhead | **\+1.0 (spike)** | 10 m, when passing |
| Cat on a wall (random spawn) | **\+3.5 spike** | 5 m |

## **Unique NPCs**

| NPC | Behavior |
| :---- | :---- |
| Shrine attendant | Bows. Will give a disapproving look if Tina barks here. |
| Yakitori chef | Behind the grill. Won't engage but Tina is drawn. |
| Salaryman with briefcase | Walking briskly. Avoids Tina entirely. |
| Schoolkids in uniform | Will giggle and want to pet Tina. Friendly encounter. |
| Wall cat | Sits on a wall. Tina spike-pulls when seen. |
| Shiba Inu walker | Recurring NPC. Very polite dog walker. Tina respects this dog. |
| Drunk salaryman (evening only) | Loud, may approach Tina — Tina nervous. |

## **Unique Interactions & Scenarios**

* Shrine etiquette: the shrine grounds reduce excitement (calming effect). However, if Tina barks here, it's a culturally loud moment — small score penalty \+ disapproving NPC reaction.

* Wall cat: random spawn on top of low walls or fences. Tina spike-pulls. Especially tricky in narrow alleys.

* Train overhead: every 90–120 sec a train passes on an elevated line. Tina freezes or sniffs the air.

* Scramble crossing: when the walk signal turns green, hundreds of NPCs move at once. Tina overstimulates. Crossing without panic-pull \= bonus.

* Vending machine pause: player can buy a drink from a vending machine. Tina sits patiently. Small stamina/excitement bonus to player.

* Cherry blossom petal drift: cosmetic moment. Petals fall, drifting visibly. Photo mode candidate.

* Schoolkids encounter: kids approach to pet Tina. Player chooses to allow or decline. Allowing \= friendly bond moment (small bonus, slight excitement up).

## **Basic Activities**

* Cats appearing on walls and rooftops

* Salarymen / locals passing politely

* Pre-poop ritual (with extra etiquette pressure — pooping near a shrine triggers a stronger reaction)

* Food cart and restaurant smells

* Other dog walkers — typically smaller breeds in Tokyo

## **Hazards**

| Hazard | Consequence |
| :---- | :---- |
| Wall cat | Spike pull. Difficult to counter. |
| Cyclist in narrow alley | Near miss — penalty |
| Drunk salaryman (evening) | Tina nervous, may bolt |
| Scramble crossing chaos | Pull-failure risk during signal |
| Shrine bell ring (random) | Loud sound — Tina alarm |

## **Bonus Objectives**

* Walk through the shrine grounds without Tina making a sound

* Avoid all wall cats spawned during the walk

* Cross the scramble crossing without a pull-failure

* Pet 3+ schoolkids' offered hands

# **10 — Location 4: Tropical (Hawaii / Bali)**

## **Overview**

A beach \+ jungle walk. Strong contrast to the other levels — heat, off-leash sections, wild animals (chickens, geckos), and water hazards. Tina LOVES this place but the climate exhausts the player faster.

| Property | Value |
| :---- | :---- |
| Map size | \~500 × 500 m |
| Distance objective | 250 m from start (shorter, climate adjusted) |
| Time of day | Mid-morning, full sun |
| Climate | Hot, humid, breezy |
| Estimated playtime | 15–20 min |

## **Areas to Explore**

| Area | Description |
| :---- | :---- |
| Resort path | Starting area. Manicured tropical landscaping, palm shadows. |
| Beach access stairs | Wooden stairs from cliff down to beach. Excitement builds. |
| Open beach | Off-leash hours active. Tina can be unleashed. Surf, sand, beachgoers. |
| Tide pools | Rocky area. Crabs, sea life. Tina curious but careful (slippery rocks). |
| Lifeguard tower | Landmark. Lifeguard NPC present. |
| Jungle trail | Inland path through palms and ferns. Quieter, shadier. Wild chickens here. |
| Waterfall viewpoint | Endpoint landmark. Quiet, scenic. Tina sits and stares. |
| Beach café / shack | Buys frosty paws (treat) for Tina. Small bonus. |

## **Landmarks & Excitement Modifiers**

| Landmark | Excitement / sec | Radius |
| :---- | :---- | :---- |
| Open beach (off-leash mode) | **\+1.5** | anywhere on beach |
| Tide pools | **\+1.2** | 10 m |
| Wild chicken (jungle trail) | **\+4.0 spike** | spawned dynamically |
| Surfer crossing path | **\+1.0** | 8 m |
| Waterfall viewpoint | **−0.5 (calming)** | 15 m |
| Beach café (treats) | **\+0.8** | 5 m |
| Other off-leash dog | **\+2.0** | 12 m |
| Gecko on a wall | **\+1.5 spike** | 3 m |

## **Unique NPCs**

| NPC | Behavior |
| :---- | :---- |
| Lifeguard | On tower. Whistles if Tina goes near water. Player penalty if ignored. |
| Surfer with board | Walks across path with board. Tina curious. |
| Café owner | At beach shack. Player can buy a treat for Tina. |
| Beachgoer family | Kids may want to pet Tina. Bonus encounter. |
| Wild chicken | Skitters across paths. Tina spike-pulls hard. |
| Local with off-leash dog | Friendly. Off-leash encounter — different dynamic from leashed. |
| Tide pool kid | Squatting at tidepools. Won't notice Tina. |

## **Unique Interactions & Scenarios**

* Hot sand mechanic: walking on sand drains player stamina \~50% faster. Beach café has a water bowl that pauses drain briefly.

* Off-leash beach hours: full beach area is off-leash. Tina runs free within radius of player. Recall whistle key mechanic. Best moment for photo mode.

* Wild chicken chase: random spawn on jungle trail. Tina goes wild. Chickens scatter. The escape mechanic — let her chase a little (controlled) for points, or hold her back (different points).

* Water hazard: stepping into ocean waves wets Tina's paws — small excitement bump \+ Tina shakes off when out. Stepping in deeper triggers lifeguard whistle.

* Tidepool moment: Tina sniffs a crab. Crab might pinch (small comedic moment, no real damage).

* Frosty paws stop: buy at café. Tina pauses, eats. Stamina \+ excitement bonus restoration.

* Waterfall vista: forced quiet moment when reaching waterfall. Tina sits. Player can do nothing for 15 sec. Earns 'patience' bonus.

* Gecko spotting: random gecko on a wall along the resort path or jungle. Tina spike-pulls but it's brief — gecko flees fast.

## **Basic Activities**

* Other walkers on the resort path

* Pre-poop ritual (specific to sand mechanics — leaves clear visible mounds, easier to pick up)

* Joggers on beach

* Surfers carrying boards across the path

* Other off-leash dogs to meet

## **Hazards**

| Hazard | Consequence |
| :---- | :---- |
| Surf / waves | Wet Tina, lifeguard penalty if too deep |
| Hot sand | Faster stamina drain |
| Wild chicken | Spike pull — tough to counter |
| Slippery tidepool rocks | Near-miss, possible stumble |
| Crabs | Comedic only, no penalty |
| Jellyfish on sand (random) | Tina sniffs it \= warning whistle, ignore \= brief penalty |

## **Bonus Objectives**

* Reach the waterfall vista

* Recall Tina on first whistle 3+ times in the off-leash zone

* Buy a frosty paws treat from the café

* Avoid all wild chickens (sneak through jungle trail without spawning a chase)

# **11 — Location 5: Mountain / Winter (Suggested)**

| Suggested 5th location. Snow/mountain gives the strongest mechanical contrast against the other four (suburbs, NY, Tokyo, tropical). Swap if you have something else in mind — desert, European city, harbor town, etc. would all also work. |
| :---- |

## **Overview**

A snowshoe walk through a mountain town, around a frozen lake, ending at a scenic overlook. Tina (a Samoyed — built for snow) is in her element here. Player struggles with stamina. Wildlife is wilder and farther between.

| Property | Value |
| :---- | :---- |
| Map size | \~600 × 600 m |
| Distance objective | 400 m from start |
| Time of day | Late morning, bright blue-sky cold |
| Climate | Cold, dry, deep snow |
| Estimated playtime | 20–25 min |

## **Areas to Explore**

| Area | Description |
| :---- | :---- |
| Mountain town main street | Starting area. Wooden cabins, smoke from chimneys, parked snowmobiles. |
| Frozen lake edge | Open expanse. Some areas marked 'thin ice' — hazard zones. |
| Pine forest trail | Snowshoe path through tall pines. Quieter. |
| Ski lodge area | Skiers and snowboarders coming and going. Higher NPC density. |
| Warming hut | Mid-walk stop. Tina rests, player recovers stamina. |
| Overlook / vista point | Endpoint landmark. Forced pause, scenic. |
| Old lift station (abandoned) | Optional detour. Quiet, eerie. Bonus discovery. |
| Snow-covered playground | Quiet, atmospheric. Empty swings. |

## **Landmarks & Excitement Modifiers**

| Landmark | Excitement / sec | Radius |
| :---- | :---- | :---- |
| Open snow field (Tina's joy) | **\+1.0** | Anywhere with deep snow |
| Frozen lake edge | **\+0.5** | 20 m |
| Skier passing | **\+0.8** | 10 m |
| Snowboarder passing (fast) | **\+1.2** | 10 m |
| Warming hut (calming) | **−1.0 (calming)** | 10 m |
| Overlook vista (calming) | **−1.0 (calming)** | 20 m |
| Deer sighting (rare spawn) | **\+3.5 spike** | 30 m line of sight |
| Rabbit darting | **\+4.0 spike** | 10 m |

## **Unique NPCs**

| NPC | Behavior |
| :---- | :---- |
| Ski lodge bartender | Outside the lodge. Friendly wave. |
| Snowshoer couple | Move slowly. Friendly to Tina. |
| Aggressive snowboarder | Whips past on a trail. Near-miss potential. |
| Husky walker | Other Samoyed/Husky walker. Tina friendly, NOT a barking battle — bond moment. |
| Local with sled dogs (team of 4\) | Sled dog encounter — different mechanic, see below. |
| Lost cross-country skier | Asks for directions. Brief interaction. |
| Park ranger | Watches the frozen lake. Whistles if Tina goes on thin ice. |

## **Unique Interactions & Scenarios**

* Thin ice hazard: marked areas of the frozen lake. Walking on safe ice is fine; thin ice \= warning whistle from ranger, repeat \= level fail.

* Snowshoe stamina: player stamina drains \~40% faster than baseline. Warming hut provides full recovery.

* Tina in her element: Tina's excitement caps at 70 in this level (she's content). Her pull strength is also reduced 20%.

* Icy paws mechanic: if Tina stands in one spot in deep snow for \>15 sec, her paws ice up — she limps, must move to break ice off. Visual \+ audio cue.

* Deer sighting: rare spawn at edge of forest trail. Tina locks on. Player must hold still — moving spooks the deer (no points) vs holding still \= quiet bonus.

* Sled dog team: passes on a trail. Tina excited but defers — these dogs are pros. Different from barking battle — bond moment.

* Husky walker friendship: Tina and a fellow Husky/Samoyed greet warmly. Big bond moment, photo opportunity.

* Snow angel: idle for 10+ sec in deep snow and Tina flops and rolls. Cosmetic moment, photo bonus.

* Footprints in snow: visible trail behind player. Map peek shows where you've walked.

## **Basic Activities**

* Snowshoers passing

* Pre-poop ritual (poops easier to find in snow — visual contrast)

* Skiers / snowboarders on trails

* Wildlife at edges (rabbits, deer, occasional fox)

## **Hazards**

| Hazard | Consequence |
| :---- | :---- |
| Thin ice | Warning, then level fail |
| Fast snowboarder | Near miss penalty if hit |
| Avalanche zone (closed off) | Cosmetic; cannot enter |
| Icy paws (Tina) | Forced movement, lost time |
| Frozen sweat (player) | Faster stamina drain |
| Snowmobile (rare passing) | Loud — Tina spooks |

## **Bonus Objectives**

* Stand still during a deer sighting until the deer wanders off

* Make a 'snow angel' moment with Tina (idle in deep snow)

* Visit the abandoned lift station

* Bond moment with the husky walker (let Tina greet)

# **12 — Open Questions & Decisions to Lock**

These are items to resolve with your coder during early production planning.

## **Design**

* Confirm 5th location (Mountain/Winter as suggested?) or swap for something else.

* Voice acting yes/no? Affects cutscene production.

* Cutscene style: motion-comic (recommended) vs full 3D animated vs hybrid?

* Final order of locations after suburbs (does it matter narratively?).

## **Mechanics to Test**

* Excitement gain rates — start with table values, playtest, adjust.

* Pull mash threshold — is 100 the right number? Some playtesters might find it too easy or too hard.

* Distance objectives per location — feel correct or too short/long?

* Off-leash recall whistle radius — how far can Tina roam?

* Should the player be able to keep walking during a pull, or be completely stopped?

## **Scope**

* How many bonus objectives per location at launch? (Recommended: 4 each \= 20 total).

* Are time-of-day variants in 1.0 or DLC?

* Weather variants in 1.0 or DLC?

* Photo mode in 1.0?

## **Production**

* Engine final: Unity URP confirmed?

* Existing Unity prototype: bring it forward as the v0 baseline, or restart clean?

* Asset Store starter packs: Quibli \+ Synty POLYGON for each biome — buy now or after vertical slice?

*— End of Document —*

*Version 0.2 — Iterate freely.*
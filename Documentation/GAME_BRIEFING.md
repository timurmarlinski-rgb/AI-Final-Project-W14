# Mind the Corners — Game Briefing (2D platformer)

_Version 2.0, 2026-12-11. Replaces the first-person 3D briefing (archived in `Original_3D_Concept/`). Statements about players are **hypotheses** until tested._

| | |
|---|---|
| **Title** | Mind the Corners |
| **Genre** | 2D side-scrolling platformer / physics comedy |
| **Platform & engine** | PC (Windows) · Unity 6000.3.28f1 (Unity 6.3 LTS), Universal 2D |
| **Perspective** | Side view of the family house as a cut-away "dolls' house": every floor visible as a level section |
| **Art** | Pixel art, flat cosy colours, warm domestic interiors (keeps the original "light pixelated look") |
| **Tone** | Light, comic, slapstick. Tension comes from precision and from being watched, not from horror |
| **Age rating** | 12+. The father's bat is cartoon slapstick: no blood, no realistic injuries, no realistic domestic violence |

## Pitch
You are a removals man who must carry a family's belongings out of their tall, cluttered townhouse — jumping across beds, shelves, wardrobes and broken stairs **without letting what you carry bump into anything**, while the father watches your every move with a baseball bat in his hand.

## What makes it Mind the Corners
The original idea was the fairground **wire loop** and the board game **Operation**: *do not touch the edges*. In this version the **carried box is the loop** and the house is the wire. The box sticks out above and in front of you, so the player has to read every low ceiling, hanging lamp and shelf edge, not just the floor under their feet. A normal platformer asks "can I reach that platform?"; this one asks "can I reach it **without the box hitting the lamp on the way**?"

## Core loop
1. See the object that must go to the van (in the slice: a cardboard box of plates).
2. Pick it up (E). From now on you carry it.
3. Run and jump down through the house towards the front door. Hold **crouch-carry** (S) to lower the box under low beams — slower, and with a smaller jump.
4. Every bump of the box, or a hard landing, is a **strike**. The father counts them on his fingers and gets angrier.
5. Reach the removals van → **win**. Third strike → the father chases you, and if he catches you → **lose**. Falling into the open cellar hatch also loses. **R** restarts.

## Characters
- **The removals man (player).** Strong, clumsy, polite. Always carrying something too big.
- **The father (the judge).** Patrols the floor he is on, watches, counts strikes on his fingers (one, two, three). After the third he grabs the bat and chases you — cartoon style.
- **The mother (the guide).** Stands at tricky spots and calls out a hint in a speech bubble ("Mind the lamp!", "Duck under the beam!"). Helpful but optional: a player who ignores her can still find the way.

## Scope for the W14 vertical slice
**One level, start to goal, with a win and a lose state. A new player finishes it in 2–3 minutes** (assignment scope A). The slice carries one object: the box.

The full game (later, not in W14) keeps the original object ladder — box → chair → TV → bedside table → washing machine → fridge → sofa → … → grand piano — where each level adds exactly one new difficulty (bigger, taller, more fragile, heavier).

## Audience (hypotheses, from the original briefing)
- 13–25, players of short physics-comedy games. *(hypothesis)*
- Short sessions; fun to watch, e.g. on streams. *(hypothesis)*

## References (real games, from the original References.docx)
1. **Moving Houses** (Gord Games, 2024) — cosy domestic interiors full of objects; tension from fragile, bulky items.
2. **Hello Neighbor** (Dynamic Pixels / tinyBuild, 2017) — an adult who watches the player inside a house. Ours stays comic.
3. **Untitled Goose Game** (House House, 2019) — readable, funny NPC reactions; model for the father and mother.
4. **Wire loop game / Operation** — "do not touch the edges" with instant feedback: the core mechanic.
5. **Moving Out** (Team17, 2020) — the furniture-moving genre; what we avoid (co-op chaos instead of solo precision).
6. **The Music Box** (1932, Laurel and Hardy) — slapstick about carrying a piano up stairs: the tone of failure.

## Quality criteria (adapted from the original)
1. Not co-op chaos (Moving Out) and not packing (Moving Houses): solo precision carrying under observation.
2. A new player understands the goal within 30 seconds, without a text tutorial (the van is visible / signposted from the start).
3. Every strike is clearly visible: the player always sees what was hit and how many strikes are left.
4. The mother's hints are helpful but optional.
5. The slice can be finished by a new player in 2–3 minutes.

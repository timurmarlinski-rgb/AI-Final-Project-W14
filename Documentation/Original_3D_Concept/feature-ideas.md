# Mind the Corners: feature ideas

*Brainstorm, 23 October 2026. Based on Briefing.docx and Instructions.docx in the project folder. Everything below is a design proposal; anything about players is a **hypothesis** until it is tested.*

## 1. Mapping the problem first

Before adding anything, these are the gaps I can see between the current concept and your own quality criteria (source: Instructions.docx, "Quality Criteria"):

| Problem | Why it matters | Linked criterion |
|---|---|---|
| **The object blocks the view.** In first person, a fridge or sofa fills the screen, so the player can't see the corner they are meant to mind. | The core skill becomes guesswork, which feels unfair rather than funny. | 3 (every strike readable) |
| **Scrapes register as many hits.** Unity fires collision events every physics step while two colliders touch, so one scrape could cost three strikes at once. | Strikes would feel random. | 3 |
| **No warning before contact.** The wire-loop game buzzes *on* contact; there is no "you're close" signal. | The player learns only by failing. | 3, 6 |
| **Goal must be clear in 30 seconds with no text.** | First-time players need to know what to carry and where the van is. | 2 |
| **Hints must be optional.** The mother must help without being required. | | 5 |
| **Ten levels, one new difficulty each.** The level list (box → grand piano) needs a clear "new thing" per level. | | 4 |
| **Comedy and watchability.** Failing has to be entertaining for the player and for anyone watching. | Hypothesis from Briefing: players enjoy watching friends or streamers fail. | 1 |

Every section below gives **three alternatives**, as your working mode asks.

## 2. Seeing around the object (the biggest risk)

1. **Proximity glow.** The object's edges glow amber when they get within a few centimetres of a wall, and red on contact. *Unity:* a slightly larger trigger collider ("warning shell") around the object, or `Physics.ComputePenetration`, driving a shader colour. Cheap and very readable.
2. **Lean and peek.** Hold Q or E to lean the camera sideways past the object. *Unity:* offset the camera's local position; a few lines of code.
3. **Spotter cam.** Hold Tab to see a small picture-in-picture from the mother's point of view, as if she were watching your back. *Unity:* a second camera rendering to a low-res RenderTexture, which suits the pixelated look and costs little.

*My recommendation:* 1 for the prototype, because it also solves the "no warning" problem. 3 is the most original but needs the mother to be well positioned.

## 3. Making strikes fair and readable

1. **Debounced impacts.** Count a strike only when `Collision.relativeVelocity` exceeds a threshold, then ignore further hits for about one second. Gentle sliding contact becomes a warning (buzz plus glow), not a strike.
2. **The object as the health bar.** Damage shows on the object itself: a scratch decal on the chair, a crack across the TV screen, a dent in the washing machine. Strike 3 is visibly ruined.
3. **The father counts on his fingers.** A small portrait or the father in the room raises one, two, three fingers, with escalating audio (tut → sigh → bat taps in palm). This is diegetic and funny.

*Technical note for carrying:* keep the carried object as a **non-kinematic** Rigidbody moved by setting its velocity towards a hold point, with `CollisionDetectionMode.ContinuousDynamic`. A kinematic object passes through walls and never reports a real impact.

## 4. The mother as guide (optional by design)

1. **Callouts in trigger zones.** Voice lines play as you enter key spots ("left here, mind the corner!"). Simple, and easy to ignore.
2. **She walks ahead.** She waits at the next junction and points. *Unity:* a NavMeshAgent with a list of waypoints. The player can overtake or ignore her.
3. **Landmark directions.** She navigates by family landmarks ("left at Grandma's portrait, then past the fish tank"). Comic, characterful and still accurate, so the hints stay helpful.

## 5. The father as judge (pressure and comedy)

1. **Escalation ladder.** Reading the paper → watching over the paper → standing up → practice swings → (strike 3) a cartoon chase out of the house. 12+ friendly: the player drops the object and the screen cuts to a slapstick restart.
2. **"Did he see that?"** Hits only count when the father has line of sight, so the player can sneak a bump while he's in another room. *This changes the game towards stealth (closer to Hello Neighbor), so it is your call, not mine.*
3. **He moves around.** He follows you through the house and sometimes stands in the doorway you need, so you have to wait or ask him to move.

## 6. Level obstacles (one new difficulty per level)

Ideas that each add exactly one thing:

- **Moving obstacles:** a sleeping dog that rolls over, a toddler's toy car crossing the hall, a cat on the stairs.
- **Things you must not hit as well as the walls:** a vase on a side table, family photos on the corridor wall, a low lamp shade.
- **House changes:** a door that slowly swings shut, a slippery freshly mopped floor, a loose rug.
- **The emptying house.** The house keeps what you have already removed, so it gets emptier and routes open up, while bigger objects need those new routes. It gives the 10 levels a sense of progress in a single house.

## 7. Comedy and watchability

1. **Replay of the worst moment.** At the end of the level, a short slow-motion replay of your hardest hit, with the father's reaction. Very good for streams (hypothesis).
2. **The father's review.** A damage invoice or a rating out of five bats on the level-complete screen, plus time and strikes.
3. **Noisy contents.** Boxes rattle with plates, the TV wobbles and the piano plays a chord when bumped. This adds audio feedback and jokes for free.

## 8. Suggested priority for the prototype (deadline W13)

1. Carry controller with debounced strikes (section 3, option 1), because everything depends on it.
2. Proximity glow (section 2, option 1).
3. Father's finger count with escalating audio (section 3, option 3).
4. Mother's trigger-zone callouts (section 4, option 1).
5. Then one obstacle type per level from section 6.

## Open questions

- What already exists in the Unity project (carry controller, house greybox, characters)?
- The Briefing says **3** prototype levels and the Instructions say **10**. Which is the current target?
- Both documents say "Unity 3.2 LTS". As far as I know, no current LTS has that number. Did you mean Unity 6.3 LTS or 2022.3 LTS? I'm not certain, so please confirm.

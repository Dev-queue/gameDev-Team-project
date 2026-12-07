# Level 2 — The Street

## Goal

Cross the shop rooftops during the day. When night falls, stay under the working streetlamps to avoid the Shadow, and reach the last crosswalk to collect the 3rd Drawing Piece.

Story link: first memories of Mira's twin (drawing piece + matching bracelet). The overturned car gives the first hint of the accident.

## Mechanics

- [ ] Mira moves left/right and jumps across rooftop gaps
- [ ] Bouncy awnings launch Mira higher
- [ ] Falling awnings drop shortly after Mira lands on them
- [ ] Moving car drives left/right; a side hit pushes Mira back, landing on the roof lets her ride it
- [ ] Day-to-night switch: streetlamps turn on one by one
- [ ] Streetlamp light = safe zone (Shadow cannot enter)
- [ ] Dark stretches with no working lamps
- [ ] Pickups: Matching Bracelet (restores health), Paper Airplane (5 s speed boost)
- [ ] Drawing Piece at the final crosswalk ends the level

## Enemies

- [ ] The Shadow (fear): appears at night, drifts toward Mira, touching it costs a heart, cannot enter lit areas, cannot be defeated

## Assets needed

- [x] Street background (day + night)
- [x] Shop buildings / rooftops
- [x] Awnings (bouncy + falling)
- [x] Streetlamp + light glow
- [x] Car (moving) + overturned car
- [x] Road, sidewalk, crosswalk (part of the night background)
- [x] Music (day lullaby, night rain version) and 13 sound effects in `Audio/`
- [x] Mira, The Shadow, The Echo, Drawing Piece, Bracelet, Paper Airplane, HUD (from shared asset pack)

## Extra features (elaborated version)

- [x] Day: distant fireworks over the city, falling leaves; falling flower-pot traps (watch the shadow on the roof)
- [x] Day: busy-street section with 2 moving cars between the rooftop sections
- [x] Night: rain storm with sky lightning; lightning-strike traps (glowing ring warns, then a bolt hits)
- [x] Night: flickering streetlamps (unreliable safe zones), 7 broken lamps for dark stretches, 2 moving cars
- [x] Shadow lunges at Mira when close (short warning first); re-forms behind her when blocked by light
- [x] Tools from the GDD: Toy Heartgun (C, stuns the Shadow 3 s, 2 shots, reloads) and Pocket Watch (Z, slows enemies/cars/traps)
- [x] 6 hidden Memory Fragments, counted on the HUD and scored on the end screen
- [x] The Echo floats beside Mira; X gives a hint, X again gives a plain instruction
- [x] End: fireworks show, then "Level 2 Complete" with the drawing-piece memory

## How it follows the labs

- Animator controllers in `Animations/` (Mira: Idle/Walk/Run + Jump/Fall blend tree; Shadow: Idle/Reach/Blocked; Echo: Fly), driven by parameters from the scripts
- Reusable prefabs in `Prefabs/` (car, streetlamp, awnings, falling pot, lightning trap, checkpoint, pickups, heart bullet, lightning bolt)
- Particle systems are normal scene objects (FX children, Rain and Leaves on the Main Camera), edited in the Inspector
- Audio Manager (`Level2AudioManager`): one music source + one SFX source; scripts call `Level2AudioManager.Instance.PlaySFX(Level2AudioManager.Instance.jump)`
- `Level2Manager.nextSceneName`: set it to the Level 3 scene name and ENTER on the end screen loads it (needs the scene in Build Settings, which the team lead owns)

## Controls

Move: A/D or arrows · Jump: Space/W/Up · Heartgun: C · Pocket Watch: Z · Echo hint: X · Replay at the end: R

## Status checklist

- [x] Scene playable from start to finish
- [ ] Tested by the Level 2 owner
- [ ] Ready for review

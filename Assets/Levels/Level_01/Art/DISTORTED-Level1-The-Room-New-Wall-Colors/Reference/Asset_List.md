# DISTORTED: Level 1 (The Room) Asset List

All assets are 2D side-view sprites and backgrounds (side-scroller with jumping).

1- Teddy bears: Level 1 has exactly one bear. The second bear is found in Level 6.

2- Journal key: J opens the journal and I opens the inventory, matching the UI sketch and controls panel. Tab is not used, because it conflicts with browser focus navigation. The bedside note prompt says "Press J".

3- Genre and view: 2D side-scroller with left/right movement and jump.

4- Shadow trigger: the escape starts the moment Mira takes the photograph piece. To prevent a softlock, the drawer panel only opens once the bear and the music box are both collected. This guarantees all three required items are carried when the escape begins, which satisfies both the story and the challenges section.

5- Toy chest: placed on the bedroom floor between the desk and the bedroom door, as a small delaying obstacle on the escape path.

6- Symbols: moon on the window, star on the wall clock, flower on the bedroom wardrobe. This matches the drawer order (moon, star, flower) and the storyboard.

## 1) Characters

1- Mira (playable): Ash-brown long hair, dark dress with gold ribbon, white socks, dark shoes. States: lying in bed on her left side, sitting up, idle, walk, run, jump (rise/fall/land), interact/reach, flinch (laughter and memory flash), climb over bookcase, captured. Optional idle carrying the bear. The player moves her, jumps, and presses E near objects, and she cannot pass through furniture. If the Shadow touches her, the escape restarts with items kept. Story role: she has lost her memory, and her "Who are you?" sets up the mystery.

2- The Shadow (enemy, Fear): Dark mass of tangled strands, glowing white eyes, clawlike hands. States: hidden in the dark corner, emerging, standing still during the 3-second warning (harmless), chasing (slightly slower than Mira), stopped at the edge of light, capture attack. The player cannot interact with or harm it. It cannot enter light zones, and the falling hall wardrobe slows it. Scene role: the chase threat for the whole escape. Story role: represents fear and shows the world turning hostile.

3- The Echo (voice and guide): A small floating gold owl-like mechanical creature with glowing blue eyes and wings, but in Level 1 it is a voice with no body. States: portrait/glow icon beside subtitles, speaking pulse, hidden. Its line is "One memory found… but not everything should be remembered." The player triggers hints with H (first press). Scene role: hints and the level-ending line. Story role: linked to Mira’s memories, and it never reveals the Patient’s identity.

4- Watcher silhouette: A faint, distant human silhouette. States: hidden, visible with a highlight beam on the target object. Triggered by the second H press. Scene role: visual hint carrier. Story role: quiet foreshadowing of the Patient and Ghost.

5- Twin-children flash image: A faded image of two children side by side, shown inside the empty frame. States: hidden, short flicker. No interaction, as it auto-plays after the photo piece is touched. Scene role: memory flash payoff. Story role: the first hint that Mira had a twin.

## 2) Bedroom Set

1- Bed: Rumpled, abandoned bed. States: Mira lying on it, empty with a dent. No interaction. Scene role: starting point. Story role: waking up with no memory.

&#32;2- Nightstand: Fixed furniture that holds the bedside note and lamp. Part of the furniture that shapes Mira’s movement route.

&#32;3- Bedside note: Small paper note. States: on the nightstand, zoomed readable panel, journal icon. E shows the text, adds it to the journal, shows the J prompt, and sets the objective to "Search the room." It is the tutorial for movement, interaction and the journal. Story role: the first message from the world to Mira.

&#32;4- Toy shelf: Holds the bear and music box. States: both items present, bear gone, music box gone (torn note revealed), empty with dust outlines. Scene role: the main search spot.

&#32;5- Teddy bear: Worn, well-loved. States: on shelf, highlighted when in reach, carried by Mira, journal/inventory icon. E collects it and adds a journal entry. If it is the first required item, the dark corner dims briefly. Scene role: required for the exit door. Story role: one of two bears that later form the circle of light in Level 6.

&#32;6- Music box: Smashed, with no winding key. States: on shelf, highlighted, lifted (shelf shows torn note), inventory icon. E collects it, adds a journal entry and reveals the torn note. It cannot be played in this level. Scene role: required for the exit door and the trigger for the torn note. Story role: repaired later to make the Forgotten retreat.

&#32;7- Torn note: Torn paper showing the moon, star and flower icons. States: hidden under the music box, revealed on shelf, large clue panel, journal entry. It is picked up automatically, shows the clue panel and adds a journal entry. Scene role: the key clue, because the drawer stays locked without it.&#32;

8- Desk and chair: A child’s desk with the drawer built into the front. Static. This is where the main puzzle happens.&#32;

9- Desk drawer: States: locked (shows "The drawer is locked" and adds a journal entry), panel open, wrong-code shake, open with photo piece inside, open empty. Once the torn note, bear and music box are collected, E opens the 3-slot panel. A wrong entry resets the slots with no penalty. The correct order (moon, star, flower) opens it and saves progress. Scene role: the main puzzle. Story role: guards the first memory fragment.&#32;

10- Three-slot symbol panel: Three slots, each showing a sun by default. States: default (all suns), per-slot symbol (moon, star, flower, sun), wrong-shake, correct glow, closed. The player cycles each slot and confirms. Scene role: the puzzle UI.&#32;

11- Photograph piece: Torn photo fragment showing part of two children. States: inside drawer, collected, journal icon. E collects it, adds a journal entry and plays a memory flash with a child’s laugh and Mira’s "Who are you?" It can be collected once. Scene role: starts the escape and is a required exit item. Story role: the first piece of the twin photograph. 12- Empty picture frame: States: empty, two-children flash, empty again. E adds a journal entry and nothing else. It flashes automatically after the photo piece is taken. Scene role: the memory flash screen.&#32;

13- Window: States: normal moonlit, moon symbol scratched on the glass. E adds a short journal entry. Optional and never blocks progress. Scene role: clue carrier, and its view feeds the parallax layers.&#32;

14- Wall clock: States: normal, star symbol scratched. Interaction and role as the window. 15- Bedroom wardrobe: States: closed, flower symbol scratched. Interaction and role as the window. It also acts as route-shaping furniture.&#32;

16- Tall bookcase: Leaves a narrow gap at the top and a wide gap at the bottom, splitting the room. Static obstacle. Mira passes through the wide gap.&#32;

17- Toy chest: Static, delaying obstacle between the desk and the bedroom door that Mira must curve around. 18- Bedroom door (right wall): States: closed, opening during the light flash, open and dark. It opens automatically after the photo piece memory. Scene role: the start of the escape.&#32;

19- Dark corner (upper-left): States: normal, briefly dimmed with one low tone (after the first required item), fully dark (escape start). No interaction. Scene role: a warning, and the Shadow’s lair. Story role: hints that something is watching.&#32;

20- Base room: Wallpaper, wall cracks, floorboards, rug. States: normal, darkened for the escape.

## 3) Staircase and Hall

1- Staircase: Long descending stair. Mira runs down it with the Shadow behind her.

2- Broken steps and holes: Missing steps and floor gaps. Mira must jump over them.

3- Toy car: Small toy car on the stairs. It appears in the storyboard icons, and is treated as a jumpable obstacle.

4- Fallen bookcase: Mira climbs over it at the bottom of the stairs.

5- Boxes: Stackable cardboard boxes in 2 to 3 sizes. Mira jumps from box to box.

6- Picture frames (platforms): Fallen frames on the ground used as stepping platforms. Also include one hanging frame, as in the last storyboard panel.

7- Hall wardrobe (tall): States: standing, falling (3 to 4 frames), fallen and blocking the path. It triggers automatically in the middle of the hall and slows the Shadow. Scene role: the relief beat of the chase.

8- Scattered furniture: Chairs, small tables, rubble. Mira jumps over them.

9- Self-closing doors: States: open, closing, closed. They shut behind Mira so she cannot turn back.

10- Front door (right wall): States: closed, open (light beyond), open showing the exterior. E inside the light: with the photo piece, bear and music box carried, the door opens and Level 2 follows. Otherwise a message names the missing items. Story role: the transition out of the house.

11- Exit light zone: States: off, glowing (turns on when the escape begins). The Shadow stops at its edge, so Mira is safe inside.

12- Safe light pools: Small zones of light that appear occasionally. States: faded, lit. The Shadow cannot enter them.

13- Outside glimpse: Porch, fence and street lamp seen through the open front door, shown briefly before the Level 2 transition.

## 4) Lighting

1- Bedside lamp: States: off, on (dim warm), flicker, dead. Sets the opening mood and flickers with the memory flash.

2- Desk lamp: States: off, on, flicker. Highlights the drawer puzzle area.

3- Ceiling pendant lamp: States: steady, flicker, swinging. Visible in the storyboard memory panels and flickers on the flash.

4- Staircase wall sconces: States: lit, flicker, dead. Line the stairs and can act as a safe-pool light source.

5- Hall floor lamp: States: lit, toppled. Anchors a safe light pool.

6- Chandelier: States: lit, flicker, swinging, dark. The hall’s centerpiece, matching the storyboard. Swings when the wardrobe falls.

7- Window moonlight: A cold light shaft across the floor. States: soft, brighter when the first clue is found.

8- Flash and purple overlays: White flash and a house-turns-purple tint. They mark the memory flash and the end of the level.

## 5) Parallax (Z-Axis) Backgrounds

Use separate transparent, horizontally tileable layers scrolling at different speeds. Speeds are suggestions, where 0 is fixed and 1 matches the gameplay plane.

1- Bedroom layers: Far (wall, wallpaper, cracks, window view with night sky, moon and tree silhouettes, speed 0.1), mid-far (hanging shelves, faded posters, speed 0.3), gameplay plane (all props, speed 1.0), near foreground (bedpost, curtain edge, hanging sheet, dark and slightly blurred, speed 1.3), overlay (dust, vignette, dark-corner mask).

2- Staircase layers: Far wall with portraits, mid banister posts and railing, gameplay stairs, foreground banister posts and chandelier chain.

3- Hall layers: Far corridor fading into darkness with distant doors, mid wall panels and sconces, gameplay obstacles, foreground rubble and draped cloth.

4- Front door exterior layers: Sky, distant houses, fence and street lamp. Stationary behind the open door.

## 6) Easter Eggs (not in the document)

These are decor items, optionally with a short journal line, and none of them block progress.

1- Height marks: Two pencil lines on the wall at nearly the same height, hinting at twins.

2- Crayon drawing: Two stick figures holding hands, taped to the wall. Foreshadows the drawing pieces.

3- Pale hospital slipper: Under the bed. Foreshadows the Patient.

4- Paper airplane: On the floor. Foreshadows Level 2.

5- Star-patterned cloth scrap: Foreshadows the star on the boy’s clothes.

6- Torn calendar page: A September date partly circled, with the numbers kept unreadable so the school code isn’t spoiled.

7- Gold owl figurine: On the shelf, a toy version of the Echo.

8- Cracked hand mirror: Face-down on the desk. Foreshadows the Level 4 mirror.

9- Faint scratch under the bed: Reads "don’t leave me." Very subtle, foreshadows the Forgotten.

## 7) UI and FX

1- HUD frame: Level label, hearts, tool icons, and Journal, Inventory, Settings and Pause buttons, following the sketches on pages 59 and 60.

2- Interact prompt "E": Speech-bubble style, appears near interactable objects.

3- Journal UI: Opens with J and pauses the game.

4- Journal entry icons: Bedside note, bear, music box, torn note, photo piece, picture frame and clue objects.

5- Objective bar: Bottom text bar, such as "Search the room."

6- Controls panel: A/D move, Space jump, E interact, I inventory, J journal, Esc pause.

7- Hint button and highlight glow: "?" button for H hints, plus a glow for the Watcher highlight.

8- Missing-items message panel: Names the required items still missing at the front door.

9- Checkpoint icon: Shown at the level start and after the drawer opens.

10- Warning indicator: A 3-second countdown visual before the Shadow chases.

11- Dust particles: Drifting overlay for atmosphere.

12- Vignette: Dark edge overlay, stronger during the escape.


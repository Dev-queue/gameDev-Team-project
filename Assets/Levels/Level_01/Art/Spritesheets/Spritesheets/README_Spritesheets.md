# Distorted — Spritesheet frame guide

This guide describes the nine PNGs uploaded with this request. Frame ranges are suggested clip boundaries based on the visible poses, not animation metadata from the generator. Preview each proposed clip before using it; adjust its first/last frame if the transition jumps. A suggested gameplay use is not proof that the sheet contains a complete animation for that action.

## Frame numbering

All sheets contain 6 columns × 6 rows. Count left to right, then top to bottom. Ranges below include both endpoints.

| Row | Column 1 | Column 2 | Column 3 | Column 4 | Column 5 | Column 6 |
|---|---:|---:|---:|---:|---:|---:|
| 1 | 1 | 2 | 3 | 4 | 5 | 6 |
| 2 | 7 | 8 | 9 | 10 | 11 | 12 |
| 3 | 13 | 14 | 15 | 16 | 17 | 18 |
| 4 | 19 | 20 | 21 | 22 | 23 | 24 |
| 5 | 25 | 26 | 27 | 28 | 29 | 30 |
| 6 | 31 | 32 | 33 | 34 | 35 | 36 |

If your sprites are named using zero-based suffixes in this same order, subtract 1: frame 1 = suffix 0, frame 36 = suffix 35. Verify the visual order rather than assuming Unity's generated names always match this guide. Blank/faded cells still count as frames.

## 1. Mira.png

| Frames | Visible movement / suggested clip | Loop? |
|---|---|---|
| 1–14 | Walking steps and changing leg positions | Candidate; preview the end-to-start join |
| 15–16 | Leaning forward / transition into a faster movement | No |
| 17–31 | Running strides with stronger arm movement | Candidate; trim to a matching stride cycle |
| 32–36 | Slowing and settling into a lowered stance | No |

This is primarily a walk-to-run sequence. It does not clearly contain a dedicated idle, attack, hurt, death or complete jump animation. Some running poses are airborne; that alone does not make them a jump clip.

## 2. The Patient Idle.png

| Frames | Visible movement / suggested clip | Loop? |
|---|---|---|
| 1–36 | Quiet idle: small head, hair and posture changes while standing | Candidate; check the join |

Use while waiting for Mira. These frames do not show a walking or running step cycle.

## 3. The Patient.png

| Frames | Visible movement / suggested clip | Loop? |
|---|---|---|
| 1–36 | Forward-leaning running sequence with changing strides and arm positions | Candidate; select a smooth repeating stride section |

Use for the Patient leading Mira during a chase. The entire sheet is one running sequence, not six different actions. No separate fighting animation is needed for his guide role.

## 4. The Doppelgänger.png

| Frames | Visible movement / suggested clip | Loop? |
|---|---|---|
| 1–4 | Hunched idle / waiting | Candidate |
| 5–6 | Widening stance / attack preparation | No |
| 7–9 | Gathering dark energy around the hand | No |
| 10–13 | Arm thrust, release and extended attack pose | No |
| 14–18 | Arm withdrawal / return from attack | No |
| 19–22 | Bending forward; usable as a recoil/recovery reaction | No |
| 23–26 | Dark swirls build around her body | No |
| 27–35 | Body disappears into fading smoke | No |
| 36 | Effectively vanished / transparent endpoint | No; hold or hide the object |

Suggested complete clips: `Idle` 1–4, `Attack` 5–18, `HitReaction` 19–22, `Disappear` 23–36. The hit interpretation is a proposed use of the bending poses, not a visibly confirmed incoming impact.

Unity handles fake copies, the projectile's travel/reflection, teleporting between mirrors, attack speed and counting three reflected hits. The projectile/effects are partly baked into this sheet: a separate gameplay projectile must be coordinated with those images to avoid a double-projectile appearance. The sheet does not provide a clear walking cycle.

## 5. The Echo.png

| Frames | Visible movement / suggested clip | Loop? |
|---|---|---|
| 1–36 | Repeated hovering/wingbeat sequence with small head and ornament movement | Candidate; preview the join |
| 23–26 | Eye-closing/blinking poses within the wingbeat sequence | Part of the hover; not a separate full hint action |

Use the wingbeat frames while hovering or moving the Echo in Unity. These are not clearly separated idle, flying and talking clips. Spoken hints can play while the hover animation continues; a distinct beak-speaking animation is not clearly present.

## 6. The Distortion.png

| Frames | Visible movement / suggested clip | Loop? |
|---|---|---|
| 1–4 | Compact looming idle | Candidate |
| 5–7 | Arms spread / casting preparation | No |
| 8 | Bright energy orb formed in front of the body | No; brief hold if needed |
| 9–12 | Lowered, forward-driving stance surrounded by a cyan swirl | Candidate charge visual; not a normal walking cycle |
| 13 | Charge pose without the full surrounding swirl | No; transition |
| 14–16 | Bright impact flashes / hit reaction | No |
| 17–22 | Glass fragments scatter while the creature remains visible | No |
| 23–27 | Body fades/disintegrates; fragments remain | No |
| 28–36 | Residual glass/debris after the body vanishes | No; hold final debris or remove it |

Suggested complete clips: `Idle` 1–4, `Cast` 5–8, `Charge` 9–13, `Hit` 14–16, `Defeat` 17–36. Use 17–22 as a nonfatal shattering reaction only if it fits your fight visually, then return to idle; do not play the full disappearance after every hit.

The sheet does not visibly label Fear/Sadness/Guilt/Denial as four separate animation sets. Unity controls phases, slowing aura, charge travel, copies, reflected damage and defeat conditions. The cyan orb can serve as a casting visual, but the sheet does not clearly show a separate outward projectile release cycle.

## 7. The Forgotten.png

| Frames | Visible movement / suggested clip | Loop? |
|---|---|---|
| 1–4 | Slumped idle / small posture changes | Candidate |
| 5–8 | Raising and extending her arms | No |
| 9–17 | Arms reaching forward / capture gesture | Candidate hold section; preview before looping |
| 18–22 | Drawing her arms inward and bending forward | No |
| 23–30 | Hunched, shielding/recoiling movement with trailing ribbons | No |
| 31–36 | Lowering arms and recovering toward the resting pose | No |

Suggested clips: `Idle` 1–4, `Reach` 5–17, `RecoilAndRecover` 18–36. Recoil can visually support reacting to the music box; Unity moves her away.

There is no clear continuous alternating-foot walk cycle. Moving the idle sprite slowly across the scene creates a gliding approach, not visible walking. A true dragging-foot walk requires additional frames. Unity handles the slowing aura and capture collision.

## 8. Chaser.png

| Frames | Visible movement / suggested clip | Loop? |
|---|---|---|
| 1–6 | Crouched idle / anticipation | Candidate |
| 7–10 | Lowering and driving forward; changing leg positions | Transitional movement, not a verified complete run cycle |
| 11–17 | Long forward-reaching lunge / capture attempt | No |
| 18–24 | Rising into an upright reaction pose | No |
| 25–30 | Bending back down / recovery | No |
| 31–36 | Returning to the low crouched ready stance | Candidate; inspect movement before using as locomotion |

Suggested clips: `Idle` 1–6, `Lunge` 7–17, `StunRecovery` 18–36. The stun interpretation uses the visible reaction poses; do not treat it as a confirmed hit animation baked into the sheet.

The sheet does not clearly provide a sustained, seamless alternating-stride run cycle. Unity can move the Chaser with its crouched animation, but that may look like sliding. Generate a dedicated run cycle if natural continuous pursuit is required. Unity controls capture, the three-second gun stun and the watch delay. There is no death sequence; the Chaser is escaped.

## 9. The shadow.png

| Frames | Visible movement / suggested clip | Loop? |
|---|---|---|
| 1–4 | Strand-covered idle / small forward reach | Candidate |
| 5–9 | Leaning forward and extending claws | No |
| 10–15 | Fully extended strike with white contact effects | No |
| 16–18 | Pulling back / rotating away from the strike | No |
| 19–30 | Upright swaying/turning reaction poses | No as a full block; possible stun/distraction reaction |
| 31–36 | Settling toward the initial stance | No; recovery |

Suggested clips: `Idle` 1–4, `ReachOrCapture` 5–15, `ReactionRecovery` 16–36. There is no dedicated walking/running cycle or death sequence. Flowing strands can support a gliding patrol/chase while Unity moves the object. Use the reaction poses for stun or retreat only if their preview fits; they do not explicitly depict a light boundary.

## Slicing the exact uploaded files

| File | Image size (pixels) | Exact equal cell size |
|---|---|---|
| Mira.png | 1012 × 1555 | Not an integer |
| The Patient Idle.png | 877 × 1793 | Not an integer |
| The Patient.png | 1138 × 1382 | Not an integer |
| The Doppelgänger.png | 1221 × 1289 | Not an integer |
| The Echo.png | 1254 × 1254 | 209 × 209 |
| The Distortion.png | 1248 × 2016 | 208 × 336 |
| The Forgotten.png | 1169 × 1346 | Not an integer |
| Chaser.png | 2016 × 1248 | 336 × 208 |
| The shadow.png | 1920 × 1344 | 320 × 224 |

Five uploaded images have dimensions not evenly divisible by 6. Do not round a fractional cell size and assume every frame aligns: use carefully checked manual rectangles or repack into equal padded cells before importing. This README does not modify any image.

Earlier padded versions have these exact cells: `Doppelganger_Spritesheet.png` 256 × 272; `Forgotten_Spritesheet.png` 256 × 288. Their frame order matches this guide, but these are different files from the unpadded uploads named above.

## Animation setup notes

- Create a separate clip for each action instead of looping all 36 frames of a mixed-action sheet.
- Loop only idle or locomotion sections whose last-to-first pose has been checked. Attacks, recoil, recovery and disappearance normally play once.
- Keep frame rectangle sizes and pivot positions consistent within each clip. Do not tightly crop each frame independently, which can introduce visible jumping.
- Start previewing around 8–12 frames per second, then tune visually. This is a starting suggestion, not a required playback rate.
- Movement across the level, facing flips, collisions, aura effects, copies and gameplay timing are separate from the frame images.
- Some magic/projectile/impact effects are already drawn into these sheets. Coordinate separate Unity effects to avoid displaying duplicates.
- This guide identifies the images that exist. It does not claim missing animations such as Mira's tool use, the Forgotten's walk or the Chaser's sustained run are already supplied.

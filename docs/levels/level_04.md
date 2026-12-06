# Level 4 — The Endless House, Part 1

The gameplay scene is `Assets/Levels/Level_04/Scenes/EndlessHouse_Part1.unity`. The layout reference is `Assets/Levels/Level_04/Scenes/EndlessHouse_Preview.unity`.

## Asset sources

The UI and item source is `C:\Users\mohar\Desktop\SAD\hassna assets\Gaming System Assets - Copy`. Selected art is kept under `Assets/Levels/Level_04/Art/Gaming System Assets - Copy/`. The supplied inventory folder provides distinct sprites for both mirror fragments, the Pocket Watch and the Cracked Hand Mirror. No font file was supplied. The HUD uses TextMeshPro with the Liberation Sans SDF from TextMesh Pro Essentials unless a font is assigned on the HUD.

## Runtime settings

Mira's `Player Size` field on the root controller defaults to 1.25. The collider and interaction sensor scale with the root. Push reach, camera framing and respawn clearance read the same size. The existing doorway and ground are shared with the Preview. The pressure plate uses its original position on the left of Room 3. Filling Slot B opens the exit and guides Mira through it to the mirror reward.

## Applying the saved authoring update

In the Unity Editor, run **Level 4 → Apply Part 1 Asset Updates**. This updates the existing prefab and Preview assets in place, configures the supplied icon imports and saves the HUD's 1920 × 1080 reference layout. The playable scene also applies the plate position and text settings at runtime, so it does not depend on running this menu first.

## Part 2 — Mirror Hall

Part 1 loads `Assets/Levels/Level_04/Scenes/EndlessHouse_MirrorHall.unity` after awarding the Cracked Hand Mirror. In Editor Play Mode, the scene loads by its asset path. For a standalone player build, register both scenes in the build scene list. The shared build settings are team-owned.

Walk past the four mirrors to see their lagging reflections and denial lines. At the center checkpoint Mira freezes in place. Use Left/Right, A/D, or the mouse to aim the hand mirror. A glint confirms your aim at the single Doppelgänger. It transfers to a different mirror after each successful reflect. Press Space when the QTE marker enters the highlighted zone. Ten successful reflects win by default. The timing bar stays visible throughout the fight. The perfect zone keeps its width and moves across the bar each round. A retry keeps the current zone. A missed attack reaches Mira before costing a heart, and Mira stays at the checkpoint. The last trigger is reserved for Level 5.

The hall reuses the Part 1 HUD and item art, the Mirror Hall background, and frames from `The Doppelgänger.png`. Unity's Liberation Sans SDF from TextMesh Pro Essentials is the HUD font. The separate mirror frames and dark projectile use labeled placeholders. Whispers are presented as text. If TMP Essentials is missing in a clean checkout, import it in the Unity Editor first.

The existing Level 4 authoring branch still contains Part 1. The revert on main removed Part 1 there. Review branch integration before opening a Part 2 pull request so that it includes the Part 1 dependency.

# Level 4 — The Endless House, Part 1

The gameplay scene is `Assets/Levels/Level_04/Scenes/EndlessHouse_Part1.unity`. The layout reference is `Assets/Levels/Level_04/Scenes/EndlessHouse_Preview.unity`.

## Asset sources

The UI and item source is `C:\Users\mohar\Desktop\SAD\hassna assets\Gaming System Assets - Copy`. Selected art is kept under `Assets/Levels/Level_04/Art/Gaming System Assets - Copy/`. The supplied inventory folder provides distinct sprites for both mirror fragments, the Pocket Watch and the Cracked Hand Mirror. No font file was supplied. The HUD uses TextMeshPro with a generated SDF from Unity's bundled Arial unless a font is assigned on the HUD.

## Runtime settings

Mira's `Player Size` field on the root controller defaults to 1.25. The collider and interaction sensor scale with the root. Push reach, camera framing and respawn clearance read the same size. The existing doorway and ground are shared with the Preview. The pressure plate uses its original position on the left of Room 3. Filling Slot B opens the exit and guides Mira through it to the mirror reward.

## Applying the saved authoring update

In the Unity Editor, run **Level 4 → Apply Part 1 Asset Updates**. This updates the existing prefab and Preview assets in place, configures the supplied icon imports and saves the HUD's 1920 × 1080 reference layout. The playable scene also applies the plate position and text settings at runtime, so it does not depend on running this menu first.

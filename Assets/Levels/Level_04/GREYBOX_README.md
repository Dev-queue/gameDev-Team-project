# Level 4 greybox and art swaps

Use [GREYBOX_MAP.md](GREYBOX_MAP.md) to look up each original sprite, Animator, sorting layer, order, and size. Commit `d1750ae` is the playable checkpoint before the art swap.

| Color | Role |
|---|---|
| Gray | Ground and walls |
| Brown | Heavy statue |
| Yellow | Pressure plate |
| Red | Cage |
| Blue | Clock cabinet |
| Green | Pickups and item icons |
| Purple | Exit door and its slots |
| Cyan | Mirrors and reflection effects |
| Light blue | Mira |
| Pink | Doppelgänger |
| Translucent outline | Trigger and room bounds |

**Where to swap art.** Open a room prefab or the Mirror Hall prefab, or inspect the corresponding Preview hierarchy. Each room has a `BackgroundSlot` with a disabled SpriteRenderer. Open `Visual` where present, including Mira and the independent ground visuals. Where a renderer or Animator is bound to the object's existing path, edit that component in place. The map identifies those components and their clip bindings. Keep the root collider and Rigidbody settings when changing artwork.

1. Assign the replacement sprite in the SpriteRenderer or HUD Image. For backgrounds, enable the renderer in `BackgroundSlot`.
2. Set the tint to white and adjust the renderer's size if needed. Use a Full Rect sprite for Sliced or Tiled renderers. Leave the collider size, offset, and transform as authored.
3. For animated sprites, replace the placeholder sprite keyframes at their existing times. Keep the Animator parameters, states, transitions, and non-sprite animation curves. For the watch HUD, assign the artwork in `Watch Ready`, `Watch Cooling`, and `Watch Halfway` on `LevelHud`.

**Sorting layers**, back to front: Background, World, Props, Player, Foreground, UI. Mira and the heavy statue share Player because the statue lock compares their sorting layers before adjusting its draw order.

Use **Level 4 → Toggle Greybox Labels** in Unity to show or hide the world labels together. The HUD stays on its existing Canvas and keeps its current text and input wiring.

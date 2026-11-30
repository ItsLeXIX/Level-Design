# Main room lighting contrast pass (copies 1 and 2)

Copy 0 and copy 3 are unchanged (checked object by object against the previous commit). No bake, no lighting settings, packages, scripts or seating changed.

## Open items

1. **Copy 2 focus check fails.** In the door B view the ring is a lit wall and floor strip with black figures, but the two siren-lit sofas in the foreground are much brighter (mean brightness 0-255: sofas about 61, ring area about 33). The sirens were left at intensity 600. At 150 (preview only, not applied) the sofas drop to about 41, still above the ring.
2. **The north end of the main room stays colourful in both copies.** 23 lights per copy (counting `FXLight_ExitSign`) reach the north corridor (x -7.6 to 30) through the wall, because they have no shadows. Changing them changes how the corridor looks, so they are as before. `FXLight_ExitSign` (green, pulses 10-80) is the strongest of them.
3. **Leg 1 is not identical across all four copies, and was not before this pass.** `FXLight_ExitSign` lights leg 1 green. Copies 1 and 2 have it, copy 0 turns it on at runtime, copy 3 has none, so the corridor loses its green tint at the copy 2 to 3 teleport. Fix if wanted: copy that light into `Loop3_Outside/FX_Lights` (not done, because copy 3's main room was to be left alone).

## New lights (all Realtime, under `MainRoom/LightingContrast`)

| Copy | Name | Type | Colour | Intensity | Range | Angle outer / inner | Shadows | Local position, rotation |
|---|---|---|---|---|---|---|---|---|
| Loop1_Empty | `FXLight_FrozenKey` | Spot | #B2CCF2 | 320 | 14 | 65 / 30 | Soft | (-4, 4.5, 7) rot (14, 330) |

| Loop1_Empty | `FXLight_Fill` | Spot | #D1D1D6 | 20 | 15 | 160 / 110 | None | (0, 5.5, 1) rot (90, 0) |

| Loop2_LightsUp | `FXLight_SpotFocus` | Spot | #FFEDD1 | 70 | 7 | 63 / 45 | Soft | (-2.85, 4.9, 1.85) rot (90, 0) |

| Loop2_LightsUp | `FXLight_RingRim` | Spot | #EBF0FF | 1100 | 18 | 34 / 18 | Soft | (-4.1, 1.9, 4.7) rot (357, 338) |

| Loop2_LightsUp | `FXLight_Fill` | Spot | #CCCCD6 | 5 | 15 | 160 / 110 | None | (0, 5.5, 1) rot (90, 0) |

- `FXLight_FrozenKey` and `FXLight_RingRim` light the north wall behind the figures. Their range does reach the corridor; **their soft shadows are what stop it**. With them on and off the corridor renders the same. Keep shadows on when choosing bake modes.
- `FXLight_Fill` is a wide downward spot, so it does not leave a bright patch on the ceiling.

## New materials (`Assets/Materials/LightingContrast/`)

- `PolygonClub_Mat_01_A_Dim`, `LED_Panel_01_Dim`, `Triangles_Wall_01_Dim`: duplicates with emission at 25% (copy 1).
- `PolygonClub_Mat_01_A_Off`, `LED_Panel_01_Off`, `Triangles_Wall_01_Off`: duplicates with emission 0 (copy 2).
- `LED_Panel_02_Off`, `LED_Panel_03_Off`, `LED_Panel_06_Off`: **not duplicates.** Plain dark URP Lit. The scrolling shader ties wall colour to glow, so a zero-glow copy would be pure black.
- `DanceFloor_Lit_Off`: **not a duplicate.** URP Lit with the same floor texture. The original floor shader showed no point or spot light, so nothing could light the ring.

## Checks

| Check | Result |
|---|---|
| North corridor, copies 1-3, before vs after (7 views each) | Pixel-identical |
| North corridor, copy 0 | Not changed; small differences only through the open door (animated shaders) |
| Leg 1 across copies | Same differences before and after this pass (open item 3, plus open vs closed door A) |
| New lights on vs off: corridor, leg 3, side rooms | No difference |
| Sirens and operating lamp on vs off: leg 3 and side rooms (copy 2) | No difference: no spill |
| Leg 3 and side rooms, before vs after | Changed: less coloured spill from the lights that were dimmed or turned off |
| Copy 2 focus | **Fail** (open item 1) |
| Walkway door B to door A | Floor is very dark (about 6-11 of 255) in copies 0, 1 and 2 alike; furniture and the far wall are readable |
| Play mode route, cinematic to exit | Completed, fade reached 1.0, 0 console errors, 0 warnings |
| Route time | 185 s from player control to exit, against about 127 s recorded before. **Not comparable**: the simulated W key kept dropping in the unfocused Editor and the steering used a different path planner. Walk it by hand to confirm. |
| Post-processing volumes (optional step) | Skipped: the game cameras have post-processing off, so a local volume would do nothing, and turning it on would change copy 0 |

Screenshots are in `Docs/Screenshots/LightingContrast/`. `before_*` are the old door B views; `play_*` were taken in play mode.

## Inventory

### Copy 1 (Loop1_Empty): "the music stopped"


**stage/deck**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Emissive | SM_Bld_Base_Floor_Combined_01 [DanceFloor_Mat_01_Off] | 18 | material swapped to DanceFloor_Lit_Off (URP Lit, so lights can reach the floor) | - |
| Emissive | SM_Bld_Base_Wall_Half_01 [LED_Panel_01] | 16 | material swapped to LED_Panel_01_Dim (emission 25%) | - |
| Emissive | SM_Prop_Floor_Light_01 [PolygonClub_Mat_01_A] | 2 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Floor_Light_02 [PolygonClub_Mat_01_A] | 2 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Light_Stage_03_Ball_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Light_Stage_04_Light_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Screen_01 [LED_Panel_03] | 2 | material swapped to LED_Panel_03_Off (emission 0) | - |
| Emissive | SM_Prop_Screen_02 [LED_Panel_06] | 1 | material swapped to LED_Panel_06_Off (emission 0) | - |
| Light | L_SM_Prop_DJ_Deck_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-2.3, 2.3, 15.0) |
| Light | L_SM_Prop_DJ_Turntable_02_Screen_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-1.6, 2.3, 14.7) |
| Light | L_SM_Prop_Floor_Light_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-6.0, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (-0.5, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_02 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-4.0, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_02 | 1 | UNCHANGED - its range reaches corridor leg 1 | (1.5, 1.8, 12.8) |
| Light | L_SM_Prop_Light_Stage_03_Ball_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-6.9, 0.9, 17.0) |
| Light | L_SM_Prop_Light_Stage_04_Light_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (2.4, 0.7, 17.0) |
| Light | L_SM_Prop_Screen_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (0.6, 2.6, 16.8) |
| Light | L_SM_Prop_Screen_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-5.1, 2.6, 16.8) |
| Light | L_SM_Prop_Screen_02 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-2.3, 2.7, 16.8) |
| Light | L_SM_Prop_Speaker_Large_01 | 2 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (1.9, 2.0, 15.3) (-6.4, 2.0, 15.3) |

**bar**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Emissive | SM_Prop_Bar_02 [Triangles_Wall_01] | 5 | material swapped to Triangles_Wall_01_Dim (emission 25%) | - |
| Emissive | SM_Prop_Bar_02_Corner_L_01 [Triangles_Wall_01] | 1 | material swapped to Triangles_Wall_01_Dim (emission 25%) | - |
| Emissive | SM_Prop_Bar_02_Corner_L_03 [Triangles_Wall_01] | 1 | material swapped to Triangles_Wall_01_Dim (emission 25%) | - |
| Emissive | SM_Prop_Bar_Half_02 [Triangles_Wall_01] | 1 | material swapped to Triangles_Wall_01_Dim (emission 25%) | - |
| Light | L_SM_Prop_Cash_Register_01 | 1 | dimmed to 35% (1.3 to 0.46) | (-13.3, 1.6, 5.6) |
| Light | L_SM_Prop_Drinks_Fridge_01 | 1 | dimmed to 35% (4.16 to 1.46), NightFlicker disabled | (-13.5, 0.5, 1.4) |

**neon signs**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Emissive | SM_Prop_Exit_Sign_01 [PolygonClub_Mat_01_A] | 2 | unchanged (exit sign, wayfinding) | - |
| Emissive | SM_Prop_Neon_Shape_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Neon_Shape_02 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Neon_Shape_03 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Neon_Shape_04 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Neon_Shape_05 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Neon_Shape_06 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Neon_Shape_07 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Neon_Shape_08 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Bar_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Bar_02 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Diamond_Hands_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Escape_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Flamingo_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Neuroland_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Pink_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Pink_Flamingo_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Pink_Flamingo_02 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Syncola_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_Syncola_02 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sign_White_Cloud_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Light | L_SM_Prop_Neon_Shape_01 | 1 | dimmed to 35% (5.72 to 2), NightFlicker disabled | (-16.9, 2.6, -8.6) |
| Light | L_SM_Prop_Neon_Shape_02 | 1 | dimmed to 35% (5.72 to 2), NightFlicker disabled | (6.3, 2.6, -14.4) |
| Light | L_SM_Prop_Neon_Shape_03 | 1 | UNCHANGED - its range reaches corridor leg 1 | (4.6, 2.5, 16.9) |
| Light | L_SM_Prop_Neon_Shape_04 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-9.5, 2.5, 16.9) |
| Light | L_SM_Prop_Neon_Shape_05 | 1 | UNCHANGED - its range reaches corridor leg 1 | (20.4, 2.4, 16.1) |
| Light | L_SM_Prop_Neon_Shape_06 | 1 | dimmed to 35% (5.72 to 2), NightFlicker disabled | (-16.0, 2.5, -9.5) |
| Light | L_SM_Prop_Neon_Shape_07 | 1 | dimmed to 35% (5.72 to 2), NightFlicker disabled | (18.8, 2.5, 9.5) |
| Light | L_SM_Prop_Neon_Shape_08 | 1 | dimmed to 35% (5.72 to 2), NightFlicker disabled | (20.3, 3.2, -1.3) |
| Light | L_SM_Prop_Sign_Bar_01 | 1 | dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-16.0, 3.6, 7.6) |
| Light | L_SM_Prop_Sign_Bar_02 | 1 | dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-16.7, 3.4, 1.0) |
| Light | L_SM_Prop_Sign_Diamond_Hands_01 | 1 | dimmed to 35% (4.68 to 1.64), NightFlicker disabled | (-2.5, 4.4, -14.2) |
| Light | L_SM_Prop_Sign_Escape_01 | 1 | dimmed to 35% (3.12 to 1.09) | (3.8, 3.7, -14.4) |
| Light | L_SM_Prop_Sign_Flamingo_01 | 1 | dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (16.3, 4.0, 9.4) |
| Light | L_SM_Prop_Sign_Neuroland_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-2.3, 4.3, 16.8) |
| Light | L_SM_Prop_Sign_Pink_01 | 1 | dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-13.6, 3.6, -9.4) |
| Light | L_SM_Prop_Sign_Pink_Flamingo_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-12.5, 3.8, 16.8) |
| Light | L_SM_Prop_Sign_Pink_Flamingo_02 | 1 | dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-9.2, 3.4, -12.5) |
| Light | L_SM_Prop_Sign_Syncola_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (8.0, 4.0, 16.8) |
| Light | L_SM_Prop_Sign_Syncola_02 | 1 | UNCHANGED - its range reaches corridor leg 1 | (20.5, 3.6, 13.8) |
| Light | L_SM_Prop_Sign_White_Cloud_01 | 1 | dimmed to 35% (4.68 to 1.64), NightFlicker disabled | (20.4, 4.0, -1.3) |

**ceiling/club FX**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | FXLight_ColdWhite | 1 | dimmed to 35% (25 to 8.75) | (-2.3, 5.4, 1.3) |
| Light | L_SM_Prop_Disco_Ball_01 | 1 | off (inactive) | (-2.2, 4.8, 1.2) |

**ambient fill / wayfinding**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | FXLight_ExitSign | 1 | UNCHANGED - its range reaches corridor leg 1 | (6.3, 2.6, 14.6) |
| Light | L_SM_Prop_Exit_Sign_01 | 1 | unchanged (exit sign, wayfinding) | (3.8, 2.9, -14.4) |
| Light | L_SM_Prop_Exit_Sign_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (6.3, 2.9, 16.9) |

**ambient fill / props**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | L_SM_Prop_Jukebox_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (19.9, 0.9, 13.0) |
| Light | L_SM_Prop_TV_01 | 1 | off (inactive) | (20.7, 1.9, -8.0) |

**ambient fill / walls and furniture glow**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Emissive | SM_Bld_Base_Wall_01 [LED_Panel_02] | 81 | material swapped to LED_Panel_02_Off (emission 0) | - |
| Emissive | SM_Bld_Base_Wall_01 [Wall_12] | 4 | unchanged (glowing face points away from the main room) | - |
| Emissive | SM_Bld_Base_Wall_Door_01 [LED_Panel_02] | 2 | material swapped to LED_Panel_02_Off (emission 0) | - |
| Emissive | SM_Bld_Base_Wall_Door_Double_Large_01 [LED_Panel_02] | 2 | material swapped to LED_Panel_02_Off (emission 0) | - |
| Emissive | SM_Bld_Base_Wall_Door_Large_01 [Wall_12] | 1 | unchanged (glowing face points away from the main room) | - |
| Emissive | SM_Bld_Base_Wall_Half_01 [LED_Panel_01] | 9 | material swapped to LED_Panel_01_Dim (emission 25%) | - |
| Emissive | SM_Bld_Wall_Trim_02_Pillar_01 [PolygonClub_Mat_01_A] | 4 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Bld_Wall_Trim_02_Pillar_02 [PolygonClub_Mat_01_A] | 4 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sofa_02 [PolygonClub_Mat_01_A] | 2 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sofa_02_Corner_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sofa_02_Corner_02 [PolygonClub_Mat_01_A] | 4 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sofa_02_Corner_07 [PolygonClub_Mat_01_A] | 12 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sofa_02_Straight_01 [PolygonClub_Mat_01_A] | 2 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |
| Emissive | SM_Prop_Sofa_02_Straight_02 [PolygonClub_Mat_01_A] | 12 | material swapped to PolygonClub_Mat_01_A_Dim (emission 25%) | - |

**story lights**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Emissive | Back [Flipbook_Dancer_01_Frozen] | 10 | unchanged (silhouettes, unlit black) | - |
| Emissive | Back [Flipbook_Dancer_02_Frozen] | 8 | unchanged (silhouettes, unlit black) | - |
| Emissive | Front [Flipbook_Dancer_01_Frozen] | 10 | unchanged (silhouettes, unlit black) | - |
| Emissive | Front [Flipbook_Dancer_02_Frozen] | 8 | unchanged (silhouettes, unlit black) | - |

### Copy 2 (Loop2_LightsUp): "only the spot"


**stage/deck**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Emissive | SM_Bld_Base_Floor_Combined_01 [DanceFloor_Mat_01_Off] | 18 | material swapped to DanceFloor_Lit_Off (URP Lit, so lights can reach the floor) | - |
| Emissive | SM_Bld_Base_Wall_Half_01 [LED_Panel_01] | 16 | material swapped to LED_Panel_01_Off (emission 0) | - |
| Emissive | SM_Prop_Floor_Light_01 [PolygonClub_Mat_01_A] | 2 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Floor_Light_02 [PolygonClub_Mat_01_A] | 2 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Light_Stage_03_Ball_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Light_Stage_04_Light_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Screen_01 [LED_Panel_03] | 2 | material swapped to LED_Panel_03_Off (emission 0) | - |
| Emissive | SM_Prop_Screen_02 [LED_Panel_06] | 1 | material swapped to LED_Panel_06_Off (emission 0) | - |
| Light | L_SM_Prop_DJ_Deck_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-2.3, 2.3, 15.0) |
| Light | L_SM_Prop_DJ_Turntable_02_Screen_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-1.6, 2.3, 14.7) |
| Light | L_SM_Prop_Floor_Light_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-6.0, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (-0.5, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_02 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-4.0, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_02 | 1 | UNCHANGED - its range reaches corridor leg 1 | (1.5, 1.8, 12.8) |
| Light | L_SM_Prop_Light_Stage_03_Ball_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-6.9, 0.9, 17.0) |
| Light | L_SM_Prop_Light_Stage_04_Light_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (2.4, 0.7, 17.0) |
| Light | L_SM_Prop_Screen_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (0.6, 2.6, 16.8) |
| Light | L_SM_Prop_Screen_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-5.1, 2.6, 16.8) |
| Light | L_SM_Prop_Screen_02 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-2.3, 2.7, 16.8) |
| Light | L_SM_Prop_Speaker_Large_01 | 2 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-6.4, 2.0, 15.3) (1.9, 2.0, 15.3) |

**bar**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Emissive | SM_Prop_Bar_02 [Triangles_Wall_01] | 5 | material swapped to Triangles_Wall_01_Off (emission 0) | - |
| Emissive | SM_Prop_Bar_02_Corner_L_01 [Triangles_Wall_01] | 1 | material swapped to Triangles_Wall_01_Off (emission 0) | - |
| Emissive | SM_Prop_Bar_02_Corner_L_03 [Triangles_Wall_01] | 1 | material swapped to Triangles_Wall_01_Off (emission 0) | - |
| Emissive | SM_Prop_Bar_Half_02 [Triangles_Wall_01] | 1 | material swapped to Triangles_Wall_01_Off (emission 0) | - |
| Light | L_SM_Prop_Cash_Register_01 | 1 | off (inactive) | (-13.3, 1.6, 5.6) |
| Light | L_SM_Prop_Drinks_Fridge_01 | 1 | off (inactive) | (-14.5, 0.5, 1.4) |

**neon signs**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Emissive | SM_Prop_Exit_Sign_01 [PolygonClub_Mat_01_A] | 2 | unchanged (exit sign, wayfinding) | - |
| Emissive | SM_Prop_Neon_Shape_01 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Neon_Shape_02 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Neon_Shape_03 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Neon_Shape_04 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Neon_Shape_05 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Neon_Shape_06 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Neon_Shape_07 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Neon_Shape_08 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Bar_01 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Bar_02 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Diamond_Hands_01 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Escape_01 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Flamingo_01 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Neuroland_01 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Pink_01 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Pink_Flamingo_01 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Pink_Flamingo_02 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Syncola_01 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_Syncola_02 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Emissive | SM_Prop_Sign_White_Cloud_01 [PolygonClub_Mat_01_A_NeonOff] | 1 | unchanged (already off before this pass) | - |
| Light | L_SM_Prop_Neon_Shape_01 | 1 | off (inactive) | (-17.9, 2.6, -8.6) |
| Light | L_SM_Prop_Neon_Shape_02 | 1 | off (inactive) | (6.3, 2.6, -14.4) |
| Light | L_SM_Prop_Neon_Shape_03 | 1 | UNCHANGED - its range reaches corridor leg 1 | (4.6, 2.5, 16.9) |
| Light | L_SM_Prop_Neon_Shape_04 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-9.5, 2.5, 16.9) |
| Light | L_SM_Prop_Neon_Shape_05 | 1 | UNCHANGED - its range reaches corridor leg 1 | (19.4, 2.4, 16.1) |
| Light | L_SM_Prop_Neon_Shape_06 | 1 | off (inactive) | (-16.0, 2.5, -9.5) |
| Light | L_SM_Prop_Neon_Shape_07 | 1 | off (inactive) | (18.8, 2.5, 9.5) |
| Light | L_SM_Prop_Neon_Shape_08 | 1 | off (inactive) | (19.3, 3.2, -1.3) |
| Light | L_SM_Prop_Sign_Bar_01 | 1 | off (inactive) | (-17.2, 3.6, 7.6) |
| Light | L_SM_Prop_Sign_Bar_02 | 1 | off (inactive) | (-17.9, 3.4, 1.0) |
| Light | L_SM_Prop_Sign_Diamond_Hands_01 | 1 | off (inactive) | (-2.5, 4.4, -14.2) |
| Light | L_SM_Prop_Sign_Escape_01 | 1 | off (inactive) | (3.8, 3.7, -14.4) |
| Light | L_SM_Prop_Sign_Flamingo_01 | 1 | off (inactive) | (16.3, 4.0, 9.4) |
| Light | L_SM_Prop_Sign_Neuroland_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-2.3, 4.3, 16.8) |
| Light | L_SM_Prop_Sign_Pink_01 | 1 | off (inactive) | (-13.6, 3.6, -9.4) |
| Light | L_SM_Prop_Sign_Pink_Flamingo_01 | 1 | UNCHANGED - its range reaches the north corridor (leg 1, incl. the stretch west of door A) | (-12.5, 3.8, 16.8) |
| Light | L_SM_Prop_Sign_Pink_Flamingo_02 | 1 | off (inactive) | (-10.4, 3.4, -12.5) |
| Light | L_SM_Prop_Sign_Syncola_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (8.0, 4.0, 16.8) |
| Light | L_SM_Prop_Sign_Syncola_02 | 1 | UNCHANGED - its range reaches corridor leg 1 | (19.3, 3.6, 13.8) |
| Light | L_SM_Prop_Sign_White_Cloud_01 | 1 | off (inactive) | (19.2, 4.0, -1.3) |

**ceiling/club FX**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | L_SM_Prop_Disco_Ball_01 | 1 | off (inactive) | (-2.2, 4.8, 1.2) |

**ambient fill / wayfinding**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | FXLight_ExitSign | 1 | UNCHANGED - its range reaches corridor leg 1 | (6.3, 2.6, 14.6) |
| Light | L_SM_Prop_Exit_Sign_01 | 1 | unchanged (exit sign, wayfinding) | (3.8, 2.9, -14.4) |
| Light | L_SM_Prop_Exit_Sign_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (6.3, 2.9, 16.9) |

**ambient fill / props**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | L_SM_Prop_Jukebox_01 | 1 | UNCHANGED - its range reaches corridor leg 1 | (18.9, 0.9, 13.0) |
| Light | L_SM_Prop_TV_01 | 1 | off (inactive) | (19.7, 1.9, -8.0) |

**ambient fill / walls and furniture glow**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Emissive | SM_Bld_Base_Wall_01 [LED_Panel_02] | 81 | material swapped to LED_Panel_02_Off (emission 0) | - |
| Emissive | SM_Bld_Base_Wall_01 [Wall_12] | 4 | unchanged (glowing face points away from the main room) | - |
| Emissive | SM_Bld_Base_Wall_Door_01 [LED_Panel_02] | 2 | material swapped to LED_Panel_02_Off (emission 0) | - |
| Emissive | SM_Bld_Base_Wall_Door_Double_Large_01 [LED_Panel_02] | 2 | material swapped to LED_Panel_02_Off (emission 0) | - |
| Emissive | SM_Bld_Base_Wall_Door_Large_01 [Wall_12] | 1 | unchanged (glowing face points away from the main room) | - |
| Emissive | SM_Bld_Base_Wall_Half_01 [LED_Panel_01] | 9 | material swapped to LED_Panel_01_Off (emission 0) | - |
| Emissive | SM_Bld_Wall_Trim_02_Pillar_01 [PolygonClub_Mat_01_A] | 4 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Bld_Wall_Trim_02_Pillar_02 [PolygonClub_Mat_01_A] | 4 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Sofa_02 [PolygonClub_Mat_01_A] | 2 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Sofa_02_Corner_01 [PolygonClub_Mat_01_A] | 1 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Sofa_02_Corner_02 [PolygonClub_Mat_01_A] | 4 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Sofa_02_Corner_07 [PolygonClub_Mat_01_A] | 12 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Sofa_02_Straight_01 [PolygonClub_Mat_01_A] | 2 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |
| Emissive | SM_Prop_Sofa_02_Straight_02 [PolygonClub_Mat_01_A] | 12 | material swapped to PolygonClub_Mat_01_A_Off (emission 0) | - |

**story lights**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Emissive | Back [Flipbook_Dancer_01_Frozen] | 9 | unchanged (silhouettes, unlit black) | - |
| Emissive | Front [Flipbook_Dancer_01_Frozen] | 9 | unchanged (silhouettes, unlit black) | - |
| Emissive | Phone_Screen [Phone_Screen_Lit] | 1 | unchanged (story) | - |
| Light | FXLight_OperatingLamp | 1 | unchanged (story light on TheSpot) | (-2.9, 5.4, 1.9) |
| Light | FXLight_Siren_Blue | 1 | unchanged (siren, kept) | (-1.3, 2.4, -18.8) |
| Light | FXLight_Siren_Red | 1 | unchanged (siren, kept) | (-3.7, 2.4, -18.8) |

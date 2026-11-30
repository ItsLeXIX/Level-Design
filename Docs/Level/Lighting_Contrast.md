# Main room lighting contrast pass (copies 1 and 2)

Two passes. No bake, no lighting settings, packages, scripts or seating changed.

## LED walls restored (current state)

Copies 1 and 2 have the original wall materials again: `LED_Panel_02` (scrolling; 85 slots in copy 1, 79 in copy 2) and `LED_Panel_01` (25 slots each). Kept: the 6 `LED_Panel_02_Backdrop_Off` panels behind the ring, the screens, signs, lights and dance floor. **This replaces every statement below about wall panels being off or dimmed.** `LED_Panel_02_Off`, `LED_Panel_01_Dim` and `LED_Panel_01_Off` are no longer used by the scene.

Copy 2 door B in Play mode, exit sign at peak (mean / 95th / 99th percentile; the walls scroll, so wall figures vary a little over time):

| Area | Red phase | Blue phase |
|---|---|---|
| Ring | 23.1 / 102 / 241 | 21.4 / 87 / 241 |
| LED wall, right | 25.0 / 79 / 111 | same |
| LED wall, left | 15.6 / 59 / 96 | same |
| Green exit area | 25.5 / 90 / 125 | same |
| Front sofa | 18.5 / 27 / 29 | same |

The ring still has the brightest pixels, but the teal walls are close to it on average, cover far more of the frame, and in the blue phase the green exit area's 95th percentile (90) passes the ring's (87).

Leg 1 across copies is unchanged by the restore.

In Edit mode, the restored walls rendered solid magenta in copies 1 and 2 until Play mode had been entered once. Play mode renders them correctly.

## Open items

1. **Looking back at door A is not pixel-identical.** Thin slivers show along the door frame, where the models have real gaps and copies light them differently. In copy 0, door A is also open, so its exit-sign light spills through the doorway. Straight ahead at each teleport the copies match.
2. **FPS cost of the shadows** (table below). Baking would remove most of it.
3. Door A and lap-route timing have not been re-tested by hand since the first pass.

## Third pass

- **8 NE-corner lights** in copies 0 and 1 moved to the copy 2/3 positions: `Exit_Sign_01` (corner), the 4 toilet signs, `Jukebox_01`, `Neon_Shape_05`, `Sign_Syncola_02`.
- **`FXLight_ExitSign`:** soft shadows (tier Low) in all four copies. Copies 1 and 2 only: range 14 to **4.5**, pulse 10-80 to **3-24** (same 2 s period). Copies 0 and 3 keep range 14 and pulse 10-80. The corridor no longer has its green tint in any copy.

| Leg 1, at each copy's pulse peak (pixels differing by more than 2) | Copy 0 vs 1 | 1 vs 2 | 2 vs 3 |
|---|---|---|---|
| Straight down leg 1 | 13 | 4 | 19 |
| From the NE end looking west | 955 | 25 | 305 |
| Looking back at door A | 133587 (open door) | 5645 | 17509 |

Teleport check with door A open behind in the source copy: forward view differs by 4 pixels (1 to 2) and 19 pixels (2 to 3).

**Bleed:** exit sign, new lights and sirens on vs off (both siren phases): leg 3 and side rooms unchanged. In copy 2 the shortened exit sign shows faintly through the door A frame (at most 23 of 255).

**Copy 2 door B, mean / 95th / 99th percentile, exit sign at peak:**

| Area | Red phase | Blue phase |
|---|---|---|
| Ring | 22.6 / 102 / 241 | 20.9 / 87 / 241 |
| Green exit wall | 18.5 / 59 / 102 (was 45.2 / 107 / 187) | same |
| Front sofa | 18.5 / 27 / 29 | same |

**FPS now (same method as below):** copy 0 door B 123, copy 1 door B 142, copy 2 door B 254, copy 1 north end 152, copy 2 north end 268, leg 1 copies 1/2/3 228 / 288 / 219.

The sections below describe the second pass; where they differ, the figures above are current.

## Sirens (copy 2)

`FXLight_Siren_Red` / `_Blue` changed from point lights outside the entrance (intensity 600, range 20) to spots behind the ring: intensity 150, range 8, angle 105 / 80, soft shadows, aimed at the north wall around x -9.5. `FlickerLight` unchanged (they alternate). Positions: red (-10.6, 3.9, 14.6), blue (-8.6, 3.9, 14.6).

Door B view, mean / 95th percentile brightness (0-255):

| Area | First pass | Now, red | Now, blue |
|---|---|---|---|
| Ring area | 33 / 93 | 22.7 / 102 | 21.0 / 87 |
| Front sofa | 61 / 103 | 18.5 / 27 | 18.5 / 27 |
| Left sofa | 60 / 96 | 13.6 / 26 | 13.6 / 26 |
| Green exit wall, exit sign at 24 | - | 28.1 / 75 | 28.1 / 75 |
| Green exit wall, exit sign at peak 80 | - | 45.2 / 107 | - |

The ring holds the brightest pixels (99th percentile 241, against 29 on the sofas). Its mean is held down by the black figures.

## Shadows on 22 north-end lights, all four copies

Soft shadows, resolution tier Low. Copy 1: 17 dimmed to 35%, 4 screen lights off. Copy 2: 21 off. The door A prop exit sign keeps its intensity in every copy. Wall, door and ceiling pieces on the line between main room and north corridor now cast **two-sided** shadows (54-55 renderers per copy); this removed about 95% of the light getting round door A.

## Copy 3

`FXLight_ExitSign` copied into `Loop3_Outside/FX_Lights` with the same local position and settings.

## FPS (Play mode in the Editor, 1920x1080 camera, vSync off, average of 2 runs)

| View | Before | After | Frame time |
|---|---|---|---|
| Copy 0 door B | 289 | 122 | 3.5 to 8.2 ms |
| Copy 1 door B | 290 | 132 | 3.4 to 7.6 ms |
| Copy 2 door B | 268 | 270 | no change |
| Copy 1 north end | 317 | 166 | 3.2 to 6.0 ms |
| Copy 2 north end | 282 | 280 | no change |
| Copy 1 leg 1 | 358 | 232 | 2.8 to 4.3 ms |
| Copy 2 leg 1 | 334 | 308 | 3.0 to 3.2 ms |
| Copy 3 leg 1 | 349 | 227 | 2.9 to 4.4 ms |

URP logs that it halves shadow resolution to fit 80-128 shadow maps in the 2048 atlas. No errors or warnings.

## New lights (all Realtime, under `MainRoom/LightingContrast`)

| Copy | Name | Type | Colour | Intensity | Range | Angle outer / inner | Shadows |
|---|---|---|---|---|---|---|---|
| 1 | `FXLight_FrozenKey` | Spot | #B2CCF2 | 320 | 14 | 65 / 30 | Soft |
| 1 | `FXLight_Fill` | Spot (down) | #D1D1D6 | 20 | 15 | 160 / 110 | None |
| 2 | `FXLight_SpotFocus` | Spot (down) | #FFEDD1 | 220 | 7 | 63 / 45 | Soft |
| 2 | `FXLight_RingRim` | Spot | #EBF0FF | 90 | 18 | 34 / 18 | Soft |
| 2 | `FXLight_Fill` | Spot (down) | #CCCCD6 | 5 | 15 | 160 / 110 | None |

`FXLight_FrozenKey`, `FXLight_RingRim` and the sirens reach the corridor by range; **their shadows are what stop them**. Keep shadows on at bake time.

## Materials (`Assets/Materials/LightingContrast/`)

- `*_Dim`: duplicates with emission at 25% (copy 1). `*_Off` of the atlas, `LED_Panel_01` and `Triangles_Wall_01`: duplicates with emission 0 (copy 2).
- `LED_Panel_02/03/06_Off`, `DanceFloor_Lit_Off`: plain URP Lit, not duplicates, because the original shaders could not give a lit, non-glowing surface.
- `LED_Panel_02_Backdrop_Off`: lighter version on 6 wall panels behind the ring in copy 2, so the siren colour shows.

## Checks (second pass)

| Check | Result |
|---|---|
| Leg 1 across copies 0-3 | See open item 1 |
| New lights and sirens on vs off: corridor, leg 3, side rooms, both siren phases | No difference in copies 1-3 |
| Door B screenshots, copies 0-2 | Saved, plus `copy2_doorB_blue_phase.png` and `play_*` |
| Play mode | 0 errors, 0 warnings during FPS runs. Full route not re-run: no colliders or scripts changed |

Screenshots are in `Docs/Screenshots/LightingContrast/`. `before_*` show the room before either pass. `preview_copy2_doorB_siren150_NOT_APPLIED.png` is from the first pass and is out of date.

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
| Light | L_SM_Prop_DJ_Deck_01 | 1 | shadows on, dimmed to 35% (1.82 to 0.64), NightFlicker disabled | (-2.3, 2.3, 15.0) |
| Light | L_SM_Prop_DJ_Turntable_02_Screen_01 | 1 | shadows on, off | (-1.6, 2.3, 14.7) |
| Light | L_SM_Prop_Floor_Light_01 | 1 | shadows on, dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-6.0, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_01 | 1 | shadows on, dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-0.5, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_02 | 1 | shadows on, dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-4.0, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_02 | 1 | shadows on, dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (1.5, 1.8, 12.8) |
| Light | L_SM_Prop_Light_Stage_03_Ball_01 | 1 | shadows on, dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-6.9, 0.9, 17.0) |
| Light | L_SM_Prop_Light_Stage_04_Light_01 | 1 | shadows on, dimmed to 35% (7.8 to 2.73), NightFlicker disabled | (2.4, 0.7, 17.0) |
| Light | L_SM_Prop_Screen_01 | 1 | shadows on, off | (0.6, 2.6, 16.8) |
| Light | L_SM_Prop_Screen_01 | 1 | shadows on, off | (-5.1, 2.6, 16.8) |
| Light | L_SM_Prop_Screen_02 | 1 | shadows on, off | (-2.3, 2.7, 16.8) |
| Light | L_SM_Prop_Speaker_Large_01 | 2 | shadows on, dimmed to 35% (1.3 to 0.46) | (1.9, 2.0, 15.3) (-6.4, 2.0, 15.3) |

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
| Light | L_SM_Prop_Neon_Shape_03 | 1 | shadows on, dimmed to 35% (5.72 to 2), NightFlicker disabled | (4.6, 2.5, 16.9) |
| Light | L_SM_Prop_Neon_Shape_04 | 1 | shadows on, dimmed to 35% (5.72 to 2), NightFlicker disabled | (-9.5, 2.5, 16.9) |
| Light | L_SM_Prop_Neon_Shape_05 | 1 | shadows on, dimmed to 35% (5.72 to 2), NightFlicker disabled | (20.4, 2.4, 16.1) |
| Light | L_SM_Prop_Neon_Shape_06 | 1 | dimmed to 35% (5.72 to 2), NightFlicker disabled | (-16.0, 2.5, -9.5) |
| Light | L_SM_Prop_Neon_Shape_07 | 1 | dimmed to 35% (5.72 to 2), NightFlicker disabled | (18.8, 2.5, 9.5) |
| Light | L_SM_Prop_Neon_Shape_08 | 1 | dimmed to 35% (5.72 to 2), NightFlicker disabled | (20.3, 3.2, -1.3) |
| Light | L_SM_Prop_Sign_Bar_01 | 1 | dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-16.0, 3.6, 7.6) |
| Light | L_SM_Prop_Sign_Bar_02 | 1 | dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-16.7, 3.4, 1.0) |
| Light | L_SM_Prop_Sign_Diamond_Hands_01 | 1 | dimmed to 35% (4.68 to 1.64), NightFlicker disabled | (-2.5, 4.4, -14.2) |
| Light | L_SM_Prop_Sign_Escape_01 | 1 | dimmed to 35% (3.12 to 1.09) | (3.8, 3.7, -14.4) |
| Light | L_SM_Prop_Sign_Flamingo_01 | 1 | dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (16.3, 4.0, 9.4) |
| Light | L_SM_Prop_Sign_Neuroland_01 | 1 | shadows on, dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-2.3, 4.3, 16.8) |
| Light | L_SM_Prop_Sign_Pink_01 | 1 | dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-13.6, 3.6, -9.4) |
| Light | L_SM_Prop_Sign_Pink_Flamingo_01 | 1 | shadows on, dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-12.5, 3.8, 16.8) |
| Light | L_SM_Prop_Sign_Pink_Flamingo_02 | 1 | dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (-9.2, 3.4, -12.5) |
| Light | L_SM_Prop_Sign_Syncola_01 | 1 | shadows on, dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (8.0, 4.0, 16.8) |
| Light | L_SM_Prop_Sign_Syncola_02 | 1 | shadows on, dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (20.5, 3.6, 13.8) |
| Light | L_SM_Prop_Sign_White_Cloud_01 | 1 | dimmed to 35% (4.68 to 1.64), NightFlicker disabled | (20.4, 4.0, -1.3) |

**ceiling/club FX**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | FXLight_ColdWhite | 1 | dimmed to 35% (25 to 8.75) | (-2.3, 5.4, 1.3) |
| Light | L_SM_Prop_Disco_Ball_01 | 1 | off (inactive) | (-2.2, 4.8, 1.2) |

**ambient fill / wayfinding**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | FXLight_ExitSign | 1 | unchanged (kept: guides to door A) | (6.3, 2.6, 14.6) |
| Light | L_SM_Prop_Exit_Sign_01 | 1 | unchanged (exit sign, wayfinding) | (3.8, 2.9, -14.4) |
| Light | L_SM_Prop_Exit_Sign_01 | 1 | shadows on | (6.3, 2.9, 16.9) |

**ambient fill / props**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | L_SM_Prop_Jukebox_01 | 1 | shadows on, dimmed to 35% (5.2 to 1.82), NightFlicker disabled | (19.9, 0.9, 13.0) |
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
| Light | L_SM_Prop_DJ_Deck_01 | 1 | shadows on, off | (-2.3, 2.3, 15.0) |
| Light | L_SM_Prop_DJ_Turntable_02_Screen_01 | 1 | shadows on, off | (-1.6, 2.3, 14.7) |
| Light | L_SM_Prop_Floor_Light_01 | 1 | shadows on, off | (-6.0, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_01 | 1 | shadows on, off | (-0.5, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_02 | 1 | shadows on, off | (-4.0, 1.8, 12.8) |
| Light | L_SM_Prop_Floor_Light_02 | 1 | shadows on, off | (1.5, 1.8, 12.8) |
| Light | L_SM_Prop_Light_Stage_03_Ball_01 | 1 | shadows on, off | (-6.9, 0.9, 17.0) |
| Light | L_SM_Prop_Light_Stage_04_Light_01 | 1 | shadows on, off | (2.4, 0.7, 17.0) |
| Light | L_SM_Prop_Screen_01 | 1 | shadows on, off | (0.6, 2.6, 16.8) |
| Light | L_SM_Prop_Screen_01 | 1 | shadows on, off | (-5.1, 2.6, 16.8) |
| Light | L_SM_Prop_Screen_02 | 1 | shadows on, off | (-2.3, 2.7, 16.8) |
| Light | L_SM_Prop_Speaker_Large_01 | 2 | shadows on, off | (-6.4, 2.0, 15.3) (1.9, 2.0, 15.3) |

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
| Light | L_SM_Prop_Neon_Shape_03 | 1 | shadows on, off | (4.6, 2.5, 16.9) |
| Light | L_SM_Prop_Neon_Shape_04 | 1 | shadows on, off | (-9.5, 2.5, 16.9) |
| Light | L_SM_Prop_Neon_Shape_05 | 1 | shadows on, off | (19.4, 2.4, 16.1) |
| Light | L_SM_Prop_Neon_Shape_06 | 1 | off (inactive) | (-16.0, 2.5, -9.5) |
| Light | L_SM_Prop_Neon_Shape_07 | 1 | off (inactive) | (18.8, 2.5, 9.5) |
| Light | L_SM_Prop_Neon_Shape_08 | 1 | off (inactive) | (19.3, 3.2, -1.3) |
| Light | L_SM_Prop_Sign_Bar_01 | 1 | off (inactive) | (-17.2, 3.6, 7.6) |
| Light | L_SM_Prop_Sign_Bar_02 | 1 | off (inactive) | (-17.9, 3.4, 1.0) |
| Light | L_SM_Prop_Sign_Diamond_Hands_01 | 1 | off (inactive) | (-2.5, 4.4, -14.2) |
| Light | L_SM_Prop_Sign_Escape_01 | 1 | off (inactive) | (3.8, 3.7, -14.4) |
| Light | L_SM_Prop_Sign_Flamingo_01 | 1 | off (inactive) | (16.3, 4.0, 9.4) |
| Light | L_SM_Prop_Sign_Neuroland_01 | 1 | shadows on, off | (-2.3, 4.3, 16.8) |
| Light | L_SM_Prop_Sign_Pink_01 | 1 | off (inactive) | (-13.6, 3.6, -9.4) |
| Light | L_SM_Prop_Sign_Pink_Flamingo_01 | 1 | shadows on, off | (-12.5, 3.8, 16.8) |
| Light | L_SM_Prop_Sign_Pink_Flamingo_02 | 1 | off (inactive) | (-10.4, 3.4, -12.5) |
| Light | L_SM_Prop_Sign_Syncola_01 | 1 | shadows on, off | (8.0, 4.0, 16.8) |
| Light | L_SM_Prop_Sign_Syncola_02 | 1 | shadows on, off | (19.3, 3.6, 13.8) |
| Light | L_SM_Prop_Sign_White_Cloud_01 | 1 | off (inactive) | (19.2, 4.0, -1.3) |

**ceiling/club FX**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | L_SM_Prop_Disco_Ball_01 | 1 | off (inactive) | (-2.2, 4.8, 1.2) |

**ambient fill / wayfinding**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | FXLight_ExitSign | 1 | unchanged (kept: guides to door A) | (6.3, 2.6, 14.6) |
| Light | L_SM_Prop_Exit_Sign_01 | 1 | unchanged (exit sign, wayfinding) | (3.8, 2.9, -14.4) |
| Light | L_SM_Prop_Exit_Sign_01 | 1 | shadows on | (6.3, 2.9, 16.9) |

**ambient fill / props**

| Kind | Object | Count | What was done | Position(s), copy-local |
|---|---|---|---|---|
| Light | L_SM_Prop_Jukebox_01 | 1 | shadows on, off | (18.9, 0.9, 13.0) |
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
| Light | FXLight_Siren_Blue | 1 | spot, intensity 150, moved behind the ring (see Sirens) | (-8.6, 3.9, 14.6) |
| Light | FXLight_Siren_Red | 1 | spot, intensity 150, moved behind the ring (see Sirens) | (-10.6, 3.9, 14.6) |

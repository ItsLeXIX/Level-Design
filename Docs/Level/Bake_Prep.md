# Bake preparation (not baked)

No Generate Lighting or Clear Baked Data was run.

## Read before baking

1. **Scrolling LEDs will bake a frozen glow.** `LED_Panel_02`, `LED_Panel_03`, `LED_Panel_06` (and `DanceFloor_Mat_01`) are set to **Baked Emissive**, and the wall pieces are Contribute GI. The materials were not changed. Set their Global Illumination to None before baking if you do not want that.
2. `LED_Panel_01`, `PolygonClub_Mat_01_A`, `PolygonClub_Mat_01_A_Dim`, `Triangles_Wall_01(_Dim)`, `Wall_12` and `_Glass` are **Any Emissive**, so their glow bakes too (realtime GI is off).
3. **Until you bake, Baked lights still render in real time**, now with soft shadows. URP then runs out of shadow atlas and drops some shadows (242 warnings in the route test), which lets a little light into leg 1. With the Baked lights switched off, leg 1 matches as before.
4. **Lap 2 collapse blackout: total.** `CorridorEvent` now also disables each blackout light's scripts and hides `blackoutObjects`. `Event_Collapse` has 12 lights (5 `FXLight_Flicker`, 4 toilet signs, both corner exit signs, `Drinks_Fridge_02`, which spilled in through the wall) and 5 glowing meshes (3 leg 2 tubes, 2 exit signs). Play test: all 17 dark on 33 of 33 frames, all back afterwards. Only the scene-wide `Moonlight` still lights the view.
   - The script re-enables **every** script on a blackout light afterwards, including any that was off before.
   - After a bake, glow that emissive meshes baked into lightmaps cannot be blacked out (see items 1 and 2).
6. **Leg 1 between copies 0/1 and 2/3 now differs slightly even with Realtime lights only:** about 6,000 of 518,400 pixels straight down (was 13 and 19), faint seams along the north wall, at most 38 of 255. Copy 1 vs 2 is 4. It comes from the toilet signs now casting realtime shadows in every copy, which squeezes the shadow atlas. With their shadows off it drops to about 630. Not changed; options are shadows off on those signs or a larger additional-light shadow atlas (not tested).
5. Edit mode showed the restored LED walls as solid magenta until Play mode had been entered once.

## Lightmap UVs

Generate Lightmap UVs enabled on 836 of 836 models in `Assets/PolygonNightclubs/Models`. 0 import errors, 66 warnings, all "A polygon of Mesh ... is self-intersecting and has been discarded": `Mechanical_Bull_Pit_01_Collision` (38), `Mechanical_Bull_Pit_01` (23), `Extinguisher_01` (4), `Ice_Tong_01` (1). Every lightmap receiver has UV2.

## Light modes (active lights)

| Copy | Realtime | Baked | Inactive, untouched |
|---|---|---|---|
| 0 | 50 | 9 | 184 |
| 1 | 22 | 37 | 186 |
| 2 | 23 | 5 | 224 |
| 3 | 59 | 9 | 180 |
| Moonlight | 0 | 1 | 0 |
| Total | 154 | 61 | 774 |

Realtime = 25 `FXLight_*` + 105 prop lights with `NightFlicker` (your choice) + the 4 toilet signs and 2 corner exit signs in every copy (24). Baked lights have Shadow Type Soft. Realtime lights were not changed.

### Switched by a script but not named `FXLight_`

In copy 2, by `Event_Collapse`: the 4 toilet signs, both corner exit signs and `Drinks_Fridge_02`. The same sign lights are Realtime in copies 0, 1 and 3 so the copies match.

### Every light that stays Realtime

| Copy | Light | Reason it stays Realtime | Count | Position(s), copy-local |
|---|---|---|---|---|
| 0 | `L_SM_Prop_DJ_Deck_01` | NightFlicker | 1 | (-2.3, 2.3, 15.0) |
| 0 | `L_SM_Prop_DJ_Turntable_02_Screen_01` | NightFlicker | 1 | (-1.7, 2.3, 14.7) |
| 0 | `L_SM_Prop_Disco_Ball_01` | NightFlicker | 1 | (-2.2, 4.8, 1.2) |
| 0 | `L_SM_Prop_Drinks_Fridge_01` | NightFlicker | 1 | (-13.5, 0.5, 1.4) |
| 0 | `L_SM_Prop_Drinks_Fridge_02` | NightFlicker | 1 | (27.5, 0.4, 6.9) |
| 0 | `L_SM_Prop_Floor_Light_01` | NightFlicker | 2 | (-0.5, 1.8, 12.8) (-6.0, 1.8, 12.8) |
| 0 | `L_SM_Prop_Floor_Light_02` | NightFlicker | 2 | (1.5, 1.8, 12.8) (-4.0, 1.8, 12.8) |
| 0 | `L_SM_Prop_Jukebox_01` | NightFlicker | 1 | (18.9, 0.9, 13.0) |
| 0 | `L_SM_Prop_Light_Stage_03_Ball_01` | NightFlicker | 1 | (-6.9, 0.9, 17.0) |
| 0 | `L_SM_Prop_Light_Stage_04_Light_01` | NightFlicker | 1 | (2.4, 0.7, 17.0) |
| 0 | `L_SM_Prop_Lighting_Tube_01_Light_01` | NightFlicker | 8 | (0.0, 2.6, 18.8) (10.0, 2.6, 18.8) (12.5, 2.6, -16.3) (20.0, 2.6, 18.8) (22.5, 2.6, -16.3) (28.8, 2.6, 1.3) (28.8, 2.6, 11.3) (28.8, 2.6, -8.8) |
| 0 | `L_SM_Prop_Neon_Shape_01` | NightFlicker | 1 | (-16.9, 2.6, -8.6) |
| 0 | `L_SM_Prop_Neon_Shape_02` | NightFlicker | 1 | (6.3, 2.6, -14.4) |
| 0 | `L_SM_Prop_Neon_Shape_03` | NightFlicker | 1 | (4.6, 2.5, 16.9) |
| 0 | `L_SM_Prop_Neon_Shape_04` | NightFlicker | 1 | (-9.5, 2.5, 16.9) |
| 0 | `L_SM_Prop_Neon_Shape_05` | NightFlicker | 1 | (19.4, 2.4, 16.1) |
| 0 | `L_SM_Prop_Neon_Shape_06` | NightFlicker | 1 | (-16.0, 2.5, -9.5) |
| 0 | `L_SM_Prop_Neon_Shape_07` | NightFlicker | 1 | (18.8, 2.5, 9.5) |
| 0 | `L_SM_Prop_Neon_Shape_08` | NightFlicker | 1 | (20.3, 3.2, -1.3) |
| 0 | `L_SM_Prop_Screen_01` | NightFlicker | 2 | (0.6, 2.6, 16.8) (-5.2, 2.6, 16.8) |
| 0 | `L_SM_Prop_Screen_02` | NightFlicker | 1 | (-2.3, 2.7, 16.8) |
| 0 | `L_SM_Prop_Sign_Bar_01` | NightFlicker | 1 | (-16.0, 3.6, 7.6) |
| 0 | `L_SM_Prop_Sign_Bar_02` | NightFlicker | 1 | (-16.7, 3.4, 1.0) |
| 0 | `L_SM_Prop_Sign_Club_01` | NightFlicker | 1 | (-2.5, 2.8, -19.6) |
| 0 | `L_SM_Prop_Sign_Diamond_Hands_01` | NightFlicker | 1 | (-2.5, 4.4, -14.2) |
| 0 | `L_SM_Prop_Sign_Flamingo_01` | NightFlicker | 1 | (16.3, 4.0, 9.4) |
| 0 | `L_SM_Prop_Sign_Neuroland_01` | NightFlicker | 1 | (-2.3, 4.3, 16.8) |
| 0 | `L_SM_Prop_Sign_Pink_01` | NightFlicker | 1 | (-13.6, 3.6, -9.4) |
| 0 | `L_SM_Prop_Sign_Pink_Flamingo_01` | NightFlicker | 1 | (-12.5, 3.8, 16.8) |
| 0 | `L_SM_Prop_Sign_Pink_Flamingo_02` | NightFlicker | 1 | (-9.2, 3.4, -12.5) |
| 0 | `L_SM_Prop_Sign_Syncola_01` | NightFlicker | 1 | (8.0, 4.0, 16.8) |
| 0 | `L_SM_Prop_Sign_Syncola_02` | NightFlicker | 1 | (19.3, 3.6, 13.8) |
| 0 | `L_SM_Prop_Sign_White_Cloud_01` | NightFlicker | 1 | (20.4, 4.0, -1.3) |
| 0 | `L_SM_Prop_TV_01` | NightFlicker | 1 | (20.7, 1.9, -8.0) |
| 1 | `FXLight_ColdWhite` | named FXLight_ | 1 | (-2.3, 5.4, 1.3) |
| 1 | `FXLight_ExitSign` | named FXLight_; PulseLight | 1 | (6.3, 2.6, 14.6) |
| 1 | `FXLight_Fill` | named FXLight_ | 1 | (0.0, 5.5, 1.0) |
| 1 | `FXLight_FrozenKey` | named FXLight_ | 1 | (-4.0, 4.5, 7.0) |
| 1 | `FXLight_OfficeSpill` | named FXLight_; CorridorEvent Event_OfficeSlam turnOff | 1 | (25.0, 2.4, -8.8) |
| 1 | `L_SM_Prop_Display_Board_01` | NightFlicker | 1 | (27.9, 1.6, -12.5) |
| 1 | `L_SM_Prop_Drinks_Fridge_02` | NightFlicker | 1 | (27.5, 0.4, 6.9) |
| 1 | `L_SM_Prop_Lighting_Tube_01_Light_01` | NightFlicker | 8 | (0.0, 2.6, 18.8) (10.0, 2.6, 18.8) (12.5, 2.6, -16.3) (20.0, 2.6, 18.8) (22.5, 2.6, -16.3) (28.8, 2.6, 1.3) (28.8, 2.6, 11.3) (28.8, 2.6, -8.8) |
| 1 | `L_SM_Prop_Sign_Club_01` | NightFlicker | 1 | (-2.5, 2.8, -19.6) |
| 2 | `FXLight_ExitSign` | named FXLight_; PulseLight | 1 | (6.3, 2.6, 14.6) |
| 2 | `FXLight_Fill` | named FXLight_ | 1 | (0.0, 5.5, 1.0) |
| 2 | `FXLight_Flicker_1` | named FXLight_; FlickerLight; CorridorEvent Event_Collapse blackoutLights | 1 | (28.8, 2.6, 11.3) |
| 2 | `FXLight_Flicker_2` | named FXLight_; FlickerLight; CorridorEvent Event_Collapse blackoutLights | 1 | (28.8, 2.6, 1.3) |
| 2 | `FXLight_Flicker_3` | named FXLight_; FlickerLight; CorridorEvent Event_Collapse blackoutLights | 1 | (28.8, 2.6, -8.8) |
| 2 | `FXLight_Flicker_3 (1)` | named FXLight_; FlickerLight; CorridorEvent Event_Collapse blackoutLights | 1 | (22.5, 2.6, -16.3) |
| 2 | `FXLight_Flicker_3 (2)` | named FXLight_; FlickerLight; CorridorEvent Event_Collapse blackoutLights | 1 | (12.5, 2.6, -16.3) |
| 2 | `FXLight_OperatingLamp` | named FXLight_ | 1 | (-2.9, 5.4, 1.9) |
| 2 | `FXLight_RingRim` | named FXLight_ | 1 | (-4.1, 1.9, 4.7) |
| 2 | `FXLight_Siren_Blue` | named FXLight_; FlickerLight | 1 | (-8.6, 3.9, 14.6) |
| 2 | `FXLight_Siren_Red` | named FXLight_; FlickerLight | 1 | (-10.6, 3.9, 14.6) |
| 2 | `FXLight_SpotFocus` | named FXLight_ | 1 | (-2.9, 4.9, 1.9) |
| 2 | `L_SM_Prop_Drinks_Fridge_02` | NightFlicker | 1 | (26.5, 0.4, 6.9) |
| 2 | `L_SM_Prop_Lighting_Tube_01_Light_01` | NightFlicker | 3 | (0.0, 2.6, 18.8) (10.0, 2.6, 18.8) (20.0, 2.6, 18.8) |
| 2 | `L_SM_Prop_Sign_Club_01` | NightFlicker | 1 | (-2.5, 2.8, -19.6) |
| 3 | `FXLight_ExitSign` | named FXLight_; PulseLight | 1 | (6.3, 2.6, 14.6) |
| 3 | `FXLight_Key` | named FXLight_; CorridorEvent Event_KeyPickup turnOff | 1 | (23.0, 2.5, -12.6) |
| 3 | `FXLight_OfficeDoor` | named FXLight_ | 1 | (28.2, 2.8, -8.8) |
| 3 | `FXLight_Outside` | named FXLight_ | 1 | (-2.5, 2.0, -22.0) |
| 3 | `FXLight_Tube_1` | named FXLight_; CorridorEvent Event_TubeDies_1 turnOff | 1 | (28.8, 2.6, -12.0) |
| 3 | `FXLight_Tube_2` | named FXLight_; CorridorEvent Event_TubeDies_2 turnOff | 1 | (28.8, 2.6, -16.2) |
| 3 | `FXLight_Tube_3` | named FXLight_; CorridorEvent Event_TubeDies_3 turnOff | 1 | (20.0, 2.6, -16.3) |
| 3 | `FXLight_Tube_4` | named FXLight_; CorridorEvent Event_TubeDies_4 turnOff | 1 | (12.0, 2.6, -16.3) |
| 3 | `L_SM_Prop_DJ_Deck_01` | NightFlicker | 1 | (-2.3, 2.3, 15.0) |
| 3 | `L_SM_Prop_DJ_Turntable_02_Screen_01` | NightFlicker | 1 | (-1.7, 2.3, 14.7) |
| 3 | `L_SM_Prop_Disco_Ball_01` | NightFlicker | 1 | (-2.2, 4.8, 1.2) |
| 3 | `L_SM_Prop_Display_Board_01` | NightFlicker | 1 | (26.9, 1.6, -12.5) |
| 3 | `L_SM_Prop_Drinks_Fridge_01` | NightFlicker | 1 | (-14.5, 0.5, 1.4) |
| 3 | `L_SM_Prop_Drinks_Fridge_02` | NightFlicker | 1 | (26.5, 0.4, 6.9) |
| 3 | `L_SM_Prop_Floor_Light_01` | NightFlicker | 2 | (-0.5, 1.8, 12.8) (-6.0, 1.8, 12.8) |
| 3 | `L_SM_Prop_Floor_Light_02` | NightFlicker | 2 | (1.5, 1.8, 12.8) (-4.0, 1.8, 12.8) |
| 3 | `L_SM_Prop_Jukebox_01` | NightFlicker | 1 | (18.9, 0.9, 13.0) |
| 3 | `L_SM_Prop_Light_Stage_03_Ball_01` | NightFlicker | 1 | (-6.9, 0.9, 17.0) |
| 3 | `L_SM_Prop_Light_Stage_04_Light_01` | NightFlicker | 1 | (2.4, 0.7, 17.0) |
| 3 | `L_SM_Prop_Lighting_Tube_01_Light_01` | NightFlicker | 8 | (0.0, 2.6, 18.8) (10.0, 2.6, 18.8) (12.5, 2.6, -16.3) (20.0, 2.6, 18.8) (22.5, 2.6, -16.3) (28.8, 2.6, 1.3) (28.8, 2.6, 11.3) (28.8, 2.6, -8.8) |
| 3 | `L_SM_Prop_Neon_Shape_01` | NightFlicker | 1 | (-17.9, 2.6, -8.6) |
| 3 | `L_SM_Prop_Neon_Shape_02` | NightFlicker | 1 | (6.3, 2.6, -14.4) |
| 3 | `L_SM_Prop_Neon_Shape_03` | NightFlicker | 1 | (4.6, 2.5, 16.9) |
| 3 | `L_SM_Prop_Neon_Shape_04` | NightFlicker | 1 | (-9.5, 2.5, 16.9) |
| 3 | `L_SM_Prop_Neon_Shape_05` | NightFlicker | 1 | (19.4, 2.4, 16.1) |
| 3 | `L_SM_Prop_Neon_Shape_06` | NightFlicker | 1 | (-16.0, 2.5, -9.5) |
| 3 | `L_SM_Prop_Neon_Shape_07` | NightFlicker | 1 | (18.8, 2.5, 9.5) |
| 3 | `L_SM_Prop_Neon_Shape_08` | NightFlicker | 1 | (19.3, 3.2, -1.3) |
| 3 | `L_SM_Prop_Screen_01` | NightFlicker | 2 | (0.7, 2.6, 16.8) (-5.2, 2.6, 16.8) |
| 3 | `L_SM_Prop_Screen_02` | NightFlicker | 1 | (-2.3, 2.7, 16.8) |
| 3 | `L_SM_Prop_Sign_Bar_01` | NightFlicker | 1 | (-17.2, 3.6, 7.6) |
| 3 | `L_SM_Prop_Sign_Bar_02` | NightFlicker | 1 | (-17.9, 3.4, 1.0) |
| 3 | `L_SM_Prop_Sign_Club_01` | NightFlicker | 1 | (-2.5, 2.8, -19.6) |
| 3 | `L_SM_Prop_Sign_Diamond_Hands_01` | NightFlicker | 1 | (-2.5, 4.4, -14.2) |
| 3 | `L_SM_Prop_Sign_Flamingo_01` | NightFlicker | 1 | (16.3, 4.0, 9.4) |
| 3 | `L_SM_Prop_Sign_Neuroland_01` | NightFlicker | 1 | (-2.3, 4.3, 16.8) |
| 3 | `L_SM_Prop_Sign_Pink_01` | NightFlicker | 1 | (-13.6, 3.6, -9.4) |
| 3 | `L_SM_Prop_Sign_Pink_Flamingo_01` | NightFlicker | 1 | (-12.5, 3.8, 16.8) |
| 3 | `L_SM_Prop_Sign_Pink_Flamingo_02` | NightFlicker | 1 | (-10.4, 3.4, -12.5) |
| 3 | `L_SM_Prop_Sign_Syncola_01` | NightFlicker | 1 | (8.0, 4.0, 16.8) |
| 3 | `L_SM_Prop_Sign_Syncola_02` | NightFlicker | 1 | (19.3, 3.6, 13.8) |
| 3 | `L_SM_Prop_Sign_White_Cloud_01` | NightFlicker | 1 | (19.2, 4.0, -1.3) |
| 3 | `L_SM_Prop_TV_01` | NightFlicker | 1 | (19.7, 1.9, -8.0) |
| 0 | `L_SM_Prop_Exit_Sign_01` | matches the copy 2 collapse light | 1 | (28.8, 2.9, -15.9) |
| 0 | `L_SM_Prop_Exit_Sign_01` | matches the copy 2 collapse light | 1 | (28.4, 2.9, 18.8) |
| 0 | `L_SM_Prop_Sign_Toilet_F_01` | matches the copy 2 collapse light | 1 | (27.3, 1.7, 10.3) |
| 0 | `L_SM_Prop_Sign_Toilet_F_02` | matches the copy 2 collapse light | 1 | (27.3, 1.5, 8.8) |
| 0 | `L_SM_Prop_Sign_Toilet_M_01` | matches the copy 2 collapse light | 1 | (27.3, 1.7, 15.2) |
| 0 | `L_SM_Prop_Sign_Toilet_M_02` | matches the copy 2 collapse light | 1 | (27.3, 1.5, 13.8) |
| 1 | `L_SM_Prop_Exit_Sign_01` | matches the copy 2 collapse light | 1 | (28.8, 2.9, -15.9) |
| 1 | `L_SM_Prop_Exit_Sign_01` | matches the copy 2 collapse light | 1 | (28.4, 2.9, 18.8) |
| 1 | `L_SM_Prop_Sign_Toilet_F_01` | matches the copy 2 collapse light | 1 | (27.3, 1.7, 10.3) |
| 1 | `L_SM_Prop_Sign_Toilet_F_02` | matches the copy 2 collapse light | 1 | (27.3, 1.5, 8.8) |
| 1 | `L_SM_Prop_Sign_Toilet_M_01` | matches the copy 2 collapse light | 1 | (27.3, 1.7, 15.2) |
| 1 | `L_SM_Prop_Sign_Toilet_M_02` | matches the copy 2 collapse light | 1 | (27.3, 1.5, 13.8) |
| 2 | `L_SM_Prop_Exit_Sign_01` | matches the copy 2 collapse light | 1 | (28.8, 2.9, -15.9) |
| 2 | `L_SM_Prop_Exit_Sign_01` | matches the copy 2 collapse light | 1 | (28.4, 2.9, 18.8) |
| 2 | `L_SM_Prop_Sign_Toilet_F_01` | matches the copy 2 collapse light | 1 | (27.3, 1.7, 10.3) |
| 2 | `L_SM_Prop_Sign_Toilet_F_02` | matches the copy 2 collapse light | 1 | (27.3, 1.5, 8.8) |
| 2 | `L_SM_Prop_Sign_Toilet_M_01` | matches the copy 2 collapse light | 1 | (27.3, 1.7, 15.2) |
| 2 | `L_SM_Prop_Sign_Toilet_M_02` | matches the copy 2 collapse light | 1 | (27.3, 1.5, 13.8) |
| 3 | `L_SM_Prop_Exit_Sign_01` | matches the copy 2 collapse light | 1 | (28.8, 2.9, -15.9) |
| 3 | `L_SM_Prop_Exit_Sign_01` | matches the copy 2 collapse light | 1 | (28.4, 2.9, 18.8) |
| 3 | `L_SM_Prop_Sign_Toilet_F_01` | matches the copy 2 collapse light | 1 | (27.3, 1.7, 10.3) |
| 3 | `L_SM_Prop_Sign_Toilet_F_02` | matches the copy 2 collapse light | 1 | (27.3, 1.5, 8.8) |
| 3 | `L_SM_Prop_Sign_Toilet_M_01` | matches the copy 2 collapse light | 1 | (27.3, 1.7, 15.2) |
| 3 | `L_SM_Prop_Sign_Toilet_M_02` | matches the copy 2 collapse light | 1 | (27.3, 1.5, 13.8) |

## Static flags

| Category | Copy 0 | 1 | 2 | 3 |
|---|---|---|---|---|
| Contribute GI, Lightmaps | 896 | 899 | 901 | 902 |
| Contribute GI, Light Probes | 581 | 549 | 643 | 624 |
| Non-static (toggled, moved, animated) | 96 | 55 | 54 | 25 |
| Inactive, left as is | 0 | 0 | 3 | 9 |

Another 23 renderers outside the copies (player) are non-static. 47 objects that were static but toggled (door leaves, screens) had their static flags cleared.

- **Lightmaps:** building pieces (walls, floors, ceilings, pillars, stairs), bar counters, stage, shelves, and other props 1.5 m or larger.
- **Light Probes:** bottles, glasses, chairs, stools, signs, small decor, and thin or complex shapes of any size (pipes, railings, handrails, plants, dancing cages).
- All door leaves are non-static in every copy, so the copies bake alike.

## Light probes

`LightProbes_MainRoom` under each copy's `MainRoom`: copy 0: 303, copy 1: 269, copy 2: 267, copy 3: 263 (0.3 m and 1.8 m above the floor; denser near TheSpot, crowds and bar; none inside geometry). The 6 existing groups are unchanged.

## Lighting settings

`Assets/Settings/Club_Lighting.lighting`, assigned to `Main.unity` (none was assigned before): Baked GI on, Realtime GI off, Baked Indirect, Progressive GPU, resolution 10, padding 2, max size 2048, compressed, AO off, Non-Directional.

**Lightmap estimate** (from surface area, not from the Lighting window, which shows nothing before a bake): about 43,000 m2 of lightmapped surface, 4.3 M texels, so roughly **2 to 3 maps of 2048**.

## Git LFS

`*.exr` was already tracked. `LightingData.asset` was marked `binary` only; it is now `lfs`.

## Checks

| Check | Result |
|---|---|
| Play mode route, cinematic to exit | Completed in 121 s (about 127 s documented), fade reached 1.0, 0 errors, 242 shadow atlas warnings (item 3) |
| Events | Office slam, both door B returns, collapse, key pickup, 4 tube deaths, closing walls: all switched |
| Flicker | All 7 `FlickerLight`s toggled; all 105 `NightFlicker` lights varied; exit-sign pulses ran (10-80 and 3-24) |
| Leg 1, Realtime lights only | Straight down: 13 / 4 / 19 pixels differ (0-1, 1-2, 2-3), same as before |
| Leg 1, as it looks now (Baked still rendering) | Straight down: 5941 / 30 / 6041 faint pixels; only 83 to 99 differ by more than 8 of 255 in 0-1 and 2-3 |


## Bake fixes, round 1 (prepared, not baked)

### Emissive materials
No material used by the scene feeds emission into the bake any more.

- **Realtime Emissive** (URP Lit, not "None"): `PolygonClub_Mat_01_A`, `_A_Dim`, `LED_Panel_01`, `LED_Panel_01_Dim`, `Triangles_Wall_01`, `_Dim`, `Wall_12`, `_Glass`, `Disco_Ball_Mat`. URP switches `_EMISSION` off for "None", which removes the on-screen glow. Realtime GI is off, so nothing is baked.
- **None**: `LED_Panel_02`, `03`, `06`, `DanceFloor_Mat_01`, `DanceFloor_Mat_01_Off`, `LED_Panel_03_Frozen`, `06_Frozen`, `LED_Panel_01_Off`, `02_Off`, `02_Backdrop_Off`, `03_Off`, `06_Off`, `PolygonClub_Mat_01_A_Off`, `_NeonOff`, `Triangles_Wall_01_Off`. Unity also upgraded the file format of `LED_Panel_03` and `06` on save.

### Light probes
`BakeProbes` under each copy: 12 groups, 510 probes per copy, identical local positions. The older groups are kept. Probe-lit objects more than 4 m from a probe: 178 / 188 / 74 / 71 (copies 0-3) before, 0 after. None is more than 2 m away. Unity blends probes across groups, so walls do not stop interpolation by themselves.

### Baked fill lights
`BakedFill` under each copy: 29 rectangle area lights, soft shadows, colour (0.55, 0.68, 1.0).

| Area | Lights | Intensity |
|---|---|---|
| Main room, copy 0 and 3 | 6 | 0.504 |
| Main room, copy 1 (60%) | 6 | 0.302 |
| Main room, copy 2 (25%) | 6 | 0.126 |
| Leg 1 / 2 / 3 | 4 / 4 / 3 | 0.381 / 0.509 / 0.482 |
| Office / Storage / Vestibule | 2 / 2 / 1 | 0.443 / 0.310 / 0.357 |
| WC M / WC F | 2 / 2 | 0.247 / 0.258 |
| Coat check / VIP | 1 / 2 | 1.008 / 0.543 |

Everything outside the main-room lights is identical in all four copies.

**The intensities are estimates.** Targets come from the floor brightness lost between the before-bake and after-bake screenshots, but Unity's area-light scaling was not confirmed. They could be up to about 1.8 times too bright or too dim. If so, scale all of them by one factor.

### Settings
- `Club_Lighting`: lightmap padding 2 to 4 (resolution stays 10).
- `PC_RPAsset`: additional-light shadow atlas 2048 to 4096. FPS change at the usual views: -10% to +3%.

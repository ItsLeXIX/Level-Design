# Corridor Plan

Scope: the corridor and its side rooms only. Main rooms are designed separately.
Copies: Loop0_Full (X 0, the **intro**), Loop1_Empty (+200), Loop2_LightsUp (+400), Loop3_Outside (+600). There is no Loop4.
**Lap 1 corridor = Loop1, lap 2 = Loop2, lap 3 = Loop3** (key and exit). Every lap change starts after the NE corner.
Door A of copy N teleports into copy N+1's corridor (door A closed behind the player); door B of copy N+1 reopens door A for the next lap.

## Beat list (intensity 0-1)
| # | Where | Type | Intensity | What happens |
|---|---|---|---|---|
| 1 | Intro main room (copy 0) → strobe → door A | Teach | 0.2 | Dancers vanish at the strobe; lights lead to door A; door shuts behind |
| 2 | Lap 1, legs 1–2 | Rest | 0.2 | Raw corridor, light from the office |
| 3 | Lap 1, office slam | Teach | 0.5 | Doors act on their own |
| 4 | Lap 1, leg 3 → copy 2 main room | Rest | 0.2 | Release, door A reopens |
| 5 | Lap 2, past NE corner | Build | 0.5 | Flicker, CPR-rhythm thumping |
| 6 | Lap 2, collapse | Spike | 0.8 | Blackout, shake, path blocked |
| 7 | Lap 2, WC detour | Spike | 0.7 | Through the broken wall, blood in the sink |
| 8 | Lap 2, leg 3 → copy 3 main room | Rest | 0.3 | Release |
| 9 | Lap 3, past NE corner | Build | 0.4 | Near dark, only the office is lit |
| 10 | Lap 3, office and key | Rest | 0.3 | Calm before the climax, key under a spotlight |
| 11 | Lap 3, key → closing walls → exit | Climax | 1.0 | Shake, heartbeat, lights die, faster walk, walls close |
| 12 | Exit | Rest | 0.0 | Light, fade to white |

## Room graph
- `MainRoom_N` → `Leg1` (door A, teleport to copy N+1) → `Leg2_North` → `Leg2_South` → `Leg3` → `MainRoom_N+1` (door B)
- Lap 2: `Leg2_North` → `Leg2_South` **blocked** after the collapse; `Leg2_North` → `WC_M` → `WC_F` → `Leg2_South`
- Lap 3: `Leg2_South` → `Office` (grants **key**); `Leg3` → `Vestibule` → `Exit` **needs key** (street door)

## Door-A loop mechanism (as built)
- `Teleport_DoorA` (LoopTeleport) sits in leg 1, 1.2 m past door A (local 6.75, 18.7). Loop0: active, to Loop1. Loop1: inactive until door B, to Loop2. Loop2: inactive until door B, to Loop3.
- `DoorA_Open` / `DoorA_Closed` leaves in `Corridor/Doors` of Loop1 and Loop2 (Loop3 still to do). Each lap copy starts with door A **closed**.
- `DoorB_Return` (a CorridorEvent, no separate SwapOnEnter script) sits in the main room 1.2 m past door B (local 3.75, -13.8). It turns on that copy's `DoorA_Open` and `Teleport_DoorA`, and turns off `DoorA_Closed`. Built in Loop1 and Loop2.
- Old-plan teleports `Teleport_Lap1` / `Teleport_Lap2` are deactivated. `Teleport_Strobe` (Loop0 dance floor) no longer teleports: it is now a one-time CorridorEvent that turns off `Crowd` (the dancers), the only main-room difference that matters between Loop0 and Loop1. Loop0's door A is the only way into Loop1. Still different in Loop0: `Drinks_Added`, `FX` (lasers, fog); Loop1 has `Belongings`.
- Camera: the player's `pov` camera is now tagged MainCamera (the scene's old "Main Camera" is Untagged) so CorridorEvent's shake hits the player's view.

## What is built (per lap copy)
- **Loop1 (lap 1, raw corridor):** door A closed behind the player; `Office_DoorOpen` (swings outward into the corridor, 135 degrees, so it is noticeable) / `Office_DoorClosed`; `FXLight_OfficeSpill`; `Event_OfficeSlam` (4 m north of the office door, shake 0.2 s) with `Sound_Slam`; `DoorB_Return`. The door stickers belong to `Office_DoorClosed`, so they appear with the slam.
- **Loop2 (lap 2, the building breaks):** `FXLight_Flicker_1-3` (three different `FlickerLight` patterns), `Sound_CPRThump` (loop), `Event_CPRStart` (z 17.0, just past the NE corner), `Event_Collapse` (z 15.4; blackout 0.3 s over the flicker lights and the 27 corridor-side prefab lights in leg 2; shake 1.5 s at 0.06; `Sound_Rumble`). `Debris_Collapse` is hidden and non-static (prefab crates, boxes, chair, shelf plus gray `Placeholder_BrokenWall_*` cubes, one box collider so the block is guaranteed). `WCM_` / `WCF_` door pairs (the toilet signs belong to the closed leaves). The wall segment x 420-422.5 between WC M and WC F is disabled and framed with static `Placeholder_Hole*` cubes (`Hole_Frame`). The rubbish bin beside the hole was disabled to widen the path. `Blood_Placeholder` (pool on the counter between the bowls) and `Blood_Sink_Smear`, `Blood_Drop_*`, `Blood_Pool_Hole` and `Blood_Trail_*` leading to the hole. More blood in lap 2: 51 quads in WC M and 32 in WC F (splatters from a fixed seed so every build is identical, drag marks from the door to the hole and from the hole to the WC F door, pools, wall splats). The sink bowls are filled with `Blood_Liquid` (transparent dark red discs, `Blood_Bowl_M1/M2`, `Blood_Bowl_F1/F2`). The blood material uses a round splat texture (`Blood_Splat.png`, alpha clip). All blood quads must be rotated (90,0,0): a Unity quad faces up at +90 and is invisible from above at -90. The material is brighter red with a little emission so it reads in the dark. `FXLight_WC` (off until the collapse). Light probes along leg 2 and in both WCs.
- **Loop0 (intro):** `Teleport_Strobe` is a one-time event that turns off `Crowd` and turns on `FXLight_ExitSign` (green point light in front of the exit sign above door A, intensity 24, range 10; it starts inactive).
- **Loop3 (lap 3, the way out):** corridor and side rooms replaced by fresh copies of the clean layout. Office door open for good (swings outward like in lap 1), key on the desk (the money props on the desk are disabled to make a clear spot). `FXLight_OfficeDoor` (point light above the door, intensity 55, range 7.5; the prefab corridor lights are about 5.7, so it is roughly ten times brighter), `FXLight_Key` (narrow spot), `FXLight_Tube_1-4`, `FXLight_Outside` (cold, soft shadows). `Event_KeyPickup` (heartbeat loop, shake 2.5 s at 0.09, walk speed 4.5, key and key light off, street door swaps). `Event_TubeDies_1-4`. Leg-3 closing walls: four visual panels (`Leg3_Panels`, no colliders, non-static) over x 12.5-22.5, `ClosingWalls_Leg3` (inactive until `Event_ClosingWalls` at x 25.9), two invisible static colliders at the final panel positions. Door B closed. `Hook_ExitWall` disabled and both walls between leg 3 and the vestibule disabled (the `Exit_Stub` floor, ceiling and wall already bridge the gap). `StreetDoor_Closed` / `StreetDoor_Open`. `Canvas_Fade` + `WhiteFade` image + `Exit_Fade` trigger in the street doorway. A placeholder `Outside_Floor_Placeholder` so the player does not fall at once. Light probes along legs 2-3 and in the vestibule.

## Real values from the scene (differences from the original numbers)
- Door leaves are 1.0 m wide. Door A opening: local X 5.75-6.75. Door B opening: X 3.25-4.25. Door heights about 1.96 m.
- Wall pieces are 2.5 m wide and +/-0.11 m thick, pivot at the +X (or -Z) end. Leg 3 real clear width is 2.28 m (not 2.5), so the closing walls (0.35 m each side) leave a 1.46 m gap, not 1.8 m.
- Leg 2 is X 27.5-30 (centre 28.75). WC M door Z 13.25-14.25, WC F door Z 8.25-9.25, Storage Z 0.75-1.75, Office door Z -9.25 to -8.25.
- The two double doors of the street wall are at local X -5..-2.5 and -2.5..0; the leaves meet at X -2.5, so the walkable openings are centred at X -3.75 and X -1.25.
- Existing prefab lights (tube lights, signs, neon) in the corridor are untouched. Only the `FXLight_*` lights are mine.

## Test results (real W input, 3 m/s, 4.5 m/s after the key)
Route: dance-floor stairs → strobe (dancers vanish) → door A → lap 1 → door B → door A reopens → lap 2 → door B → lap 3 → key → exit → fade.
| Part | Time |
|---|---|
| Stairs → door A teleport (intro) | 14.1 s |
| Lap 1 (teleport → door A reopens) | 28.4 s |
| Loop1 main room → door A | 11.1 s |
| Lap 2 (teleport → door A reopens) | 32.4 s |
| Loop2 main room → door A | 11.3 s |
| Lap 3 (teleport → outside the street door), key pickup at 18.7 s | 29.2 s |
| **Total from the stairs to the exit** | **about 127 s** |
- No stuck points in any corridor or side room. Fade alpha reached 1.0.
- **Walkway checks:** lap 1 and 3 corridors by walking; lap 2 detour by flood fill with a 0.3 m radius capsule: path 14.8 m, minimum clearance 0.35 m (the hole and the WC M doorway are the tight points), and no straight lane through the debris. Lap 3 leg-3 closing stretch: 0.65 m clearance at the centreline.
- **Reachability (flood fill, key not collected):** 0 reachable cells beyond the street door line. After the key: outside reachable. The key is reachable from leg 2 before the exit. Path: `MainRoom_0` → strobe event → door A → `Leg1` → `Leg2_North` → `Leg2_South` → `Leg3` → door B → `MainRoom_1` → … → lap 3: `Leg2_South` → `Office` (**key**) → `Leg3` → `Vestibule` → `Exit` (**street door, needs key**).
- **Pacing:** 12 beats checked with the level-design rules: no problems (the high beats 6 and 7 are only two in a row, the climax follows a rest, the level opens with a teach beat).

## Notes and open items
- `Teleport_Strobe` on the dance floor is now an event that removes `Crowd`. Still different between Loop0 and Loop1: `Drinks_Added`, the `FX` lasers and fog, `Belongings`.
- Main-room spawn point (5.3, -9.6) is blocked by furniture on the way to the dance-floor stairs. Not changed (main room).
- After leg 3 opens into the vestibule, the vestibule's double doors also lead into Loop3's main room. This is not an exit from the level.
- Old-plan teleports `Teleport_Lap1` / `Teleport_Lap2` stay deactivated; `Hook_Strobe` is an empty marker.
- `Loop3` main-room items from the earlier plan (`Mess`, `ChairCircle`, `Belongings`) are untouched.
- Blood placeholder: verified in play mode (`phase_lap2_blood_*.png`). Edit-mode camera renders of static objects can be stale, so check lighting and placement in play mode.
- The flicker lights in Loop2 were repositioned and extended by hand (`FXLight_Flicker_1-4`, plus two extra copies of `_3`); the scene state is the source of truth, the build script positions above are obsolete.

## Route test with the cinematic start (real W/E input, planned steering)
Mapping: copy 0 = intro (cinematic ends on its dance floor), lap 1 corridor = copy 1, lap 2 = copy 2, lap 3 = copy 3 (key + exit). There is no copy 4. Copy 0's door-A teleport is on; copies 1 and 2 start with door A closed and the teleport off until `DoorB_Return`; copy 3 has door A closed, door B closed, no teleport.

| Step | Result |
|---|---|
| cinematic (45 s + E) | ends on copy 0's dance floor, X 0 |
| deck -> door A (copy 0) | teleport, X 0 -> 200 at 17.6 s, no second teleport |
| lap 1 (copy 1) -> door B | 27.5 s, DoorB_Return fires, door A reopens |
| copy 1 main room -> door A | X 200 -> 400 after 17.4 s |
| lap 2 (copy 2) with the WC detour -> door B | 33.9 s |
| copy 2 main room -> door A | X 400 -> 600 after 17.2 s |

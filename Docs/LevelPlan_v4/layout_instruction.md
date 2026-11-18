# Layout instruction: nightclub greybox v4

## 1. Intent
- **Club** is the hub: big, tall and safe. The player returns to it after every lap.
- **Corridor** is where the game happens. It wraps all four sides of the club with 3 corners, about 82 m and 27 seconds per lap.
- **One direction only.** Door A leads from the club into the corridor, and Door B leads from the corridor's far end back into the club, so the player loops as in P.T.
- **Each corridor leg ends in a door facing the player.** The player stares at that door for the whole walk, and the corner beside it is blind.
- **One window** from the east leg into the club gives a calm view of the hub before the final leg.

## 2. Player metrics (measured from the project)
| Metric | Value | Used for |
|---|---|---|
| Height | 1.8 m | Door openings 2.2 high |
| Width | 0.6 m (radius 0.3) | Doors 1.2 wide, corridor 2.2 clear |
| Step height | 0.3 m | Floors are flat; stage (1.0) and bar (1.1) cannot be climbed |
| Walk speed | 3 m/s, no jump, no sprint | Lap time |

## 3. Build rules
- Unity 6000.6, URP. Build through the open Editor with `unity command eval_file --file <script.cs>`; do not hand-edit scene YAML.
- The eval script cannot contain `using` lines. Fully qualify `UnityEditor.SceneManagement.EditorSceneManager`.
- Create a new empty scene and save it as `Assets/Scenes/Blockout_Club_v4.unity`. Do not touch any other scene.
- Every box is a static `Cube` primitive with its BoxCollider kept. Add no props, door leaves, text or extra lights.
- Materials are URP Lit, smoothness 0, saved in `Assets/Blockout_v4/`: walls grey 0.62, floors 0.38, ceilings 0.5, club blocks 0.75.
- Hierarchy: `Blockout` > `Floors`, `Walls`, `Ceilings`, `Club_Blocks`. Name every box after its space or wall.
- Units are metres, X is east, Z is north, and the floor top is at y = 0.
- All coordinates are wall centrelines. Walls are 0.3 thick, centred on the line, and extended 0.15 past both ends.
- Floor slabs span y -0.2 to 0. Ceiling slabs are 0.2 thick and sit on the wall tops.
- Heights: the club is 6.0 and everything else is 2.8.
- Doors are open gaps 2.2 high with a lintel box from 2.2 to the wall top. Width is 1.2 unless stated.

## 4. Spaces (one floor box and one ceiling box each)
| Space | X range | Z range | Height |
|---|---|---|---|
| Club | 0 to 24 | 0 to 18 | 6.0 |
| Leg 1 (south) | 0 to 26.5 | -2.5 to 0 | 2.8 |
| Leg 2 (east) | 24 to 26.5 | 0 to 18 | 2.8 |
| Leg 3 (north) | -2.5 to 26.5 | 18 to 20.5 | 2.8 |
| Leg 4 (west) | -2.5 to 0 | 6 to 18 | 2.8 |
| Lobby | -6 to 0 | 0 to 5 | 2.8 |
| Storage | 8 to 14 | -7.5 to -2.5 | 2.8 |
| WC | 26.5 to 32.5 | -2.5 to 3.5 | 2.8 |
| Staff room | 26.5 to 31.5 | 8 to 14 | 2.8 |
| Office | 20.5 to 26.5 | 20.5 to 25.5 | 2.8 |
| Dressing room | 8 to 15 | 20.5 to 25.5 | 2.8 |
| Janitor | -6.5 to -2.5 | 9 to 13 | 2.8 |
| Exit | -7.5 to -2.5 | 16 to 22 | 2.8 |

Corners: SE (end of Leg 1), NE (end of Leg 2), NW (end of Leg 3).

## 5. Walls
"Along X at z=..." runs east-west and "along Z at x=..." runs north-south. Door positions are the centre of the gap along the wall.

**Club shell (height 6.0)**
- Along X at z=0, x 0 to 24: Door A at x=1.5.
- Along X at z=18, x 0 to 24: solid.
- Along Z at x=24, z 0 to 18: window gap centred at z=9, 4 wide, open from y 1.0 to y 2.2 (solid below and above).
- Along Z at x=0, z 0 to 18: lobby door at z=2.5, width 2.0; Door B at z=7.5.

**Corridor outer walls (height 2.8)**
- Along X at z=-2.5, x 0 to 26.5: door at x=11 (Storage).
- Along Z at x=0, z -2.5 to 0: solid (dead end at the west of Leg 1).
- Along Z at x=26.5, z -2.5 to 20.5: door at z=-1.25 (WC, faces down Leg 1); door at z=11 (Staff room).
- Along X at z=20.5, x -2.5 to 26.5: door at x=11.5 (Dressing room); door at x=25.25 (Office, faces down Leg 2).
- Along Z at x=-2.5, z 6 to 20.5: door at z=11 (Janitor); door at z=19.25 (Exit, faces down Leg 3).
- Along X at z=6, x -2.5 to 0: solid (dead end at the south of Leg 4).

**Room walls (height 2.8, all solid)**
- Storage: along X at z=-7.5, x 8 to 14; along Z at x=8 and x=14, z -7.5 to -2.5.
- WC: along Z at x=32.5, z -2.5 to 3.5; along X at z=-2.5 and z=3.5, x 26.5 to 32.5.
- Staff room: along Z at x=31.5, z 8 to 14; along X at z=8 and z=14, x 26.5 to 31.5.
- Office: along X at z=25.5, x 20.5 to 26.5; along Z at x=20.5 and x=26.5, z 20.5 to 25.5.
- Dressing room: along X at z=25.5, x 8 to 15; along Z at x=8 and x=15, z 20.5 to 25.5.
- Janitor: along Z at x=-6.5, z 9 to 13; along X at z=9 and z=13, x -6.5 to -2.5.
- Exit: along Z at x=-7.5, z 16 to 22; along X at z=16 and z=22, x -7.5 to -2.5; along Z at x=-2.5, z 20.5 to 22.
- Lobby: along Z at x=-6, z 0 to 5 (street side, closed); along X at z=0 and z=5, x -6 to 0.

## 6. Club blocks (the only masses in the club)
- Stage: x 7 to 17, z 14 to 17.85, height 1.0.
- Bar: x 9 to 19, z 1 to 2.2, height 1.1.

## 7. Lighting and player
- Lighting: flat ambient, grey 0.55, plus one directional light rotated (55, -30, 0) with soft shadows.
- `Player` at (-3, 0.05, 2.5) in the lobby, rotated 90 degrees on Y to face the club door.
  - `CharacterController`: height 1.8, radius 0.3, centre (0, 0.9, 0), step offset 0.3.
  - `PlayerInput`: actions `Assets/InputSystem_Actions.inputactions`, default map `Player`, behaviour Send Messages.
  - `FirstPersonController` (existing script), with `cameraTransform` set to the child camera.
  - Child `Main Camera`: tagged MainCamera, local position (0, 1.6, 0), FOV 70, near clip 0.05, with an AudioListener.

## 8. Design data (write next to this file in `Docs/LevelPlan_v4/`)
Do not build locks or keys in the scene. Every door stays an open gap in the greybox, and this data is for later.

**`room_graph.json`** - start `lobby`, goal `exit`:
| From | To | Direction | Needs |
|---|---|---|---|
| lobby | club | both ways | nothing |
| club | leg1 | one way (Door A) | nothing |
| leg1 | leg2 | both ways | nothing |
| leg2 | leg3 | both ways | nothing |
| leg3 | leg4 | both ways | nothing |
| leg4 | club | one way (Door B) | nothing |
| leg4 | janitor | both ways | nothing |
| leg1 | wc | both ways | `wc_key` |
| leg1 | storage | both ways | `storage_key` |
| leg3 | exit | both ways | `exit_key` |
| leg2 | staff | both ways | reserved (locked for now) |
| leg2 | office | both ways | reserved (locked for now) |
| leg3 | dressing | both ways | reserved (locked for now) |

Grants: `janitor` gives `wc_key`, `wc` gives `storage_key`, `storage` gives `exit_key`.

This forces three laps, because each key opens a door behind where it was found:
1. **Lap 1:** every door is locked except the Janitor at the very end. The player learns the corridor safely.
2. **Lap 2:** the WC door at the end of Leg 1 now opens.
3. **Lap 3:** Storage opens on Leg 1, then the player walks the full corridor to the Exit at the end of Leg 3.

**`beats.json`** - in order, as room, type, intensity:
| Beat | Type | Intensity |
|---|---|---|
| lobby | teach | 0.1 |
| club_first_visit | rest | 0.2 |
| lap1_corridor_all_locked | tension | 0.4 |
| lap1_janitor | tension | 0.5 |
| club_return_1 | rest | 0.25 |
| lap2_leg1_wc_door_ajar | tension | 0.65 |
| lap2_wc | tension | 0.8 |
| lap2_legs_2_to_4 | tension | 0.55 |
| club_return_2 | rest | 0.3 |
| lap3_storage | tension | 0.75 |
| lap3_leg2 | tension | 0.85 |
| lap3_window_vista | rest | 0.45 |
| lap3_leg3_to_exit | climax | 1.0 |

## 9. Checks before calling it done
1. Save the scene and confirm the file exists.
2. Render a top-down orthographic image with the camera at y = 2.0 looking straight down, so the cut plane is below the lintels. Confirm every door gap and the window from section 5 are open and every "solid" wall is closed.
3. Render eye-level images (y = 1.6) from the start of each leg looking down it. In Legs 1, 2 and 3 the door in the end wall must be visible from the start.
4. In Play mode, walk lobby -> club -> Door A -> Legs 1 to 4 -> Door B -> club, entering every side room. Report any spot where the player gets stuck or can leave the building.

## 10. Playtest questions for the designer
- Where were you unsure which way to go?
- Did any leg feel too long or too short at walking speed?
- Did the corridor feel too wide or too narrow at 2.2 m?
- Did the club feel like the main room, or like a pass-through?

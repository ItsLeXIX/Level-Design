# Layout instruction: horror nightclub greybox v5

Changes from v4: bigger club with four floor levels, no window, no lobby, no rooms on the south leg, side rooms moved between the club and the corridor, dressing room and coat check moved inside the club.

## 1. Intent (horror)
- **Club** is the hub: 32 x 22 m, 6 m tall. Bar at the west end, DJ at the east end, about 28 m apart.
- **Corridor** runs around the outside of the whole building: 4 legs, 3 corners, about 126 m and 42 seconds per lap at walking speed.
- **One direction only.** Door A leads from the club into the corridor. Door B leads from the end of the corridor back into the club.
- **South leg (Leg 1) is bare:** 37 m with no doors at all. It is the long quiet walk at the start of every lap.
- **Rooms sit on the inner side of the corridor**, between the corridor and the club. The outer wall is always blank. The loop always turns left, so the inner doors are on the side the player turns toward and cannot be seen until the player is next to them.
- **A door sits just past each blind corner:** the WC 1.5 m after corner 1, the Office 2.5 m after corner 2.
- **The Exit faces the player** in the end wall of the last leg. Every lap the player walks toward it, finds it locked, and has to turn left back into the club.
- **No windows.** The club cannot be seen from the corridor.
- **No lobby.** The player starts inside the club, under the balcony by the coat check. No street entrance is modelled.

## 2. Player metrics (measured from the project)
| Metric | Value | Used for |
|---|---|---|
| Height | 1.8 m | Door openings 2.2 high, 2.8 clear under the balcony |
| Width | 0.6 m (radius 0.3) | Doors 1.2 wide, corridor 2.2 clear |
| Step height | 0.3 m | Every stair step rises 0.2 |
| Walk speed | 3 m/s, no jump, no sprint | Lap time; levels are reached by stairs only |

## 3. Build rules
- Unity 6000.6, URP. Build through the open Editor with `unity command eval_file --file <script.cs>`; do not hand-edit scene YAML.
- The eval script cannot contain `using` lines. Fully qualify `UnityEditor.SceneManagement.EditorSceneManager`.
- Create a new empty scene and save it as `Assets/Scenes/Blockout_Club_v5.unity`. Do not touch any other scene.
- Every box is a static `Cube` primitive with its BoxCollider kept. Add no props, door leaves, text or extra lights.
- Materials are URP Lit, smoothness 0, saved in `Assets/Blockout_v5/`: walls grey 0.62, floors 0.38, ceilings 0.5, blocks (platforms, stairs, bar, DJ booth, rails) 0.75.
- Hierarchy: `Blockout` > `Floors`, `Walls`, `Ceilings`, `Club_Levels`. Name every box after its space, wall or platform.
- Units are metres, X is east, Z is north, and the ground floor top is at y = 0.
- All wall coordinates are centrelines. Walls are 0.3 thick, centred on the line, and extended 0.15 past both ends.
- Floor slabs span y -0.2 to 0. Ceiling slabs are 0.2 thick and sit on the wall tops.
- Heights: the club is 6.0 and everything else is 2.8.
- Doors are open gaps 2.2 high with a lintel box from 2.2 to the wall top. Width is 1.2 unless stated.
- Stairs are stacked boxes. Each step rises 0.2 and is 0.4 deep, and each step box is solid from y = 0 up to its top.

## 4. Spaces (one floor box and one ceiling box each)
| Space | X range | Z range | Height |
|---|---|---|---|
| Club | 0 to 32 | 0 to 22 | 6.0 |
| Leg 1 (south) | 0 to 39.5 | -2.5 to 0 | 2.8 |
| Leg 2 (east) | 37 to 39.5 | 0 to 27 | 2.8 |
| Leg 3 (north) | -2.5 to 39.5 | 27 to 29.5 | 2.8 |
| Leg 4 (west) | -2.5 to 0 | 6 to 27 | 2.8 |
| WC | 32 to 37 | 0 to 7 | 2.8 |
| Storage | 32 to 37 | 9 to 15 | 2.8 |
| Staff room | 32 to 37 | 16 to 22 | 2.8 |
| Office | 32 to 37 | 22 to 27 | 2.8 |
| Utility | 18 to 24 | 22 to 27 | 2.8 |
| Janitor | 2 to 6 | 22 to 27 | 2.8 |
| Exit stub | -2.5 to 0 | 3 to 6 | 2.8 |

Corners: 1 = SE (end of Leg 1), 2 = NE (end of Leg 2), 3 = NW (end of Leg 3). The gaps in the room bands (for example x 6 to 18 on the north side) are sealed empty space with no floor.

The coat check and dressing room are inside the club footprint and are listed in section 6.

## 5. Walls
"Along X at z=..." runs east-west and "along Z at x=..." runs north-south. Door positions are the centre of the gap along the wall.

**Club shell (height 6.0)**
- Along X at z=0, x 0 to 32: Door A at x=1.5.
- Along X at z=22, x 0 to 32: solid.
- Along Z at x=32, z 0 to 22: solid.
- Along Z at x=0, z 0 to 22: Door B at z=7.5.

**Corridor outer walls (height 2.8, all solid)**
- Along X at z=-2.5, x 0 to 39.5.
- Along Z at x=0, z -2.5 to 0 (dead end at the west of Leg 1).
- Along Z at x=39.5, z -2.5 to 29.5.
- Along X at z=29.5, x -2.5 to 39.5.
- Along Z at x=-2.5, z 6 to 29.5.

**Corridor inner walls (height 2.8)**
- Along X at z=0, x 32 to 37: solid (Leg 1 has no doors).
- Along Z at x=37, z 0 to 27: doors at z=1.5 (WC), z=12 (Storage), z=19 (Staff room).
- Along X at z=27, x 0 to 37: doors at x=34.5 (Office), x=21 (Utility), x=4 (Janitor).
- Along Z at x=0, z 22 to 27: solid.
- Along X at z=6, x -2.5 to 0: Exit door at x=-1.25 (end wall of Leg 4, faces the player).

**Room dividers (height 2.8, all solid)**
- East band, along X from x 32 to 37: at z=7, z=9, z=15, z=16, z=22.
- North band, along Z from z 22 to 27: at x=32, x=24, x=18, x=6, x=2.
- Exit stub: along Z at x=-2.5, z 3 to 6; along X at z=3, x -2.5 to 0.

## 6. Club levels (group `Club_Levels`)
The club has four floor levels: 0 (dance floor), +0.6 (bar terrace), +1.0 (stage), +3.0 (balcony).

**Rooms inside the club (walls height 2.8, the balcony slab is their ceiling)**
- Coat check: x 0 to 5, z 18 to 22. Wall along X at z=18, x 0 to 5, solid. Wall along Z at x=5, z 18 to 22, with an opening at z=20, width 2.0.
- Dressing room: x 26 to 32, z 18 to 22. Wall along X at z=18, x 26 to 32, solid. Wall along Z at x=26, z 18 to 22, with a door at z=20.

**Balcony (+3.0)**
- Slab: x 0 to 32, z 18 to 22, y 2.8 to 3.0. It covers both rooms and the open space between them.
- Rail: 0.1 thick on the line z=18, y 3.0 to 4.0, from x 0 to 9.4 and from x 11 to 32. The gap is where the stairs arrive.
- Stair landing: x 9.4 to 11, z 16.4 to 18, solid from y 0 to 3.0.
- Stairs: 14 steps, z 16.4 to 18, rising westward. Step i (1 to 14) spans x from 16.6 - 0.4 i to 16.6 - 0.4 (i - 1), with its top at 0.2 i. Step 14 ends at x=11 with its top at 2.8.

**Stage (+1.0), east end**
- Platform: x 25 to 32, z 3 to 15, y 0 to 1.0.
- DJ booth: x 29.5 to 31, z 7 to 11, y 1.0 to 2.1.
- Stairs: 4 steps, z 8 to 10, rising eastward. Step i (1 to 4) spans x from 23.4 + 0.4 (i - 1) to 23.4 + 0.4 i, with its top at 0.2 i.

**Bar terrace (+0.6), west end**
- Platform: x 0 to 8, z 9.5 to 16.5, y 0 to 0.6.
- Bar counter: x 1.5 to 2.7, z 10.5 to 15.5, y 0.6 to 1.7.
- Stairs: 2 steps, z 12 to 14, rising westward. Step i (1 to 2) spans x from 8.8 - 0.4 i to 8.8 - 0.4 (i - 1), with its top at 0.2 i.

## 7. Lighting and player
- Lighting: flat ambient, grey 0.55, plus one directional light rotated (55, -30, 0) with soft shadows. This is for reading the greybox; horror lighting comes later.
- `Player` at (7, 0.05, 20), under the balcony beside the coat check, rotated 150 degrees on Y to face into the open hall (120 would face the stair landing).
  - `CharacterController`: height 1.8, radius 0.3, centre (0, 0.9, 0), step offset 0.3.
  - `PlayerInput`: actions `Assets/InputSystem_Actions.inputactions`, default map `Player`, behaviour Send Messages.
  - `FirstPersonController` (existing script), with `cameraTransform` set to the child camera.
  - Child `Main Camera`: tagged MainCamera, local position (0, 1.6, 0), FOV 70, near clip 0.05, with an AudioListener.

## 8. Design data
`room_graph.json` and `beats.json` are in this folder. Do not build locks or keys in the scene: every door stays an open gap in the greybox.

Three laps, each key opening a door the player has already walked past:
1. **Lap 1:** every corridor door is locked except the Janitor, the last door on Leg 3. It gives the WC key.
2. **Lap 2:** the WC, the first door after corner 1, opens. It gives the dressing room key. Back in the club, the dressing room gives the exit key.
3. **Lap 3:** the bare south leg is the quiet before the end, then the full walk to the Exit at the end of Leg 4.

Storage, Staff room, Office and Utility are locked and reserved for later beats.

## 9. Checks before calling it done
1. Save the scene and confirm the file exists.
2. Flood-fill the ground floor with the player capsule (radius 0.3, height 1.8) from the start point. Every space in section 4, the coat check and the dressing room must be reachable, and the fill must not escape the building.
3. Confirm there is no opening anywhere in the Leg 1 walls except Door A, and no window in the club walls.
4. In Play mode, climb all three stairs (terrace, stage, balcony) and walk the balcony end to end.
5. In Play mode, walk club -> Door A -> Legs 1 to 4 -> Door B -> club, entering every side room. Report any spot where the player gets stuck or can leave the building.

## 10. Playtest questions for the designer
- Is 42 seconds per lap too long, or right for the dread you want?
- Does the bare south leg feel tense or just empty?
- Did the doors just past corners 1 and 2 catch you off guard?
- Does the club read as the main room now, and is the bar far enough from the DJ?
- Do the terrace, stage and balcony give enough height change, or does the dance floor still feel flat?

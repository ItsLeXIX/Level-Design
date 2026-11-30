# Opening cinematic (copy 0)

One Timeline (`Assets/Cinematics/OpeningCinematic.playable`, 45 s, plus the wait at "Press E") driven by `CinematicController` on `player_clubgoer`.

| Time (s) | Beat |
|---|---|
| 0-3 | black, WarningText |
| 3-4 | fade in, seated at the bar (Stool_Bar, eye 1.21 m) |
| 4-12 | look around: bar, bartender card, back shelves, crowd over the shoulder |
| 12-15 | right hand rises with 2 pills, camera tilts down; **signal ShowPressE at 15.0** (Timeline pauses) |
| after E | hand to mouth (pills hidden 15.8), left hand lifts Glass (swap 16.7 / 19.7), head back -35 deg, glass back, hands out at 20 |
| 20-22 | stand (1.21 -> 1.61 m), turn |
| 22-30 | walk 10.5 m (about 1.3 m/s) via the west stairs to the deck |
| 30-38 | sway +-5 cm, +-3 deg roll, 2 s rhythm, turn to face door A |
| 38.2-41.5 | 9 full-screen white flashes (`WhiteFlash` image, Activation track `Act_WhiteFlash`; 0.08 s on, 0.4 s between starts, max 3 in any second). `FXLight_Strobe_1/2` stay in the scene, disabled and unused |
| 42 | cut to black; Crowd off, FXLight_ExitSign on; **signal EndCinematic at 42.5** (player moves to PlayerStart_Copy0) |
| 42.8-44.8 | fade in; player controls |

Handoff: PlayerStart_Copy0 is at Loop0 local (-2.85, 1.01, 1.85), yaw 30.18 (towards door A). The last camera pose equals the player's `pov` pose (-2.775, 2.61, 1.98), pitch 0, roll 0, so there is no snap. The player stays in copy 0; door A's existing teleport leads on to copy 1's corridor (lap 1).

Notes
- `Teleport_Strobe` is disabled (not deleted). Its job (dancers off, exit sign light) is now done by two Activation tracks at the black cut.
- Avatar meshes under `player_clubgoer` are disabled (21 children), only `pov` remains.
- `Interact` action: the Hold interaction was removed. Binding is `<Keyboard>/e` (and gamepad north).
- Animation clips use "Remove Start Offset" off, otherwise Timeline moves the whole camera path.
- Old Main Camera (X -30, overview) had a second AudioListener, now disabled.
- TextMeshPro essentials were imported (`Assets/TextMesh Pro`) for the on-screen text.

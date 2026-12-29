## Entwicklungsstatus

- Neue Grundlagen für lokale Saves, Achievement-Fortschritt, plattformneutrale Multiplayer-Verträge und datengetriebene Rezepte: [Implementierungsstand](Docs/IMPLEMENTATION-STATUS.md).
- Diese Grundlagen ersetzen noch keine Steam-Lobby-/Netcode-/Cloud-Anbindung und sind noch nicht als vollständiger Release getestet.

# Build a Ai

**Build a Ai** is a first-person island-building and AI-factory game prototype made with Unity 6.

Repository: https://github.com/RankWalnut1077/Build-a-ai

## Current playable prototype

The project currently contains an early playable vertical slice, not a finished Steam release:

- Runtime-generated island mesh, ocean, warm directional lighting and resource scenery.
- First-person WASD movement, mouse look and jumping.
- Harvestable trees and rocks with timed respawns.
- Basic resource inventory (wood, stone, iron and copper).
- Build a workbench, starter house, server racks, water tank and rain collector.
- Basic server count, money and water-use simulation.
- Toggleable closed-loop cooling.
- Bounded terrain sculpting after crafting the Terraform tool.
- Local JSON save with periodic save, quit save, player position and terrain heights.

The current visuals use procedural primitive meshes as temporary development art. They are not final custom models, animation or production-quality environment assets.

## Requirements

- Unity Hub
- Unity 6.0 (project version 6000.0.38f1) or a compatible later Unity 6 release
- Windows or Linux editor installation
- Universal Render Pipeline package (declared in Packages/manifest.json)

## Open the project

1. Clone this repository.
2. In Unity Hub choose **Add > Add project from disk**.
3. Select the nested `Build-a-ai/` folder (not the repository root).
4. Open it with Unity 6 and allow package import to finish.
5. Press Play. The bootstrap creates the prototype menu and starting world at runtime.

## Controls
See [Docs/CONTROLS-AND-COLLISIONS.md](Docs/CONTROLS-AND-COLLISIONS.md) for the full keyboard layout and the required hitbox/collider rules. Some listed bindings are planned and are not implemented yet.


- WASD: move
- Mouse: look around
- Space: jump
- E: gather a resource when aiming at a tree or rock; collect water when aiming at the ocean
- B: build the workbench, then build server racks
- H: build the starter house
- T: build a water tank
- P: build a rain collector (prototype currently grants a one-time water refill)
- C: buy/toggle the closed-loop cooling upgrade
- F: craft the Terraform tool once the requirements are met
- Terraform: hold left mouse while aiming at terrain; R changes mode; - / + changes radius
- F5: save
- Escape: release mouse / save

## Project layout

- `Build-a-ai/Assets/_Game/Scripts/Player`: first-person controller
- `Build-a-ai/Assets/_Game/Scripts/World`: bootstrap, resources and gameplay loop
- `Build-a-ai/Assets/_Game/Scripts/Terraform`: terrain sculpting
- `Build-a-ai/Assets/_Game/Scenes`: Unity scenes
- `Build-a-ai/Packages`: Unity package manifest
- `Docs/`: balancing, changelog and Steam release checklist

## Known limitations / not implemented yet

- Steamworks, achievements, Steam Cloud and Steam invitations are not integrated.
- Multiplayer and voice chat are not implemented.
- The current save is a local single-slot prototype save; built structures and full world state are not yet reconstructed on load.
- Water/rain, power distribution, AI training, advertising and full economy are not yet complete simulation systems.
- Tutorial, world selection, three save slots, map markers, swimming, climbing, advanced biomes, weather, audio and final art are not yet implemented.
- Windows/Linux player builds have not been generated or tested.

Do not advertise or upload this prototype as a finished Steam game. See [Docs/STEAM-RELEASE.md](Docs/STEAM-RELEASE.md) for the remaining release gates.

## Windows build for friends

See [Docs/WINDOWS-DOWNLOAD.md](Docs/WINDOWS-DOWNLOAD.md) for the automated Windows build, download, ZIP packaging and startup instructions. The GitHub Actions workflow requires the repository owner's Unity license secret `UNITY_LICENSE`; no build binary exists until the workflow completes successfully.

## Manual setup and SteamPipe upload

See [Docs/MANUAL-SETUP-AND-STEAMPIPE.md](Docs/MANUAL-SETUP-AND-STEAMPIPE.md) for the manual Unity installation, GitHub secrets, Windows/Linux test artifacts, Steamworks setup and SteamPipe upload steps. SteamPipe VDF templates with placeholders are in `Steam/Config/`.

## Windows + Linux builds, Steam and crossplay
## Complete Windows/Linux/Steam release checklist

See [Docs/WINDOWS-LINUX-STEAM-CHECKLIST.md](Docs/WINDOWS-LINUX-STEAM-CHECKLIST.md) for the full release acceptance checklist. In Unity, run **Build a Ai > Validate Project** before building; the validator checks the required scene, product name and basic desktop settings. It does not replace platform or Steam QA.


See [Docs/WINDOWS-LINUX-STEAM.md](Docs/WINDOWS-LINUX-STEAM.md) for the combined GitHub Actions workflow, Unity license setup, Steam release requirements, and the remaining Windows/Linux crossplay implementation. **Crossplay and Steamworks are not implemented yet.**

## Local Windows/Linux build

The Unity Editor build menu is available after the project compiles:

1. Open the nested `Build-a-ai/` folder in Unity Hub with Unity 6.
2. Wait until the editor finishes importing packages and compiling scripts.
3. In Unity, select **Build a Ai > Build Windows + Linux**.
4. The outputs are written to `Builds/Steam/Windows/` and `Builds/Steam/Linux/`.
5. Test each build on its target operating system before any release.

The menu script is `Build-a-ai/Assets/Editor/BuildAAiBuildPipeline.cs`. It builds the currently configured prototype scene; it does not certify the game as release-ready or upload it to Steam.

## Release status

A successful Unity build is not the same as a finished commercial game. The current repository is still a prototype. Steamworks integration, multiplayer, final art/audio, complete gameplay systems, automated tests, and Windows/Linux runtime verification remain release blockers. Steam publishing also requires the owner's Steamworks partner account, app configuration, store assets, and SteamPipe credentials; those cannot be created or supplied by this repository.

## Development

Use small commits with clear messages. Do not commit Unity's generated `Library/`, `Temp/`, `Logs/` or local build output.

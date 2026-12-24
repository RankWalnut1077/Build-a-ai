# Build a Ai

**Build a Ai** is a 3D automation, exploration and AI-factory tycoon in development with Unity 6 and URP.

Repository: https://github.com/RankWalnut1077/Build-a-ai

## Current development status

This repository is being built in small, testable milestones. The first milestone establishes the Unity project structure and a playable procedural-world foundation. It is **not yet a finished game or a Steam-ready release**. Multiplayer, save compatibility, Steamworks, content, audio, art polish and release validation will be added and tested in later milestones.

## Requirements

- Unity Hub
- Unity 6 (6000.0 LTS) with the Universal Render Pipeline package
- Windows or Linux editor installation

## Open the project

1. Clone this repository.
2. In Unity Hub choose **Add > Add project from disk**.
3. Select the nested `Build-a-ai/` folder (not the repository root).
4. Open it with Unity 6.
5. If Unity asks to import or resolve packages, allow it to finish.
6. Open the project and press Play. The initial prototype creates its starting scene at runtime.

## Controls (initial prototype)

- WASD: move
- Mouse: look around
- Space: jump
- Escape: release / recapture the mouse cursor

## Project layout

- `Build-a-ai/Assets/_Game/Scripts`: game code
- `Build-a-ai/Assets/_Game/Scenes`: Unity scenes (added in a later milestone)
- `Build-a-ai/Assets/_Game/Materials`: visual materials
- `Docs/`: balancing and release documentation

## Build status

Windows and Linux builds are not configured or validated yet. Once the game loop and scenes are stable, follow [Docs/STEAM-RELEASE.md](Docs/STEAM-RELEASE.md) to prepare platform builds and Steamworks integration.

## Development

Use small commits with clear messages. Do not commit Unity's generated `Library/`, `Temp/`, `Logs/` or local build output.

# Keyboard Controls and Hitbox / Collision Requirements

This document defines the intended keyboard layout and collision rules for the game. The key bindings below preserve the controls already listed for the current prototype and add a proposed, consistent layout for future systems. New bindings are proposals until implemented in Unity.

## Keyboard and mouse controls

| Key / input | Action | Status |
| --- | --- | --- |
| W / A / S / D | Move forward / left / backward / right | In current prototype |
| Mouse movement | Look around | In current prototype |
| Space | Jump | In current prototype |
| E | Interact with or collect the targeted resource; collect water when targeting the ocean | In current prototype |
| B | Build menu / workbench and server-rack building flow | In current prototype; menu can be expanded |
| H | Place starter house | In current prototype |
| T | Place water tank | In current prototype |
| P | Place rain collector | In current prototype |
| C | Purchase or toggle closed-loop cooling | In current prototype |
| F | Craft the Terraform tool when requirements are met | In current prototype |
| Left mouse button | Use Terraform tool on targeted terrain | In current prototype |
| R | Change Terraform mode | In current prototype |
| - / + | Decrease / increase Terraform radius | In current prototype |
| F5 | Save the game | In current prototype |
| Esc | Release the mouse / open pause menu; save behavior should be clearly communicated | Current prototype currently releases mouse and saves |
| I | Open / close inventory | Proposed |
| Tab | Open / close tablet for research, objectives, map and management | Proposed |
| M | Open / close map | Proposed |
| Q | Open / close quick-build wheel or build category selector | Proposed |
| X | Toggle object inspection / information panel for the targeted object | Proposed |
| G | Toggle grid or placement snap while building | Proposed |
| R (while building) | Rotate the selected building piece | Proposed; Terraform mode uses R when Terraform tool is active |
| Mouse wheel (while building) | Rotate or cycle placement variant | Proposed |
| Left mouse button (while building) | Place selected building | Proposed |
| Right mouse button (while building) | Cancel placement / remove preview | Proposed |
| Shift | Walk/run modifier; final behavior and speed should be configurable | Proposed |
| Ctrl | Toggle crouch only if a crouch mechanic is added | Proposed |
| 1–5 | Select quickbar slots | Proposed |
| F1 | Show control help | Proposed |

## Input rules
- Show contextual interaction prompts on screen, such as "E – Sammeln" or "E – Öffnen".
- A key should do only one action in a given gameplay context. Contextual conflicts (for example R for Terraform mode and building rotation) must be resolved by checking the active tool or mode.
- All key bindings should be remappable in Settings, with a restore-defaults button.
- Support keyboard and mouse first; controller support can be added later.
- Do not require a key to be held for long actions unless the UI clearly shows progress and allows cancellation.

## Hitboxes and collision requirements

Every physical gameplay object must have an appropriate collider / hitbox. A visible mesh alone is not enough to make an object solid or interactable.

### Player and world
- Player: a CharacterController or equivalent capsule collider for movement and collision; camera must not create physical collisions.
- Terrain: collision mesh or terrain collider matching the walkable surface; prevent walking through hills and falling through the island.
- Buildings and foundations: solid colliders for walls, floors, roofs, doors, stairs, fences and other parts that should block movement.
- Rocks and trees: solid collision where appropriate, plus a separate interaction target so the player can gather them with E.
- Water: use a trigger volume or dedicated water query for swimming / water detection; do not make the entire ocean a solid wall.
- Invisible boundaries: use clear, intentional boundary colliders at the edge of the playable world.
- Small decorative objects: only add physical colliders when they affect gameplay; avoid cluttering the physics scene with unnecessary tiny colliders.

### Animals
- Each animal needs a main body collider for physical interaction and a separate interaction target for selecting / inspecting it.
- Animals must collide with fences, gates, buildings, terrain and other animals in a stable way.
- Use trigger zones for feeding areas, shelters, water troughs and habitat boundaries where appropriate.
- Avoid oversized or offset colliders that make it look like the player is hitting empty air.
- Animal navigation must respect the same solid obstacles as the player.

### Machines and resources
- Machines, storage, tanks, pumps, generators, cables where physically represented, resource nodes and buildable equipment need suitable colliders.
- Use solid colliders for objects that should block the player; use trigger colliders for interaction ranges, collection zones and machine service areas.
- Interaction should target the intended object reliably, even when its model contains multiple child meshes.
- Collection and machine interaction zones should not accidentally block walking.

### Technical quality rules
- Prefer simple primitive colliders (box, capsule, sphere) for performance; use mesh colliders only when necessary.
- Static environment colliders should be static. Moving objects should use appropriate non-static physics components.
- Do not put non-convex mesh colliders on moving rigidbodies.
- Keep colliders aligned to visible geometry and test them from the player's point of view.
- Use layers and collision matrices to prevent unwanted collisions (for example, particles and UI must not collide with the player).
- Use gizmos in the Unity Editor to visualize and debug colliders.
- Test stairs, doorways, narrow gaps, slopes, fences, animal pens, machine access and building placement for snagging or clipping.
- Building placement should check overlap before confirming placement and show a clear invalid-placement preview when blocked.
- Every interactable object should have a clearly defined interaction range and target point.

## Acceptance checklist
- The player cannot walk through solid terrain, buildings, rocks, trees, fences or machines.
- The player can pass through intended trigger zones without getting stuck.
- The player can interact with a targeted object without needing to aim at a tiny invisible point.
- Animals stay within intended habitats and do not pass through fences or buildings.
- Building placement cannot create overlapping solid structures.
- Colliders are visible in debug mode and do not produce obvious invisible walls.
- Keyboard prompts match the actual active bindings.

## Implementation status
This is a control and physics specification. The existing prototype has only the controls explicitly marked "In current prototype". Proposed bindings and the full hitbox/collider acceptance checklist still need implementation and testing in Unity. Do not treat this document as proof that every object already has a collider.

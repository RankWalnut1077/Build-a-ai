# Animals, Resources and Interface Plan

## Design goals
Animals are part of the island's ecosystem and production chain, not just decoration. The system should be peaceful and optional: no animal is required to survive, and players should not be punished for exploring or building at their own pace.

## Initial animal roster

| Animal | Main output | Example uses |
| --- | --- | --- |
| Sheep | Wool | Textile machine, insulation, selected cable coverings |
| Cows | Milk; organic by-products | Processing recipes; compost/fertilizer |
| Chickens | Eggs | Food-processing and research recipes |
| Deer | No production by default | Ambient wildlife in forests and meadows |
| Rabbits | Ambient wildlife by default | Makes meadows and forest edges feel alive |

Animal outputs must be balanced as renewable resources. Wool should be obtained through a safe, non-harmful shearing interaction or an automated wool-collection station. Animals should not be treated as disposable machines.

## Animal care and behavior
- Animals need suitable space, food, water, shelter, and calm surroundings.
- Use simple, readable needs/status indicators rather than punishing survival meters.
- Sheep can graze and regrow wool over time.
- Cows and chickens have their own production cooldowns and care requirements.
- Animals can wander within safe habitat boundaries, idle, graze, rest, and react to nearby players.
- Optional breeding should require appropriate care and space; avoid uncontrolled population growth.
- Wildlife should roam naturally and should not become a mandatory resource bottleneck.
- Add clear animal info panels: type, condition, needs, output readiness, and assigned habitat.
- Add fences, gates, feeders, water troughs, shelters, and an animal-care station as buildable objects.
- Later automation can include a wool collection station and storage/transport links.

## Production examples
- Sheep wool -> wool storage -> textile machine -> insulation or textile components.
- Cow milk -> milk storage -> processing machine -> selected research/production recipes.
- Organic by-products -> compost unit -> fertilizer -> crops or landscaping.
- Chicken eggs -> food-processing or research recipes.

Recipes and yields are proposals and must be play-tested and balanced before being treated as final.

## Interface improvements
- Keep the UI clean, readable, and restrained; do not use the overly futuristic holographic look.
- Organize the HUD into clear groups: inventory, build menu, machine status, power, water, and objectives.
- Use consistent icons, short labels, readable text sizes, tooltips, and clear interaction prompts.
- Show machine input/output, current production state, and missing requirements in one compact panel.
- Show animal care and resource readiness in a dedicated animal panel.
- Use subtle cyan/blue accents for technology and restrained orange for warnings.
- Make panels scale for common desktop resolutions and avoid covering the center of the screen.

## Implementation stages
1. Define animal data, resource types, and production recipes.
2. Add placeholder animal prefabs and basic wandering/grazing/resting behavior.
3. Add habitats, feeding, water, and animal status UI.
4. Add wool/milk/egg collection and inventory integration.
5. Connect animal products to machines and crafting recipes.
6. Improve HUD and build/machine panels, then test readability and performance.

## Current implementation status
This file is a design and implementation plan. It does not claim that animal models, animations, animal AI, resource collection, recipes, or the redesigned interface are already implemented in the Unity build.

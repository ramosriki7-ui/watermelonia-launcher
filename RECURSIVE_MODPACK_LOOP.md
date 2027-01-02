# Watermelonia Modded — Recursive Modpack & 3D Modeling Loop

## Core Gameplay Loop (Starter Base → Industrial Empire → Space)
1. **Arrive & Claim the Tower (`(0, 120, 0)`):** Discover balanced **Lootr** instanced loot chests tucked across the Hangar, Diesel Hub, ATC Towers, Shooting Range, Auto-Farm, and North Bridge (every player gets their own private loot — never empty!).
2. **Restore the Factory:** Bring the **Central Courtyard** online (Diesel Refinery, Biodiesel Lab, Auto-Farm, Rind Smelter & Workshop) and power the **Create Electric Motors** on the Tower & West Runway Car Elevators.
3. **Commission Vehicles from MelonOps (`(18.5, 121.0, 32.5)`):** Mine/earn **Diamonds**, visit MelonOps's SE Hangar Workbench, and order tiered, Create-glued, CBC-armed, anti-harvest protected builds (**T1 Muscle/Sports Cars `36–48◆` · T2 Planes/Jets `72–96◆` · T3 Cannon Balloons/Dreadnoughts `128–144◆` · T4 Northstar Sci-Fi Spacecraft `216–288◆`**).
4. **Expand Outward:** Drive cars off the West Car Lift highway into the growing **3× Base-Diameter Snowy Alpine City** (supervised by the `City Continuity Steward`), then launch rockets to **Northstar** planets (`moon`, `mars`, `venus`, `mercury`).

## Recursive Improvement Cycle (Run Per Iteration)
Each cycle advances **both** the playable base loop AND the custom `watermelonia-*` mod library:

1. **Audit & Pick Target:** Choose 1 core mod (`watermelonia-machines`, `watermelonia-defense`, `watermelonia-industry`, `watermelonia-aviation`, `watermelonia-arsenal`, `watermelonia-agriculture`, `watermelonia-citadel`, `watermelonia-frontier`, `watermelonia-logistics`, `watermelonia-armory`).
2. **Parallel 3D Model Designer Swarm (3 Designers):**
   - Each designer inspects the target mod's existing `assets/*/models/` and proposes **authentic, crisp multi-element 3D Minecraft block/item JSON models** (beveled trims, recessed glass cores, piping flanges, gauges, indicator lamps — NO flat boring cubes!) + **1–2 new tiered items/blocks** fitting `T1 Rind → T2 Melon Alloy → T3 Seed-Forged → T4 Sovereign`.
   - Every texture reference MUST point to a real existing texture inside the mod or vanilla/installed mods (zero purple/black missing textures!).
3. **Judge Panel Review (Readability, Silhouette, Cohesion, Validity):**
   - Scores every candidate model 1–10 on:
     - **3D Silhouette & Depth** (multi-element geometry, overhangs, insets)
     - **Alpine-Watermelonia Palette Cohesion** (deepslate, brushed steel, copper/brass, emerald, watermelon crimson)
     - **Gameplay Clarity** (reads immediately in inventory & in-world)
     - **Technical Validity** (valid JSON, valid UV ranges `0..16`, real texture IDs, zero z-fighting)
4. **Integrate Winning Models → Build → Verify:**
   - Apply winning JSON models & textures into `custom-mod/<mod>/`, compile cleanly with Gradle on `gameserver`, verify in-game / `latest.log`, bump pack version, and rebuild `.mrpack`.

## Suggested Standing Cadence
- **On demand / `/goal`:** Run full 1-mod 3D upgrade cycles back-to-back.
- **Weekly / `/schedule`:** Automated base polish, Lootr balance review, and `City Continuity Steward` seam check.

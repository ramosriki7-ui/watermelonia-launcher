# Watermelonia Vic's Point Blank Custom Gun Pack

Content pack metadata and balanced weapon definitions for **Vic's Point Blank (NeoForge 1.21.1 — `pointblank-neoforge-1.21-2.2.0.jar`)**.

## Included Weapons
- `seed_spitter_smg` — High-RPM SMG (900 RPM, 36-round mag, 5.5 dmg, 9mm)
- `melon_cannon` — Heavy explosive launcher (55 RPM, 4-round drum, 28 dmg, 40mm)
- `obsidian_rail` — Precision rail rifle (35 RPM, 5-round mag, 38 dmg, .50 BMG)

## Attaching Final Blockbench Models
Use the concept sheet at `../../assets/mod/weapons_concept.png` as your reference in Blockbench (GeckoLib Animated Model plugin):

1. Export geometry to `assets/watermelonia/geo/item/<weapon_name>.geo.json`
2. Export animations to `assets/watermelonia/animations/item/<weapon_name>.animation.json`
3. Export textures to `assets/watermelonia/textures/item/<weapon_name>.png`

## Deployment
Zip this folder (with `extrapack.json` at the root of the zip) and place it in:
`<server_or_client>/pointblank/watermelonia-pointblank-pack.zip`

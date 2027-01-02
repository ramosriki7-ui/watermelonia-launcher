// Watermelonia Modded v4.0 (NeoForge 1.21.1) — Master Cross-Mod Progression Overhaul
// Unifies all 4 Stages across Watermelonia Suite (10 modules), Create 6.0, Create: Diesel Generators,
// Create Aeronautics, Create: Better Motors, Create Big Cannons, ShieldGrid, Mekanism, Powah!, AE2 & Northstar.
// Every item and recipe is strictly guarded with Item.exists(...) for 0 errors and 0 warnings on reload.

ServerEvents.recipes(event => {
  const has = (id) => Item.exists(id);

  const shaped = (out, count, pattern, key, rid) => {
    if (!has(out)) return;
    for (const v of Object.values(key)) {
      if (!v.startsWith('#') && !has(v)) return;
    }
    const result = count > 1 ? Item.of(out, count) : out;
    event.shaped(result, pattern, key).id(`watermelonia:v4/${rid}`);
  };

  const shapeless = (out, count, ingredients, rid) => {
    if (!has(out)) return;
    for (const ing of ingredients) {
      if (!ing.startsWith('#') && !has(ing)) return;
    }
    const result = count > 1 ? Item.of(out, count) : out;
    event.shapeless(result, ingredients).id(`watermelonia:v4/${rid}`);
  };

  // Core Watermelonia Suite IDs
  const melonEss = 'watermelonia_agriculture:melon_essence';
  const rindPlate = 'watermelonia_machines:rind_plate';
  const melonAlloy = 'watermelonia_machines:melon_alloy_ingot';
  const juiceCell = 'watermelonia_machines:juice_cell';
  const seedCircuit = 'watermelonia_machines:seed_circuit';
  const defPlate = 'watermelonia_defense:defense_armor_plate';
  const ethanol = 'watermelonia_logistics:refined_melon_ethanol';
  const octane = 'watermelonia_logistics:astral_juice_octane';
  const aeroFuel = 'watermelonia_aviation:aero_fuel_canister';
  const cryoJuice = 'watermelonia_industry:liquid_cryo_juice';
  const t3 = 'watermelonia_machines:tier_seed_forged_upgrade';

  // ---------------------------------------------------------------------------
  // 0. Watermelonia Quest Codex — Starter Shapeless Craft (1 Book + 1 Melon Slice)
  //    Note: watermelonia_field_guide uses 1 Book + 1 Melon Seeds in 04 so zero recipe collision!
  // ---------------------------------------------------------------------------
  shapeless('watermelonia:quest_codex', 1, ['minecraft:book', 'minecraft:melon_slice'], 'quest_codex');

  // ---------------------------------------------------------------------------
  // 1. Create 6.0 Kinetic Bio-Processing (Milling, Crushing, Compacting, Mixing)
  //    Rewards moving from hand-juicing (melon_juicer) & bench crafts to kinetic belts!
  // ---------------------------------------------------------------------------
  if (has('create:millstone') && has(melonEss)) {
    event.custom({
      type: 'create:milling',
      ingredients: [
        { item: 'minecraft:melon' }
      ],
      processing_time: 120,
      results: [
        { id: melonEss, count: 5 },
        { id: 'minecraft:melon_seeds', count: 2, chance: 0.5 }
      ]
    }).id('watermelonia:v4/mill_melon_essence');
  }

  if (has('create:crushing_wheel') && has(melonEss)) {
    event.custom({
      type: 'create:crushing',
      ingredients: [
        { item: 'minecraft:melon' }
      ],
      processing_time: 100,
      results: [
        { id: melonEss, count: 6 },
        { id: 'minecraft:melon_seeds', count: 2, chance: 0.75 }
      ]
    }).id('watermelonia:v4/crush_melon_essence');
  }

  if (has('create:mechanical_press') && has(rindPlate)) {
    // +50% kinetic plate yield over bench crafting (1 iron + 1 melon slice -> 3 rind plates)
    event.custom({
      type: 'create:compacting',
      ingredients: [
        { tag: 'c:ingots/iron' },
        { item: 'minecraft:melon_slice' }
      ],
      results: [
        { id: rindPlate, count: 3 }
      ]
    }).id('watermelonia:v4/compact_rind_plate_bonus');
  }

  if (has('create:mechanical_press') && has(defPlate) && has(rindPlate) && has(melonAlloy)) {
    // Heated compacting bonus for T2/T3 blast armor plating (+50% alloy efficiency)
    event.custom({
      type: 'create:compacting',
      heat_requirement: 'heated',
      ingredients: [
        { item: rindPlate },
        { item: melonAlloy },
        { item: 'minecraft:obsidian' }
      ],
      results: [
        { id: defPlate, count: 3 }
      ]
    }).id('watermelonia:v4/compact_defense_plate_bonus');
  }

  if (has('create:mechanical_mixer') && has(cryoJuice) && has(juiceCell) && has(melonEss)) {
    // Scales cryo-coolant fabrication for 24,000 FE/t Cryo-Boosted Sovereign Reactors
    event.custom({
      type: 'create:mixing',
      ingredients: [
        { item: 'minecraft:blue_ice' },
        { item: juiceCell },
        { item: melonEss }
      ],
      results: [
        { id: cryoJuice, count: 3 }
      ]
    }).id('watermelonia:v4/mix_liquid_cryo_juice_bonus');
  }

  if (has('create:mechanical_mixer') && has('aeronautics:levitite') && has(melonEss) && has(juiceCell)) {
    // Synthesize Create Aeronautics buoyancy crystals from Melon Essence + Amethyst
    event.custom({
      type: 'create:mixing',
      heat_requirement: 'heated',
      ingredients: [
        { item: melonEss },
        { item: melonEss },
        { item: 'minecraft:amethyst_shard' },
        { item: juiceCell }
      ],
      results: [
        { id: 'aeronautics:levitite', count: 4 }
      ]
    }).id('watermelonia:v4/mix_aero_levitite');
  }

  // Heated Mixing +33%..+50% yield bonus for automated Auto-Harvester Ore-Melon farms
  if (has('create:mechanical_mixer')) {
    var oreMixBonuses = [
      { ess: 'watermelonia_agriculture:iron_melon_essence', out: 'minecraft:iron_ingot', count: 4 },
      { ess: 'watermelonia_agriculture:gold_melon_essence', out: 'minecraft:gold_ingot', count: 4 },
      { ess: 'watermelonia_agriculture:zinc_melon_essence', out: 'create:zinc_ingot', count: 4 },
      { ess: 'watermelonia_agriculture:osmium_melon_essence', out: 'mekanism:ingot_osmium', count: 4 },
      { ess: 'watermelonia_agriculture:certus_melon_essence', out: 'ae2:certus_quartz_crystal', count: 6 },
      { ess: 'watermelonia_agriculture:uraninite_melon_essence', out: 'powah:uraninite', count: 4 }
    ];
    oreMixBonuses.forEach(entry => {
      if (has(entry.ess) && has(entry.out)) {
        const key = entry.ess.split(':')[1].replace('_melon_essence', '');
        event.custom({
          type: 'create:mixing',
          heat_requirement: 'heated',
          ingredients: [
            { item: entry.ess },
            { item: entry.ess }
          ],
          results: [
            { id: entry.out, count: entry.count }
          ]
        }).id(`watermelonia:v4/mix_ore_essence_${key}`);
      }
    });
  }

  // ---------------------------------------------------------------------------
  // 2. Stage 2 & 4 Bio-Fuel Fluid Loop (Create: Diesel Generators + Northstar)
  //    Turns Refined Melon Ethanol & Astral Juice Octane into real engine & rocket fuels!
  // ---------------------------------------------------------------------------
  if (has('createdieselgenerators:diesel_engine') && has('createdieselgenerators:ethanol_bucket')) {
    if (has(melonEss)) {
      event.custom({
        type: 'createdieselgenerators:basin_fermenting',
        ingredients: [
          { item: melonEss },
          { item: 'minecraft:sugar' }
        ],
        processing_time: 200,
        results: [
          { id: 'createdieselgenerators:ethanol', amount: 500 }
        ]
      }).id('watermelonia:v4/ferment_melon_ethanol');

      event.custom({
        type: 'create:compacting',
        ingredients: [
          { item: melonEss },
          { item: 'minecraft:melon_seeds' },
          { item: 'minecraft:melon_seeds' }
        ],
        results: [
          { id: 'createdieselgenerators:plant_oil', amount: 250 }
        ]
      }).id('watermelonia:v4/compact_melon_seed_oil');
    }

    if (has(ethanol)) {
      event.custom({
        type: 'create:compacting',
        ingredients: [
          { item: ethanol }
        ],
        results: [
          { id: 'createdieselgenerators:ethanol', amount: 250 }
        ]
      }).id('watermelonia:v4/compact_refined_ethanol_fluid');

      shapeless(
        'createdieselgenerators:ethanol_bucket',
        1,
        [ethanol, ethanol, ethanol, ethanol, 'minecraft:bucket'],
        'ethanol_bucket_fill'
      );
    }

    if (has(octane) && has(melonEss) && has('createdieselgenerators:biodiesel_bucket')) {
      event.custom({
        type: 'create:mixing',
        heat_requirement: 'heated',
        ingredients: [
          { item: octane },
          { item: melonEss }
        ],
        results: [
          { id: 'createdieselgenerators:biodiesel', amount: 500 }
        ]
      }).id('watermelonia:v4/mix_astral_biodiesel');

      shapeless(
        'createdieselgenerators:biodiesel_bucket',
        1,
        [octane, octane, 'minecraft:bucket'],
        'biodiesel_bucket_fill'
      );
    }
  }

  // Stage 4 Rocket Propellant Bridge: Astral Juice Octane + Aero Fuel Canister -> Northstar Biofuel
  shapeless(
    'northstar:biofuel_bucket',
    1,
    [octane, octane, aeroFuel, aeroFuel, 'minecraft:bucket'],
    'northstar_rocket_biofuel'
  );

  // ---------------------------------------------------------------------------
  // 3. Stage 2 & 3 Mekanism Industrial Integrations (Crushing, Enriching, Infusing)
  // ---------------------------------------------------------------------------
  if (has('mekanism:metallurgic_infuser')) {
    if (has(melonEss)) {
      event.custom({
        type: 'mekanism:crushing',
        input: { count: 1, item: 'minecraft:melon' },
        output: { count: 6, id: melonEss }
      }).id('watermelonia:v4/mek_crush_melon');
    }

    if (has(rindPlate) && has(seedCircuit)) {
      event.custom({
        type: 'mekanism:metallurgic_infusing',
        chemical_input: { amount: 20, tag: 'mekanism:redstone' },
        item_input: { count: 1, item: rindPlate },
        output: { count: 2, id: seedCircuit },
        per_tick_usage: false
      }).id('watermelonia:v4/mek_infuse_seed_circuit');
    }

    if (has(melonAlloy) && has('mekanism:ingot_steel')) {
      event.custom({
        type: 'mekanism:metallurgic_infusing',
        chemical_input: { amount: 20, tag: 'mekanism:carbon' },
        item_input: { count: 1, item: melonAlloy },
        output: { count: 2, id: 'mekanism:ingot_steel' },
        per_tick_usage: false
      }).id('watermelonia:v4/mek_infuse_melon_steel');
    }

    if (has('watermelonia_agriculture:certus_melon_essence') && has('ae2:certus_quartz_crystal')) {
      event.custom({
        type: 'mekanism:enriching',
        input: { count: 2, item: 'watermelonia_agriculture:certus_melon_essence' },
        output: { count: 6, id: 'ae2:certus_quartz_crystal' }
      }).id('watermelonia:v4/mek_enrich_certus_essence');
    }

    if (has('watermelonia_agriculture:uraninite_melon_essence') && has('powah:uraninite')) {
      event.custom({
        type: 'mekanism:enriching',
        input: { count: 2, item: 'watermelonia_agriculture:uraninite_melon_essence' },
        output: { count: 4, id: 'powah:uraninite' }
      }).id('watermelonia:v4/mek_enrich_uraninite_essence');
    }
  }

  // ---------------------------------------------------------------------------
  // 4. Stage 3 Automated Defense: Create Big Cannons (CBC) & ShieldGrid Synergy
  // ---------------------------------------------------------------------------
  if (has('createbigcannons:cannon_mount')) {
    shapeless(
      'createbigcannons:packed_gunpowder',
      2,
      ['minecraft:gunpowder', 'minecraft:gunpowder', ethanol],
      'cbc_ethanol_packed_gunpowder'
    );

    shapeless(
      'createbigcannons:nitropowder',
      4,
      ['minecraft:gunpowder', 'minecraft:gunpowder', octane],
      'cbc_astral_nitropowder'
    );

    shapeless(
      'createbigcannons:powder_charge',
      2,
      ['createbigcannons:empty_powder_charge', 'minecraft:gunpowder', ethanol],
      'cbc_bio_powder_charge'
    );

    shaped('createbigcannons:he_shell', 2, [
      ' A ',
      'DCD',
      ' S '
    ], {
      A: melonAlloy,
      D: defPlate,
      C: 'watermelonia_arsenal:cluster_seed_grenade',
      S: '#minecraft:wooden_slabs'
    }, 'cbc_melon_he_shell');

    shaped('createbigcannons:ap_shell', 2, [
      ' A ',
      'DXD',
      ' S '
    ], {
      A: melonAlloy,
      D: defPlate,
      X: 'watermelonia_arsenal:seed_forged_ap_rounds',
      S: '#minecraft:wooden_slabs'
    }, 'cbc_melon_ap_shell');

    shaped('createbigcannons:ap_autocannon_round', 16, [
      ' A ',
      ' X ',
      ' C '
    ], {
      A: melonAlloy,
      X: 'watermelonia_arsenal:seed_forged_ap_rounds',
      C: '#c:ingots/copper'
    }, 'cbc_ap_autocannon_batch');

    shaped('createbigcannons:impact_fuze', 4, [
      ' B ',
      'RPR'
    ], {
      B: '#minecraft:buttons',
      R: '#c:dusts/redstone',
      P: rindPlate
    }, 'cbc_rind_impact_fuze');
  }

  // ShieldGrid T3 Bio-Defense Engineering Routes (avoids Trial Chamber Breeze softlocks!)
  if (has('shieldgrid:shield_motherboard')) {
    shaped('shieldgrid:shield_sphere', 2, [
      'DJD',
      'JTJ',
      'DJD'
    ], {
      D: defPlate,
      J: juiceCell,
      T: t3
    }, 'shield_sphere_seed_forged');

    shaped('shieldgrid:shield_projector', 1, [
      'DDD',
      'MJM',
      'DDD'
    ], {
      D: defPlate,
      M: 'shieldgrid:shield_motherboard',
      J: juiceCell
    }, 'shield_projector_defense');

    shaped('shieldgrid:shield_controller', 1, [
      'DMD',
      'CSC',
      'DDD'
    ], {
      D: defPlate,
      M: 'shieldgrid:shield_motherboard',
      C: seedCircuit,
      S: 'shieldgrid:shield_sphere'
    }, 'shield_controller_defense');
  }

  console.info('[Watermelonia] Loaded 08_v4_progression_overhaul.js (Quest Codex, Create 6.0, Diesel/Northstar Biofuels, Mekanism, CBC & ShieldGrid synergy).');
});

// Auto-gift 1x Watermelonia Quest Codex on first login (shared persistent flag wm_codex_gifted prevents double-gifting)
PlayerEvents.loggedIn(event => {
  const p = event.player;
  if (!p.persistentData.getBoolean('wm_codex_gifted')) {
    if (Item.exists('watermelonia:quest_codex')) {
      p.persistentData.putBoolean('wm_codex_gifted', true);
      if (p.inventory.count('watermelonia:quest_codex') === 0) {
        p.give('watermelonia:quest_codex');
      }
    }
  }
});

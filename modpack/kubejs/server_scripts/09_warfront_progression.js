// Watermelonia Warfront survival progression & recipe integration (NeoForge 1.21.1)
ServerEvents.recipes(event => {
  const has = id => Item.exists(id);
  const rindPlate = 'watermelonia_machines:rind_plate';
  const melonAlloy = 'watermelonia_machines:melon_alloy_ingot';
  const seedCircuit = 'watermelonia_machines:seed_circuit';

  const shaped = (out, count, pattern, key, rid) => {
    if (!has(out)) return;
    for (const k in key) { if (!has(key[k])) return; }
    event.shaped(count > 1 ? Item.of(out, count) : out, pattern, key).id(`watermelonia:warfront/${rid}`);
  };

  // Warfront Tactical & Bounty Gear
  shaped('watermelonia_arsenal:bounty_board', 1, ['PPP', 'RDR', 'PPP'], { P: 'minecraft:oak_planks', R: rindPlate, D: 'minecraft:diamond' }, 'bounty_board');
  shaped('watermelonia_arsenal:juice_thermal_scope', 1, [' G ', 'SCS', ' R '], { G: 'minecraft:tinted_glass', S: seedCircuit, C: 'minecraft:spyglass', R: rindPlate }, 'juice_thermal_scope');
  shaped('watermelonia_arsenal:rind_runestone', 2, [' R ', 'RMR', ' R '], { R: rindPlate, M: 'minecraft:amethyst_shard' }, 'rind_runestone');
  shaped('watermelonia_arsenal:cluster_seed_grenade', 4, [' R ', 'GTG', ' R '], { R: rindPlate, G: 'minecraft:gunpowder', T: 'minecraft:tnt' }, 'cluster_seed_grenade');
  shaped('watermelonia_arsenal:arcane_breacher_charge', 1, ['ASA', 'ETE', 'ASA'], { A: melonAlloy, S: seedCircuit, E: 'minecraft:ender_pearl', T: 'minecraft:tnt' }, 'arcane_breacher_charge');
  shaped('watermelonia_arsenal:arena_rind_totem', 1, [' A ', 'ADA', 'GGG'], { A: melonAlloy, D: 'minecraft:diamond_block', G: 'minecraft:gold_block' }, 'arena_rind_totem');
  shaped('watermelonia_defense:turret_targeting_chip', 1, [' R ', 'CSC', ' R '], { R: 'minecraft:redstone', C: seedCircuit, S: rindPlate }, 'turret_targeting_chip');
});

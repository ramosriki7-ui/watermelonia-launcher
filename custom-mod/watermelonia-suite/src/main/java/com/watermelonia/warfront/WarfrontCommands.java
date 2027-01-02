package com.watermelonia.warfront;

import com.mojang.brigadier.CommandDispatcher;
import com.mojang.brigadier.context.CommandContext;
import com.mojang.brigadier.exceptions.CommandSyntaxException;
import net.minecraft.commands.CommandSourceStack;
import net.minecraft.commands.Commands;
import net.minecraft.commands.arguments.EntityArgument;
import net.minecraft.network.chat.Component;
import net.minecraft.server.level.ServerPlayer;
import net.neoforged.bus.api.SubscribeEvent;
import net.neoforged.fml.common.EventBusSubscriber;
import net.neoforged.neoforge.event.RegisterCommandsEvent;

/** /warfront info | trust <player> | untrust <player> (applies to the claim you are standing in). */
@EventBusSubscriber(modid = WatermeloniaWarfront.MOD_ID)
public final class WarfrontCommands {
    private WarfrontCommands() {
    }

    @SubscribeEvent
    public static void register(RegisterCommandsEvent event) {
        CommandDispatcher<CommandSourceStack> d = event.getDispatcher();
        d.register(Commands.literal("warfront")
                .then(Commands.literal("info").executes(ctx -> info(ctx)))
                .then(Commands.literal("trust")
                        .then(Commands.argument("player", EntityArgument.player())
                                .executes(ctx -> trust(ctx, true))))
                .then(Commands.literal("untrust")
                        .then(Commands.argument("player", EntityArgument.player())
                                .executes(ctx -> trust(ctx, false))))
                .then(Commands.literal("selftest")
                        .requires(src -> src.hasPermission(4))
                        .executes(ctx -> WarfrontSelfTest.run(ctx.getSource())))
                .then(Commands.literal("spawncore")
                        .requires(src -> src.hasPermission(4))
                        .executes(ctx -> {
                            net.minecraft.core.BlockPos p = new net.minecraft.core.BlockPos(0, 121, 0);
                            ctx.getSource().getServer().overworld().setBlock(p, WarfrontRegistry.CITADEL_SPAWN_CORE.get().defaultBlockState(), 3);
                            ctx.getSource().sendSuccess(() -> Component.literal("Placed Watermelonia Citadel Core at " + p.toShortString()), true);
                            return 1;
                        }))
                .then(Commands.literal("spawnship")
                        .requires(src -> src.hasPermission(4))
                        .then(Commands.argument("type", com.mojang.brigadier.arguments.StringArgumentType.word())
                                .suggests((ctx, b) -> net.minecraft.commands.SharedSuggestionProvider.suggest(
                                        new String[]{"skiff", "frigate", "dreadnought", "citadel"}, b))
                                .executes(ctx -> WarfrontShipSpawner.spawn(ctx,
                                        com.mojang.brigadier.arguments.StringArgumentType.getString(ctx, "type"))))));
    }

    private static TerritoryCoreBlockEntity claimHere(ServerPlayer player) {
        return TerritoryManager.claimAt(player.level(), player.blockPosition());
    }

    private static int info(CommandContext<CommandSourceStack> ctx) throws CommandSyntaxException {
        ServerPlayer player = ctx.getSource().getPlayerOrException();
        TerritoryCoreBlockEntity claim = claimHere(player);
        if (claim == null) {
            ctx.getSource().sendSuccess(() -> Component.literal("You are not inside a claimed territory."), false);
            return 0;
        }
        ctx.getSource().sendSuccess(() -> Component.literal("Territory of " + claim.getOwnerName()
                + " | Tier " + claim.getTier() + " | HP " + claim.getHealth() + "/" + claim.getMaxHealth()
                + " | Members: " + (claim.getTrusted().size() + 1)
                + " | Upkeep: " + claim.daysOfUpkeepLeft() + " day(s)"
                + (claim.isBreached() ? " | BREACHED" : "")), false);
        return 1;
    }

    private static int trust(CommandContext<CommandSourceStack> ctx, boolean add) throws CommandSyntaxException {
        ServerPlayer player = ctx.getSource().getPlayerOrException();
        ServerPlayer target = EntityArgument.getPlayer(ctx, "player");
        TerritoryCoreBlockEntity claim = claimHere(player);
        if (claim == null || claim.getOwner() == null || !claim.getOwner().equals(player.getUUID())) {
            ctx.getSource().sendFailure(Component.literal("Stand inside a territory you own to manage members."));
            return 0;
        }
        boolean ok = add ? claim.trust(target.getUUID()) : claim.untrust(target.getUUID());
        ctx.getSource().sendSuccess(() -> Component.literal(ok
                ? (add ? "Added " : "Removed ") + target.getGameProfile().getName() + (add ? " to" : " from") + " your territory."
                : "No change."), false);
        return ok ? 1 : 0;
    }
}

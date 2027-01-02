package com.watermelonia.frontier;

import net.minecraft.ChatFormatting;
import net.minecraft.network.chat.Component;
import net.minecraft.world.item.Item;
import net.minecraft.world.item.ItemStack;
import net.minecraft.world.item.TooltipFlag;

import java.util.List;

/**
 * Shared item implementation that attaches a localized lore/utility tooltip line.
 */
public class FrontierTooltipItem extends Item {
    private final String tooltipKey;
    private final ChatFormatting formatting;

    public FrontierTooltipItem(Properties properties, String tooltipKey, ChatFormatting formatting) {
        super(properties);
        this.tooltipKey = tooltipKey;
        this.formatting = formatting;
    }

    @Override
    public void appendHoverText(ItemStack stack, TooltipContext context,
                                List<Component> tooltipComponents, TooltipFlag tooltipFlag) {
        tooltipComponents.add(Component.translatable(tooltipKey).withStyle(formatting));
    }
}

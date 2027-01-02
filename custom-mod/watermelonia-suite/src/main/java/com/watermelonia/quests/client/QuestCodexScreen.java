package com.watermelonia.quests.client;

import com.mojang.blaze3d.systems.RenderSystem;
import com.watermelonia.quests.ClaimQuestPayload;
import com.watermelonia.quests.ClientQuestState;
import com.watermelonia.quests.QuestChapters;
import com.watermelonia.quests.WatermeloniaQuests;
import net.minecraft.client.Minecraft;
import net.minecraft.client.gui.Font;
import net.minecraft.client.gui.GuiGraphics;
import net.minecraft.client.gui.components.AbstractButton;
import net.minecraft.client.gui.narration.NarrationElementOutput;
import net.minecraft.client.gui.screens.Screen;
import net.minecraft.client.resources.sounds.SimpleSoundInstance;
import net.minecraft.network.chat.Component;
import net.minecraft.resources.ResourceLocation;
import net.minecraft.sounds.SoundEvents;
import net.minecraft.util.FormattedCharSequence;
import net.minecraft.util.Mth;
import net.minecraft.world.entity.player.Player;
import net.minecraft.world.item.ItemStack;
import net.neoforged.neoforge.network.PacketDistributor;
import org.lwjgl.glfw.GLFW;

import java.util.List;
import java.util.stream.Collectors;

/**
 * Full-screen 2-pane graphical Quest Book for the Watermelonia v4.0 8-Chapter Campaign.
 * Palette:
 *   Obsidian Base : 0xF00D1117
 *   Brass Trim    : 0xFFF4A261
 *   Emerald Accent: 0xFF2EE59D
 *   Crimson Accent: 0xFFFF4D6D
 */
public class QuestCodexScreen extends Screen {
    // Palette constants
    private static final int COL_OBSIDIAN_BG = 0xF00D1117;
    private static final int COL_PANE_BG = 0xFF111722;
    private static final int COL_CARD_BG = 0xFF141C28;
    private static final int COL_CARD_HOVER = 0xFF1B2636;
    private static final int COL_CARD_SELECTED = 0xFF1F2D40;
    private static final int COL_CARD_DONE_BG = 0xFF11211C;

    private static final int COL_BRASS = 0xFFF4A261;
    private static final int COL_BRASS_DIM = 0x66F4A261;
    private static final int COL_BRASS_DARK = 0xFF6B4423;

    private static final int COL_EMERALD = 0xFF2EE59D;
    private static final int COL_EMERALD_FILL = 0x332EE59D;
    private static final int COL_EMERALD_BTN = 0xFF154E37;
    private static final int COL_EMERALD_BTN_HOVER = 0xFF1D6B4B;

    private static final int COL_CRIMSON = 0xFFFF4D6D;
    private static final int COL_CRIMSON_FILL = 0x2BFF4D6D;

    private static final int COL_TEXT_PRIMARY = 0xFFF0F4F8;
    private static final int COL_TEXT_BODY = 0xFFD0DAE5;
    private static final int COL_TEXT_MUTED = 0xFF8A99AD;
    private static final int COL_TIP_BG = 0xFF0F1A24;

    // Textures
    private static final ResourceLocation BANNER_TEX = ResourceLocation.fromNamespaceAndPath(
            WatermeloniaQuests.MOD_ID, "textures/gui/quests/quest_banner.png");
    private static final ResourceLocation[] CHAPTER_ICONS = new ResourceLocation[8];

    static {
        for (int i = 0; i < 8; i++) {
            CHAPTER_ICONS[i] = ResourceLocation.fromNamespaceAndPath(
                    WatermeloniaQuests.MOD_ID, "textures/gui/quests/ch_" + (i + 1) + ".png");
        }
    }

    // Sidebar card metrics
    private static final int CARD_HEIGHT = 38;
    private static final int CARD_GAP = 4;
    private static final int CARD_STEP = CARD_HEIGHT + CARD_GAP;

    // Layout geometry
    private int winX, winY, winW, winH;
    private int headerX, headerY, headerW, headerH;
    private int sideX, sideY, sideW, sideH;
    private int detailX, detailY, detailW, detailH;
    private int contentTop, contentBottom;

    // State
    private static int rememberedChapterId = -1;
    private int selectedChapterId = 1;
    private double sidebarScroll = 0.0D;
    private double maxSidebarScroll = 0.0D;
    private double detailScroll = 0.0D;
    private double maxDetailScroll = 0.0D;

    private CodexActionButton claimButton;
    private CodexCloseButton closeButton;
    private ItemStack pendingTooltipStack = ItemStack.EMPTY;

    public QuestCodexScreen() {
        super(Component.translatable("item.watermelonia.quest_codex"));
    }

    @Override
    protected void init() {
        super.init();

        this.winW = Math.max(348, Math.min(468, this.width - 16));
        this.winH = Math.max(216, Math.min(292, this.height - 16));
        this.winX = (this.width - this.winW) / 2;
        this.winY = (this.height - this.winH) / 2;

        this.headerX = this.winX + 4;
        this.headerY = this.winY + 4;
        this.headerW = this.winW - 8;
        this.headerH = 42;

        this.sideX = this.winX + 5;
        this.sideY = this.headerY + this.headerH + 4;
        this.sideW = Math.min(156, Math.max(132, this.winW / 3));
        this.sideH = this.winY + this.winH - 5 - this.sideY;

        this.detailX = this.sideX + this.sideW + 5;
        this.detailY = this.sideY;
        this.detailW = this.winX + this.winW - 5 - this.detailX;
        this.detailH = this.sideH;

        this.contentTop = this.detailY + 3;
        this.contentBottom = this.detailY + this.detailH - 29;

        int totalCardsHeight = QuestChapters.ALL.size() * CARD_STEP - CARD_GAP + 8;
        this.maxSidebarScroll = Math.max(0.0D, totalCardsHeight - (this.sideH - 4));
        this.sidebarScroll = Mth.clamp(this.sidebarScroll, 0.0D, this.maxSidebarScroll);

        if (rememberedChapterId >= 1 && rememberedChapterId <= QuestChapters.ALL.size()) {
            this.selectedChapterId = rememberedChapterId;
        } else {
            this.selectedChapterId = pickInitialChapter();
            rememberedChapterId = this.selectedChapterId;
            scrollSidebarToChapter(this.selectedChapterId);
        }

        this.claimButton = this.addRenderableWidget(new CodexActionButton(
                this.detailX + 8,
                this.detailY + this.detailH - 24,
                this.detailW - 16,
                20,
                this::onClaimPressed
        ));

        this.closeButton = this.addRenderableWidget(new CodexCloseButton(
                this.headerX + this.headerW - 18,
                this.headerY + 4,
                14,
                14,
                this::onClose
        ));

        // Request an immediate sync of scoreboard & persistent quest state from the server
        if (this.minecraft != null && this.minecraft.getConnection() != null) {
            PacketDistributor.sendToServer(new ClaimQuestPayload(0));
        }
    }

    private int pickInitialChapter() {
        for (QuestChapters.ChapterDef ch : QuestChapters.ALL) {
            if (!ClientQuestState.isChapterClaimed(ch.id())) {
                return ch.id();
            }
        }
        return QuestChapters.ALL.size();
    }

    private void selectChapter(int chapterId) {
        if (chapterId < 1 || chapterId > QuestChapters.ALL.size()) {
            return;
        }
        if (this.selectedChapterId != chapterId) {
            this.selectedChapterId = chapterId;
            rememberedChapterId = chapterId;
            this.detailScroll = 0.0D;
            if (this.minecraft != null) {
                this.minecraft.getSoundManager().play(SimpleSoundInstance.forUI(SoundEvents.UI_BUTTON_CLICK, 1.1F));
            }
        }
    }

    private void scrollSidebarToChapter(int chapterId) {
        int idx = chapterId - 1;
        int cardTop = 4 + idx * CARD_STEP;
        int cardBottom = cardTop + CARD_HEIGHT;
        int viewH = this.sideH - 4;
        if (cardTop < this.sidebarScroll) {
            this.sidebarScroll = cardTop;
        } else if (cardBottom > this.sidebarScroll + viewH) {
            this.sidebarScroll = cardBottom - viewH;
        }
        this.sidebarScroll = Mth.clamp(this.sidebarScroll, 0.0D, this.maxSidebarScroll);
    }

    private void onClaimPressed() {
        QuestChapters.ChapterDef chapter = getSelectedChapter();
        boolean claimed = ClientQuestState.isChapterClaimed(chapter.id());
        if (claimed) {
            return;
        }
        Player player = Minecraft.getInstance().player;
        if (player == null) {
            return;
        }
        boolean ready = QuestChapters.areAllRequirementsMet(
                player,
                chapter,
                ClientQuestState.getRangeScore(),
                ClientQuestState.getAirshipsCommissioned()
        );
        if (!ready) {
            return;
        }
        if (this.minecraft != null && this.minecraft.getConnection() != null) {
            PacketDistributor.sendToServer(new ClaimQuestPayload(chapter.id()));
        }
    }

    private QuestChapters.ChapterDef getSelectedChapter() {
        return QuestChapters.byId(this.selectedChapterId).orElse(QuestChapters.ALL.get(0));
    }

    @Override
    public boolean isPauseScreen() {
        return false;
    }

    @Override
    public void renderBackground(GuiGraphics g, int mouseX, int mouseY, float partialTick) {
        // Sleek dark radial/vertical dim without triggering double post-blur with Iris shaders
        g.fillGradient(0, 0, this.width, this.height, 0xB005070B, 0xD805070B);

        // Outer drop shadow + main dark-obsidian window + brushed-brass double border
        g.fill(this.winX - 2, this.winY - 2, this.winX + this.winW + 2, this.winY + this.winH + 2, 0x90000000);
        g.fill(this.winX, this.winY, this.winX + this.winW, this.winY + this.winH, COL_OBSIDIAN_BG);
        g.renderOutline(this.winX, this.winY, this.winW, this.winH, COL_BRASS);
        g.renderOutline(this.winX + 1, this.winY + 1, this.winW - 2, this.winH - 2, COL_BRASS_DARK);

        // Brass corner accent ticks
        drawCornerBrackets(g, this.winX, this.winY, this.winW, this.winH, COL_EMERALD);

        renderHeaderBanner(g);
        renderSidebar(g, mouseX, mouseY);
        renderDetailPane(g, mouseX, mouseY);
    }

    @Override
    public void render(GuiGraphics g, int mouseX, int mouseY, float partialTick) {
        this.pendingTooltipStack = ItemStack.EMPTY;
        updateClaimButtonState();

        // Calls renderBackground(...) first, then renders claimButton & closeButton on top
        super.render(g, mouseX, mouseY, partialTick);

        if (!this.pendingTooltipStack.isEmpty()) {
            g.renderTooltip(this.font, this.pendingTooltipStack, mouseX, mouseY);
        }
    }

    private void updateClaimButtonState() {
        if (this.claimButton == null) {
            return;
        }
        QuestChapters.ChapterDef ch = getSelectedChapter();
        boolean claimed = ClientQuestState.isChapterClaimed(ch.id());
        Player player = Minecraft.getInstance().player;
        boolean ready = !claimed && player != null && QuestChapters.areAllRequirementsMet(
                player,
                ch,
                ClientQuestState.getRangeScore(),
                ClientQuestState.getAirshipsCommissioned()
        );
        this.claimButton.updateMode(claimed, ready);
    }

    private void renderHeaderBanner(GuiGraphics g) {
        g.fill(this.headerX, this.headerY, this.headerX + this.headerW, this.headerY + this.headerH, COL_PANE_BG);

        // Render custom 640x96 quest_banner.png artwork across the top header
        RenderSystem.enableBlend();
        RenderSystem.defaultBlendFunc();
        g.blit(BANNER_TEX, this.headerX, this.headerY, this.headerW, this.headerH, 0.0F, 0.0F, 640, 96, 640, 96);
        RenderSystem.disableBlend();

        // Subtle dark gradient veil on right half so text & progress bar pop cleanly over banner art
        g.fillGradient(this.headerX + 46, this.headerY + 1, this.headerX + this.headerW - 1, this.headerY + this.headerH - 1,
                0x550D1117, 0xCC0D1117);
        g.renderOutline(this.headerX, this.headerY, this.headerW, this.headerH, COL_BRASS);

        int titleX = this.headerX + Math.max(48, Math.round(this.headerW * 0.115F));
        g.drawString(this.font, "WATERMELONIA QUEST CODEX", titleX, this.headerY + 8, COL_BRASS, true);
        g.drawString(this.font, "v4.0 Campaign  •  T1 Rind -> T4 Sovereign", titleX, this.headerY + 21, COL_TEXT_BODY, true);

        // Campaign Progress Bar on the right of the header
        int total = QuestChapters.ALL.size();
        int completed = ClientQuestState.getCompletedCount(total);
        int barW = Math.min(126, Math.max(84, this.headerW / 4));
        int barH = 8;
        int barX = this.headerX + this.headerW - barW - 24;
        int barY = this.headerY + 25;

        String progText = completed + " / " + total + " Chapters Completed";
        int progTextW = this.font.width(progText);
        g.drawString(this.font, progText, barX + barW - progTextW, this.headerY + 12,
                completed == total ? COL_EMERALD : COL_TEXT_PRIMARY, true);

        g.fill(barX, barY, barX + barW, barY + barH, 0xDD090D12);
        int fillW = total > 0 ? Math.round(((barW - 2) * completed) / (float) total) : 0;
        if (fillW > 0) {
            g.fill(barX + 1, barY + 1, barX + 1 + fillW, barY + barH - 1, COL_EMERALD);
        }
        g.renderOutline(barX, barY, barW, barH, completed == total ? COL_EMERALD : COL_BRASS);
    }

    private void renderSidebar(GuiGraphics g, int mouseX, int mouseY) {
        g.fill(this.sideX, this.sideY, this.sideX + this.sideW, this.sideY + this.sideH, COL_PANE_BG);
        g.renderOutline(this.sideX, this.sideY, this.sideW, this.sideH, COL_BRASS_DIM);

        Player player = Minecraft.getInstance().player;
        int rangeScore = ClientQuestState.getRangeScore();
        int airships = ClientQuestState.getAirshipsCommissioned();

        int scLeft = this.sideX + 1;
        int scTop = this.sideY + 1;
        int scRight = this.sideX + this.sideW - 1;
        int scBottom = this.sideY + this.sideH - 1;

        g.enableScissor(scLeft, scTop, scRight, scBottom);

        int railX = this.sideX + 7;
        int baseCardY = this.sideY + 4 - (int) Math.round(this.sidebarScroll);

        // 1. Connected vertical node rail lines between chapters
        for (int i = 0; i < QuestChapters.ALL.size() - 1; i++) {
            int y1 = baseCardY + i * CARD_STEP + CARD_HEIGHT / 2;
            int y2 = baseCardY + (i + 1) * CARD_STEP + CARD_HEIGHT / 2;
            boolean segDone = ClientQuestState.isChapterClaimed(i + 1);
            g.fill(railX, y1, railX + 2, y2, segDone ? COL_EMERALD : COL_BRASS_DIM);
        }

        // 2. Chapter cards + node pips + custom 32x32 chapter artwork icons
        int cardX = this.sideX + 14;
        int cardW = this.sideW - (this.maxSidebarScroll > 0 ? 20 : 18);

        for (int i = 0; i < QuestChapters.ALL.size(); i++) {
            QuestChapters.ChapterDef ch = QuestChapters.ALL.get(i);
            int cardY = baseCardY + i * CARD_STEP;
            if (cardY + CARD_HEIGHT < scTop || cardY > scBottom) {
                continue;
            }

            boolean selected = (ch.id() == this.selectedChapterId);
            boolean claimed = ClientQuestState.isChapterClaimed(ch.id());
            boolean ready = !claimed && player != null
                    && QuestChapters.areAllRequirementsMet(player, ch, rangeScore, airships);
            boolean hovered = mouseX >= cardX && mouseX < cardX + cardW
                    && mouseY >= Math.max(cardY, scTop) && mouseY < Math.min(cardY + CARD_HEIGHT, scBottom);

            // Node rail connector & pip
            int pipCenterY = cardY + CARD_HEIGHT / 2;
            int pipColor = claimed ? COL_EMERALD : (selected || ready ? COL_BRASS : COL_CRIMSON);
            g.fill(railX + 2, pipCenterY, cardX, pipCenterY + 1, selected ? COL_BRASS : COL_BRASS_DIM);
            g.fill(railX - 2, pipCenterY - 2, railX + 4, pipCenterY + 4, COL_OBSIDIAN_BG);
            g.fill(railX - 1, pipCenterY - 1, railX + 3, pipCenterY + 3, pipColor);

            // Card background & border
            int bg = selected ? COL_CARD_SELECTED : (hovered ? COL_CARD_HOVER : (claimed ? COL_CARD_DONE_BG : COL_CARD_BG));
            int border = selected ? (claimed ? COL_EMERALD : COL_BRASS)
                    : (claimed || ready ? 0x992EE59D : COL_BRASS_DIM);

            g.fill(cardX, cardY, cardX + cardW, cardY + CARD_HEIGHT, bg);
            g.renderOutline(cardX, cardY, cardW, CARD_HEIGHT, border);
            if (selected) {
                g.fill(cardX + 1, cardY + 1, cardX + 3, cardY + CARD_HEIGHT - 1, claimed ? COL_EMERALD : COL_BRASS);
            }

            // Custom 32x32 chapter icon (ch_1.png .. ch_8.png)
            int iconX = cardX + 4;
            int iconY = cardY + (CARD_HEIGHT - 32) / 2;
            ResourceLocation iconTex = CHAPTER_ICONS[Mth.clamp(ch.id() - 1, 0, CHAPTER_ICONS.length - 1)];
            RenderSystem.enableBlend();
            RenderSystem.defaultBlendFunc();
            g.blit(iconTex, iconX, iconY, 32, 32, 0.0F, 0.0F, 64, 64, 64, 64);
            RenderSystem.disableBlend();

            // Card labels
            int textX = iconX + 35;
            int availW = Math.max(24, cardX + cardW - 4 - textX);

            String badge = claimed ? "DONE" : (ready ? "READY" : shortTierTag(ch.tierBadge()));
            int badgeCol = claimed || ready ? COL_EMERALD : COL_TEXT_MUTED;
            int badgeW = this.font.width(badge);

            g.drawString(this.font, ch.roman(), textX, cardY + 7, COL_BRASS, false);
            if (badgeW + this.font.width(ch.roman()) + 4 <= availW) {
                g.drawString(this.font, badge, cardX + cardW - 4 - badgeW, cardY + 7, badgeCol, false);
            }

            String clippedTitle = this.font.plainSubstrByWidth(ch.shortTitle(), availW);
            int titleCol = claimed ? 0xFFB8F5DA : COL_TEXT_PRIMARY;
            g.drawString(this.font, clippedTitle, textX, cardY + 21, titleCol, false);
        }

        g.disableScissor();

        // Sidebar scrollbar thumb when needed
        if (this.maxSidebarScroll > 0.0D) {
            int trackX = this.sideX + this.sideW - 4;
            int trackY = this.sideY + 3;
            int trackH = this.sideH - 6;
            g.fill(trackX, trackY, trackX + 2, trackY + trackH, 0x55000000);
            int thumbH = Math.max(18, Math.round(trackH * (trackH / (float) (trackH + this.maxSidebarScroll))));
            int thumbY = trackY + Math.round((float) ((trackH - thumbH) * (this.sidebarScroll / this.maxSidebarScroll)));
            g.fill(trackX, thumbY, trackX + 2, thumbY + thumbH, COL_BRASS);
        }
    }

    private void renderDetailPane(GuiGraphics g, int mouseX, int mouseY) {
        g.fill(this.detailX, this.detailY, this.detailX + this.detailW, this.detailY + this.detailH, COL_PANE_BG);
        g.renderOutline(this.detailX, this.detailY, this.detailW, this.detailH, COL_BRASS_DIM);

        // Pinned action bar separator at bottom
        int sepY = this.contentBottom + 2;
        g.fill(this.detailX + 2, sepY, this.detailX + this.detailW - 2, this.detailY + this.detailH - 1, 0xAA0A0E14);
        g.fill(this.detailX + 4, sepY, this.detailX + this.detailW - 4, sepY + 1, COL_BRASS_DIM);

        QuestChapters.ChapterDef ch = getSelectedChapter();
        Player player = Minecraft.getInstance().player;
        int rangeScore = ClientQuestState.getRangeScore();
        int airships = ClientQuestState.getAirshipsCommissioned();
        boolean claimed = ClientQuestState.isChapterClaimed(ch.id());
        boolean ready = !claimed && player != null
                && QuestChapters.areAllRequirementsMet(player, ch, rangeScore, airships);

        int scLeft = this.detailX + 2;
        int scRight = this.detailX + this.detailW - 2;
        int viewH = Math.max(20, this.contentBottom - this.contentTop);

        g.enableScissor(scLeft, this.contentTop, scRight, this.contentBottom);

        int padX = this.detailX + 8;
        int innerW = this.detailW - (this.maxDetailScroll > 0 ? 20 : 16);
        int startY = this.contentTop + 5 - (int) Math.round(this.detailScroll);
        int curY = startY;

        // 1. Detail Header: 32x32 Chapter Icon + Full Title + Tier & Status Badges
        int iconBoxX = padX;
        int iconBoxY = curY;
        g.fill(iconBoxX, iconBoxY, iconBoxX + 36, iconBoxY + 36, COL_CARD_BG);
        g.renderOutline(iconBoxX, iconBoxY, 36, 36, claimed ? COL_EMERALD : COL_BRASS);

        ResourceLocation iconTex = CHAPTER_ICONS[Mth.clamp(ch.id() - 1, 0, CHAPTER_ICONS.length - 1)];
        RenderSystem.enableBlend();
        RenderSystem.defaultBlendFunc();
        g.blit(iconTex, iconBoxX + 2, iconBoxY + 2, 32, 32, 0.0F, 0.0F, 64, 64, 64, 64);
        RenderSystem.disableBlend();

        int titleColX = iconBoxX + 42;
        int titleAvailW = Math.max(60, padX + innerW - titleColX);
        List<FormattedCharSequence> titleLines = this.font.split(Component.literal(ch.fullTitle()), titleAvailW);
        int ty = curY + 2;
        for (FormattedCharSequence line : titleLines) {
            g.drawString(this.font, line, titleColX, ty, COL_BRASS, true);
            ty += 10;
        }

        // Tier pill + Status pill
        int pillY = Math.max(ty + 2, curY + 22);
        int nextPillX = drawPill(g, titleColX, pillY, ch.tierBadge(), 0xFF1A2535, COL_BRASS_DIM, COL_BRASS);
        if (claimed) {
            drawPill(g, nextPillX + 5, pillY, "COMPLETED", COL_EMERALD_FILL, COL_EMERALD, COL_EMERALD);
        } else if (ready) {
            drawPill(g, nextPillX + 5, pillY, "READY TO CLAIM", COL_EMERALD_FILL, COL_EMERALD, COL_EMERALD);
        } else {
            drawPill(g, nextPillX + 5, pillY, "IN PROGRESS", COL_CRIMSON_FILL, COL_CRIMSON, COL_CRIMSON);
        }

        curY = Math.max(iconBoxY + 40, pillY + 16);

        // 2. Lore Summary
        List<FormattedCharSequence> loreLines = this.font.split(Component.literal(ch.loreBlurb()), innerW);
        for (FormattedCharSequence line : loreLines) {
            g.drawString(this.font, line, padX, curY, COL_TEXT_BODY, false);
            curY += 10;
        }
        curY += 3;

        // 3. Cross-Mod Synergy Tip Callout Box
        List<FormattedCharSequence> tipLines = this.font.split(Component.literal(ch.synergyTip()), innerW - 12);
        int tipBoxH = tipLines.size() * 10 + 6;
        g.fill(padX, curY, padX + innerW, curY + tipBoxH, COL_TIP_BG);
        g.renderOutline(padX, curY, innerW, tipBoxH, 0x442EE59D);
        g.fill(padX, curY, padX + 2, curY + tipBoxH, COL_EMERALD);
        int tipTextY = curY + 3;
        for (FormattedCharSequence line : tipLines) {
            g.drawString(this.font, line, padX + 7, tipTextY, 0xFF9EE8D0, false);
            tipTextY += 10;
        }
        curY += tipBoxH + 7;

        // 4. Live Requirement Checklist
        curY = drawSectionDivider(g, padX, curY, innerW, "REQUIREMENT CHECKLIST");
        for (QuestChapters.RequirementRow row : ch.requirements()) {
            QuestChapters.RowProgress prog = player != null
                    ? row.evaluate(player, rangeScore, airships)
                    : new QuestChapters.RowProgress(false, 0, 1, "0 / 1");
            boolean rowMet = claimed || prog.met();

            int rowH = 20;
            g.fill(padX, curY, padX + innerW, curY + rowH, rowMet ? 0xFF10221C : COL_CARD_BG);
            g.renderOutline(padX, curY, innerW, rowH, rowMet ? 0x882EE59D : 0x44FF4D6D);

            // Status mark
            String checkStr = rowMet ? "✓" : "•";
            g.drawString(this.font, checkStr, padX + 5, curY + 6, rowMet ? COL_EMERALD : COL_CRIMSON, false);

            // 16x16 Required Item Icon
            ItemStack reqStack = row.resolveDisplayStack();
            int itemX = padX + 15;
            int itemY = curY + 2;
            g.renderFakeItem(reqStack, itemX, itemY);
            if (isHoveringInViewport(mouseX, mouseY, itemX, itemY, 16, 16)) {
                this.pendingTooltipStack = reqStack;
            }

            // Right-aligned live count
            String countText = (claimed && !prog.met()) ? "CLAIMED" : prog.counterText();
            int countCol = rowMet ? COL_EMERALD : COL_CRIMSON;
            int countW = this.font.width(countText);
            g.drawString(this.font, countText, padX + innerW - 6 - countW, curY + 6, countCol, false);

            // Clipped requirement label
            int labelX = itemX + 20;
            int maxLabelW = Math.max(30, padX + innerW - 12 - countW - labelX);
            String labelStr = this.font.plainSubstrByWidth(row.label(), maxLabelW);
            g.drawString(this.font, labelStr, labelX, curY + 6, rowMet ? COL_TEXT_PRIMARY : COL_TEXT_BODY, false);

            curY += rowH + 3;
        }
        curY += 4;

        // 5. Chapter Rewards Showcase
        curY = drawSectionDivider(g, padX, curY, innerW, "CHAPTER REWARDS");
        int slotX = padX;
        for (QuestChapters.RewardEntry reward : ch.rewards()) {
            ItemStack rewardStack = reward.resolveDisplayStack();
            g.fill(slotX, curY, slotX + 22, curY + 22, COL_CARD_BG);
            g.renderOutline(slotX, curY, 22, 22, claimed ? COL_EMERALD : COL_BRASS);
            g.renderFakeItem(rewardStack, slotX + 3, curY + 3);
            String countLabel = reward.count() > 1 ? String.valueOf(reward.count()) : null;
            g.renderItemDecorations(this.font, rewardStack, slotX + 3, curY + 3, countLabel);
            if (isHoveringInViewport(mouseX, mouseY, slotX, curY, 22, 22)) {
                this.pendingTooltipStack = rewardStack;
            }
            slotX += 26;
        }

        // Reward text summary next to or below slots
        String rewardListText = ch.rewards().stream()
                .map(QuestChapters.RewardEntry::label)
                .collect(Collectors.joining("  •  ")) + "  •  +" + (60 * ch.id()) + " XP";
        int textNextX = slotX + 4;
        if (padX + innerW - textNextX >= 95) {
            List<FormattedCharSequence> rewLines = this.font.split(Component.literal(rewardListText), padX + innerW - textNextX);
            int ry = curY + 2;
            for (FormattedCharSequence line : rewLines) {
                g.drawString(this.font, line, textNextX, ry, COL_TEXT_BODY, false);
                ry += 10;
            }
            curY = Math.max(curY + 24, ry + 2);
        } else {
            curY += 25;
            List<FormattedCharSequence> rewLines = this.font.split(Component.literal(rewardListText), innerW);
            for (FormattedCharSequence line : rewLines) {
                g.drawString(this.font, line, padX, curY, COL_TEXT_BODY, false);
                curY += 10;
            }
        }

        int totalContentHeight = (curY - startY) + 8;
        this.maxDetailScroll = Math.max(0.0D, totalContentHeight - viewH);
        this.detailScroll = Mth.clamp(this.detailScroll, 0.0D, this.maxDetailScroll);

        g.disableScissor();

        // Detail pane scrollbar thumb when needed
        if (this.maxDetailScroll > 0.0D) {
            int trackX = this.detailX + this.detailW - 4;
            int trackY = this.contentTop + 1;
            int trackH = viewH - 2;
            g.fill(trackX, trackY, trackX + 2, trackY + trackH, 0x55000000);
            int thumbH = Math.max(16, Math.round(trackH * (trackH / (float) (trackH + this.maxDetailScroll))));
            int thumbY = trackY + Math.round((float) ((trackH - thumbH) * (this.detailScroll / this.maxDetailScroll)));
            g.fill(trackX, thumbY, trackX + 2, thumbY + thumbH, COL_BRASS);
        }
    }

    private boolean isHoveringInViewport(int mouseX, int mouseY, int x, int y, int w, int h) {
        if (mouseY < this.contentTop || mouseY >= this.contentBottom) {
            return false;
        }
        return mouseX >= x && mouseX < x + w && mouseY >= y && mouseY < y + h;
    }

    private int drawPill(GuiGraphics g, int x, int y, String text, int bgCol, int borderCol, int textCol) {
        int w = this.font.width(text) + 8;
        int h = 12;
        g.fill(x, y, x + w, y + h, bgCol);
        g.renderOutline(x, y, w, h, borderCol);
        g.drawString(this.font, text, x + 4, y + 2, textCol, false);
        return x + w;
    }

    private int drawSectionDivider(GuiGraphics g, int x, int y, int width, String title) {
        g.drawString(this.font, title, x, y, COL_BRASS, false);
        int lineX = x + this.font.width(title) + 6;
        if (lineX < x + width) {
            g.fill(lineX, y + 4, x + width, y + 5, COL_BRASS_DIM);
        }
        return y + 12;
    }

    private static void drawCornerBrackets(GuiGraphics g, int x, int y, int w, int h, int color) {
        int len = 6;
        // Top-left
        g.fill(x, y, x + len, y + 1, color);
        g.fill(x, y, x + 1, y + len, color);
        // Top-right
        g.fill(x + w - len, y, x + w, y + 1, color);
        g.fill(x + w - 1, y, x + w, y + len, color);
        // Bottom-left
        g.fill(x, y + h - 1, x + len, y + h, color);
        g.fill(x, y + h - len, x + 1, y + h, color);
        // Bottom-right
        g.fill(x + w - len, y + h - 1, x + w, y + h, color);
        g.fill(x + w - 1, y + h - len, x + w, y + h, color);
    }

    private static String shortTierTag(String tierBadge) {
        int sp = tierBadge.indexOf(' ');
        return sp > 0 ? tierBadge.substring(0, sp) : tierBadge;
    }

    @Override
    public boolean mouseClicked(double mouseX, double mouseY, int button) {
        if (super.mouseClicked(mouseX, mouseY, button)) {
            return true;
        }
        if (button == 0 && mouseX >= this.sideX && mouseX < this.sideX + this.sideW
                && mouseY >= this.sideY + 1 && mouseY < this.sideY + this.sideH - 1) {
            int baseCardY = this.sideY + 4 - (int) Math.round(this.sidebarScroll);
            int cardX = this.sideX + 14;
            int cardW = this.sideW - (this.maxSidebarScroll > 0 ? 20 : 18);
            for (int i = 0; i < QuestChapters.ALL.size(); i++) {
                int cardY = baseCardY + i * CARD_STEP;
                if (mouseX >= cardX && mouseX < cardX + cardW && mouseY >= cardY && mouseY < cardY + CARD_HEIGHT) {
                    selectChapter(QuestChapters.ALL.get(i).id());
                    return true;
                }
            }
        }
        return false;
    }

    @Override
    public boolean mouseScrolled(double mouseX, double mouseY, double scrollX, double scrollY) {
        double step = scrollY * 22.0D;
        if (mouseX >= this.sideX && mouseX < this.sideX + this.sideW
                && mouseY >= this.sideY && mouseY < this.sideY + this.sideH) {
            this.sidebarScroll = Mth.clamp(this.sidebarScroll - step, 0.0D, this.maxSidebarScroll);
            return true;
        }
        if (mouseX >= this.detailX && mouseX < this.detailX + this.detailW
                && mouseY >= this.contentTop && mouseY < this.contentBottom) {
            this.detailScroll = Mth.clamp(this.detailScroll - step, 0.0D, this.maxDetailScroll);
            return true;
        }
        return super.mouseScrolled(mouseX, mouseY, scrollX, scrollY);
    }

    @Override
    public boolean keyPressed(int keyCode, int scanCode, int modifiers) {
        if (QuestClientEvents.OPEN_CODEX_KEY.matches(keyCode, scanCode)
                || (this.minecraft != null && this.minecraft.options.keyInventory.matches(keyCode, scanCode))) {
            this.onClose();
            return true;
        }
        if (keyCode == GLFW.GLFW_KEY_UP && this.selectedChapterId > 1) {
            selectChapter(this.selectedChapterId - 1);
            scrollSidebarToChapter(this.selectedChapterId);
            return true;
        }
        if (keyCode == GLFW.GLFW_KEY_DOWN && this.selectedChapterId < QuestChapters.ALL.size()) {
            selectChapter(this.selectedChapterId + 1);
            scrollSidebarToChapter(this.selectedChapterId);
            return true;
        }
        return super.keyPressed(keyCode, scanCode, modifiers);
    }

    /**
     * Custom dark-obsidian / emerald / brass "[ CLAIM REWARD ]" button.
     */
    private static final class CodexActionButton extends AbstractButton {
        private final Runnable action;
        private boolean claimed;
        private boolean ready;

        private CodexActionButton(int x, int y, int width, int height, Runnable action) {
            super(x, y, width, height, Component.literal("[ CLAIM REWARD ]"));
            this.action = action;
        }

        private void updateMode(boolean claimed, boolean ready) {
            this.claimed = claimed;
            this.ready = ready;
            this.active = !claimed && ready;
            if (claimed) {
                this.setMessage(Component.literal("[ ✓ CHAPTER COMPLETED ]"));
            } else if (ready) {
                this.setMessage(Component.literal("[ ★ CLAIM REWARD ]"));
            } else {
                this.setMessage(Component.literal("[ GATHER REQUIREMENTS TO CLAIM ]"));
            }
        }

        @Override
        public void onPress() {
            if (this.active) {
                this.action.run();
            }
        }

        @Override
        protected void renderWidget(GuiGraphics g, int mouseX, int mouseY, float partialTick) {
            int x = this.getX();
            int y = this.getY();
            int w = this.getWidth();
            int h = this.getHeight();

            int bg;
            int border;
            int textCol;
            if (this.claimed) {
                bg = 0xFF0F241D;
                border = COL_EMERALD;
                textCol = COL_EMERALD;
            } else if (this.ready) {
                bg = this.isHoveredOrFocused() ? COL_EMERALD_BTN_HOVER : COL_EMERALD_BTN;
                border = this.isHoveredOrFocused() ? 0xFF7BFFCA : COL_EMERALD;
                textCol = 0xFFFFFFFF;
            } else {
                bg = 0xFF1A151B;
                border = 0x88FF4D6D;
                textCol = 0xFFD88A99;
            }

            g.fill(x, y, x + w, y + h, bg);
            g.renderOutline(x, y, w, h, border);
            Font font = Minecraft.getInstance().font;
            g.drawCenteredString(font, this.getMessage(), x + w / 2, y + (h - 8) / 2, textCol);
        }

        @Override
        protected void updateWidgetNarration(NarrationElementOutput narration) {
            this.defaultButtonNarrationText(narration);
        }
    }

    /**
     * Compact brass-rimmed "[X]" close button in the top-right banner corner.
     */
    private static final class CodexCloseButton extends AbstractButton {
        private final Runnable action;

        private CodexCloseButton(int x, int y, int width, int height, Runnable action) {
            super(x, y, width, height, Component.literal("✕"));
            this.action = action;
        }

        @Override
        public void onPress() {
            this.action.run();
        }

        @Override
        protected void renderWidget(GuiGraphics g, int mouseX, int mouseY, float partialTick) {
            int x = this.getX();
            int y = this.getY();
            int w = this.getWidth();
            int h = this.getHeight();
            boolean hov = this.isHoveredOrFocused();
            g.fill(x, y, x + w, y + h, hov ? 0xDD4A1822 : 0xCC121822);
            g.renderOutline(x, y, w, h, hov ? COL_CRIMSON : COL_BRASS);
            Font font = Minecraft.getInstance().font;
            g.drawCenteredString(font, "x", x + w / 2, y + (h - 8) / 2, hov ? COL_CRIMSON : COL_BRASS);
        }

        @Override
        protected void updateWidgetNarration(NarrationElementOutput narration) {
            this.defaultButtonNarrationText(narration);
        }
    }
}

package com.watermelonia.quests;

/**
 * Dedicated-server-safe bridge holding synced client quest progress and screen-open callback.
 * Contains ZERO references to net.minecraft.client.* classes.
 */
public final class ClientQuestState {
    private static volatile int completedBitmask = 0;
    private static volatile int rangeScore = 0;
    private static volatile int airshipsCommissioned = 0;
    private static volatile Runnable openScreenHandler = () -> {};

    private ClientQuestState() {
    }

    public static void updateState(int bitmask, int syncedRangeScore, int syncedAirships) {
        completedBitmask = bitmask;
        rangeScore = Math.max(0, syncedRangeScore);
        airshipsCommissioned = Math.max(0, syncedAirships);
    }

    public static boolean isChapterClaimed(int chapterId) {
        if (chapterId < 1 || chapterId > 30) {
            return false;
        }
        return (completedBitmask & (1 << (chapterId - 1))) != 0;
    }

    public static int getCompletedCount(int totalChapters) {
        int count = 0;
        for (int i = 1; i <= totalChapters; i++) {
            if (isChapterClaimed(i)) {
                count++;
            }
        }
        return count;
    }

    public static int getCompletedBitmask() {
        return completedBitmask;
    }

    public static int getRangeScore() {
        return rangeScore;
    }

    public static int getAirshipsCommissioned() {
        return airshipsCommissioned;
    }

    public static void setOpenScreenHandler(Runnable handler) {
        openScreenHandler = handler != null ? handler : () -> {};
    }

    public static void requestOpenScreen() {
        openScreenHandler.run();
    }
}

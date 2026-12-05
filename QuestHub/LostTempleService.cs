
using System;

class LostTempleService
{
    public static void Run(Player player)
    {
        if (player == null)
            throw new ArgumentNullException(nameof(player));

        Console.WriteLine("\n========== LOST TEMPLE ==========");

        // The Locked Gate must have been opened and visited.
        GameZone? gate =
            player.ZoneManager.FindZone("Locked Gate");

        if (gate == null || !gate.IsUnlocked || !gate.IsVisited)
        {
            Console.WriteLine(
                "The Lost Temple is inaccessible.");

            Console.WriteLine(
                "Open and enter the Locked Gate first.");

            return;
        }

        // All three earlier quests must be completed.
        for (int questId = 1; questId <= 3; questId++)
        {
            Quest? quest =
                player.QuestJournal.FindQuest(questId);

            if (quest == null ||
                quest.Status != QuestStatus.Completed)
            {
                Console.WriteLine(
                    $"Complete Quest {questId} before entering the Lost Temple.");

                return;
            }
        }

        // Quest 4 must be started.
        Quest? finalQuest =
            player.QuestJournal.FindQuest(4);

        if (finalQuest == null ||
            finalQuest.Status != QuestStatus.InProgress)
        {
            Console.WriteLine(
                "Start 'Enter Lost Temple' from your Quest Journal.");

            return;
        }

        if (player.HasFoundFinalTreasure)
        {
            Console.WriteLine(
                "You have already completed the Lost Temple!");
            return;
        }

        // Unlock and enter the temple.
        player.ZoneManager.UnlockZone("Lost Temple");

        if (!player.ZoneManager.VisitZone("Lost Temple"))
            return;

        Console.WriteLine(
            "\nThe Temple Guardian is protecting the final treasure!");

        TempleGuardianEnemy guardian =
            new TempleGuardianEnemy();

        var result =
            CombatService.StartCombat(player, guardian);

        if (result.Victory && finalQuest.Status == QuestStatus.Completed)
        {
            player.ClaimFinalTreasure();
        }
        else if (result.Victory){
            Console.WriteLine(
                "The Guardian is defeated, but the final quest could not be completed.");
}
        else if (result.Escaped)
        {
            Console.WriteLine(
                "You can return to the temple and try again.");
        }
    }
}

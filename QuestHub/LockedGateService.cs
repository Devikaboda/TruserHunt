
using System;

class LockedGateService
{
    public static void Run(Player player)
    {
        if (player == null)
            throw new ArgumentNullException(nameof(player));

        Console.WriteLine("\n========== LOCKED GATE ==========");

        // Step 1: Check whether Quest 2 is completed.
        Quest? keyQuest = player.QuestJournal.FindQuest(2);

        if (keyQuest == null ||
            keyQuest.Status != QuestStatus.Completed)
        {
            Console.WriteLine(
                "You must complete 'Obtain Temple Key' first.");

            Console.WriteLine(
                "Complete the clue quest, start the key quest,");
            Console.WriteLine(
                "and explore the Cave to find the Temple Key.");

            return;
        }

        // Step 2: Check whether the Locked Gate exists.
        GameZone? gate = player.ZoneManager.FindZone("Locked Gate");

        if (gate == null)
        {
            Console.WriteLine("Locked Gate zone was not found.");
            return;
        }

        // Step 3: Prevent opening the gate again.
        if (gate.IsUnlocked)
        {
            if (gate.IsVisited)
            {
                Console.WriteLine("You have already entered the gate.");
                return;
            }

            Console.WriteLine("The gate is already unlocked.");
            player.ZoneManager.VisitZone("Locked Gate");
            return;
        }

        // Step 4: Check whether the player owns the Temple Key.
        Item? templeKey = player.Inventory.FindByName("Temple Key");

        if (templeKey == null || templeKey.Quantity < 1)
        {
            Console.WriteLine("You don't have the Temple Key!");
            Console.WriteLine(
                "Explore the Cave after starting the key quest.");

            return;
        }

        // Step 5: Consume one Temple Key.
        bool keyRemoved =
            player.Inventory.RemoveQuantity(templeKey.Id, 1);

        if (!keyRemoved)
        {
            Console.WriteLine("Could not use the Temple Key.");
            return;
        }

        Console.WriteLine("Temple Key used successfully!");

        // Step 6: Unlock and enter the gate.
        player.ZoneManager.UnlockZone("Locked Gate");
        player.ZoneManager.VisitZone("Locked Gate");

        Console.WriteLine(
            "The path to the Lost Temple is now open!");
    }
}

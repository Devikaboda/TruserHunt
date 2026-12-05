
using System;

class ForestEncounterService
{
    public static void Run(Player player)
    {
        if (player == null)
            throw new ArgumentNullException(nameof(player));

        Console.WriteLine("\n========== FOREST ENCOUNTER ==========");

        Quest? tigerQuest = player.QuestJournal.FindQuest(3);

        if (tigerQuest == null ||
            tigerQuest.Status != QuestStatus.InProgress)
        {
            Console.WriteLine(
                "First complete the clue quest and start");
            Console.WriteLine(
                "the 'Defeat the Tiger' quest from your Quest Journal.");

            return;
        }

        if (!player.ZoneManager.VisitZone("Forest"))
            return;

        Console.WriteLine("A dangerous Tiger appears!");

        TigerEnemy tiger = new TigerEnemy();

        CombatService.StartCombat(player, tiger);
    }
}

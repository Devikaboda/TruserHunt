
using System;

static class AncientRuinsService
{
    public static void Run(Player player)
    {
        if (player == null)
            throw new ArgumentNullException(nameof(player));

        Quest? quest = player.QuestJournal.FindQuest(1);

        if (quest == null)
        {
            Console.WriteLine("Quest 1 was not found.");
            return;
        }

        if (quest.Status == QuestStatus.Completed)
        {
            Console.WriteLine("You have already discovered the clue!");
            return;
        }

        if (quest.Status == QuestStatus.Failed)
        {
            Console.WriteLine("This quest has expired.");
            return;
        }

        if (!player.ZoneManager.VisitZone("Ancient Ruins"))
            return;

        // Start Quest 1 when the player enters for the first time.
        if (quest.Status == QuestStatus.NotStarted)
        {
            bool started = player.QuestJournal.StartQuest(
                1,
                DateTime.Now);

            if (!started)
            {
                Console.WriteLine("Could not start the quest. Check its deadline.");
                return;
            }

            Console.WriteLine("Quest started: Find the Clue!");
        }

        Console.WriteLine("\n========== ANCIENT RUINS ==========");
        Console.WriteLine("You discover an ancient stone with a riddle.");
        Console.WriteLine();
        Console.WriteLine("I move forward but never walk.");
        Console.WriteLine("I can be measured but cannot be touched.");
        Console.WriteLine("What am I?");
        Console.Write("Your answer: ");

        string answer = Console.ReadLine()?.Trim() ?? "";

        if (answer.Equals("time", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nCorrect! You discovered the ancient clue.");
            Console.WriteLine("The clue reveals the path to the Temple.");

            player.QuestJournal.CompleteQuest(
                1,
                DateTime.Now,
                player);
        }
        else
        {
            Console.WriteLine("\nIncorrect answer!");
            Console.WriteLine("Your quest remains active. You can try again.");
        }
    }
}

using System;

static class QuestMenu
{
    public static void Run(Player player)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("========== QUEST JOURNAL ==========");

            foreach (Quest quest in player.QuestJournal.Quests)
            {
                Console.WriteLine();
                Console.WriteLine($"ID: {quest.Id}");
                Console.WriteLine($"Quest: {quest.Title}");
                Console.WriteLine($"Description: {quest.Description}");
                Console.WriteLine($"Status: {quest.Status}");
                Console.WriteLine(
                    $"Start Date: {quest.StartDate?.ToString("dd-MM-yyyy") ?? "Not started"}");

                Console.WriteLine(
                    $"Completion Date: {quest.CompletionDate?.ToString("dd-MM-yyyy") ?? "Not completed"}");

                Console.WriteLine(
                    $"Deadline: {quest.Deadline?.ToString("dd-MM-yyyy") ?? "No deadline"}");

                Console.WriteLine(
                    $"Reward: {quest.Reward.Coins} coins, {quest.Reward.Experience} XP");
            }

            Console.WriteLine();
            Console.WriteLine("1. Start a Quest");
            Console.WriteLine("2. Return to Main Menu");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Enter Quest ID: ");

                if (!int.TryParse(Console.ReadLine(), out int questId))
                {
                    Console.WriteLine("Invalid Quest ID.");
                    continue;
                }

                bool started = player.QuestJournal.StartQuest(
                    questId,
                    DateTime.Now
                );

                if (started)
                    Console.WriteLine("Quest started successfully!");
                else
                    Console.WriteLine(
                        "Quest cannot be started. Check its prerequisites or status.");
            }
            else if (choice == "2")
            {
                return;
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }
        }
    }
}
using System;

static class QuestHubQuestSetup
{
    public static void Initialize(Player player)
    {
        if (player == null)
            throw new ArgumentNullException(nameof(player));

        if (player.QuestJournal.Quests.Count > 0)
            return;

        // Quest 1: Find the Clue
        player.QuestJournal.AddQuest(
            new Quest(
                1,
                "Find the Clue",
                "Explore the Ancient Ruins and discover the hidden clue.",
                new QuestReward(10, 20),
                deadline: DateTime.Today.AddDays(7)
            )
        );

        // Quest 2: Obtain Temple Key
        player.QuestJournal.AddQuest(
            new Quest(
                2,
                "Obtain Temple Key",
                "Find the Temple Key in the Cave or receive it as a reward.",
                new QuestReward(15, 30),
                new[] { 1 }
            )
        );

        // Quest 3: Defeat the Tiger
        player.QuestJournal.AddQuest(
            new Quest(
                3,
                "Defeat the Tiger",
                "Explore the Forest and defeat the dangerous Tiger.",
                new QuestReward(20, 40),
                new[] { 1 }
            )
        );

        // Quest 4: Enter Lost Temple
        player.QuestJournal.AddQuest(
            new Quest(
                4,
                "Enter Lost Temple",
                "Use the Temple Key, enter the Lost Temple and defeat its Guardian.",
                new QuestReward(50, 0),
                new[] { 1, 2, 3 }
            )
        );
    }
}
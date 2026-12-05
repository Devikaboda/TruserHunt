using System;
using System.Collections.Generic;
using System.Linq;

class QuestJournal
{
    private readonly List<Quest> quests = new List<Quest>();

    public IReadOnlyList<Quest> Quests =>
        quests.AsReadOnly();

    public void AddQuest(Quest quest)
    {
        if (quest == null)
            throw new ArgumentNullException(nameof(quest));

        if (quests.Any(q => q.Id == quest.Id))
            throw new InvalidOperationException(
                "A quest with this ID already exists.");

        quests.Add(quest);
    }

    public Quest? FindQuest(int questId)
    {
        return quests.FirstOrDefault(q => q.Id == questId);
    }

    public bool StartQuest(int questId, DateTime startDate)
    {
        Quest? quest = FindQuest(questId);

        if (quest == null)
            return false;

        foreach (int prerequisiteId in quest.PrerequisiteIds)
        {
            Quest? prerequisite = FindQuest(prerequisiteId);

            if (prerequisite == null ||
                prerequisite.Status != QuestStatus.Completed)
            {
                return false;
            }
        }

        return quest.Start(startDate);
    }

    public bool CompleteQuest(
        int questId,
        DateTime completionDate,
        Player player)
    {
        if (player == null)
            throw new ArgumentNullException(nameof(player));

        Quest? quest = FindQuest(questId);

        if (quest == null)
            return false;

        // Complete only an active quest.
        if (!quest.Complete(completionDate))
            return false;

        // Give the reward only after successful completion.
        if (quest.Reward.Coins > 0)
            player.EarnCoins(quest.Reward.Coins);

        if (quest.Reward.Experience > 0)
            player.AddExperience(quest.Reward.Experience);

        Console.WriteLine();
        Console.WriteLine("QUEST COMPLETED!");
        Console.WriteLine($"Reward: {quest.Reward.Coins} coins");
        Console.WriteLine($"Experience: {quest.Reward.Experience} XP");

        return true;
    }

    public List<Quest> GetAvailableQuests()
    {
        return quests.Where(quest =>
            quest.Status == QuestStatus.NotStarted &&
            quest.PrerequisiteIds.All(id =>
                FindQuest(id)?.Status == QuestStatus.Completed)
        ).ToList();
    }

    public List<Quest> GetActiveQuests()
    {
        return quests.Where(q =>
            q.Status == QuestStatus.InProgress).ToList();
    }

    public List<Quest> GetCompletedQuests()
    {
        return quests.Where(q =>
            q.Status == QuestStatus.Completed).ToList();
    }

    public List<Quest> GetFailedQuests()
    {
        return quests.Where(q =>
            q.Status == QuestStatus.Failed).ToList();
    }
}
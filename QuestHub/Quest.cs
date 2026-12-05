using System;
using System.Collections.Generic;
using System.Linq;

class Quest
{
    private readonly List<int> prerequisiteIds;

    public int Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }

    public QuestStatus Status { get; private set; }

    public DateTime? StartDate { get; private set; }
    public DateTime? CompletionDate { get; private set; }
    public DateTime? Deadline { get; private set; }

    public QuestReward Reward { get; private set; }

    public IReadOnlyList<int> PrerequisiteIds =>
        prerequisiteIds.AsReadOnly();

    public Quest(
        int id,
        string title,
        string description,
        QuestReward reward,
        IEnumerable<int>? prerequisiteIds = null,
        DateTime? deadline = null)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid quest ID.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Quest title cannot be empty.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Quest description cannot be empty.");

        if (reward == null)
            throw new ArgumentNullException(nameof(reward));

        if (reward.Coins < 0 || reward.Experience < 0)
            throw new ArgumentException("Quest rewards cannot be negative.");

        if (deadline.HasValue && deadline.Value == DateTime.MinValue)
            throw new ArgumentException("Invalid deadline.");

        Id = id;
        Title = title;
        Description = description;
        Reward = reward;
        Deadline = deadline;

        this.prerequisiteIds = prerequisiteIds?.Distinct().ToList()
            ?? new List<int>();

        if (this.prerequisiteIds.Contains(id))
            throw new ArgumentException("A quest cannot depend on itself.");

        Status = QuestStatus.NotStarted;
        StartDate = null;
        CompletionDate = null;
    }

    public bool Start(DateTime startDate)
    {
        if (Status != QuestStatus.NotStarted)
            return false;

        if (Deadline.HasValue && startDate.Date > Deadline.Value.Date)
        {
            Status = QuestStatus.Failed;
            return false;
        }

        StartDate = startDate;
        Status = QuestStatus.InProgress;

        return true;
    }

    public bool Complete(DateTime completionDate)
    {
        if (Status != QuestStatus.InProgress)
            return false;

        if (!StartDate.HasValue)
            return false;

        if (completionDate < StartDate.Value)
            throw new ArgumentException(
                "Completion date cannot be before the start date.");

        if (Deadline.HasValue &&
            completionDate.Date > Deadline.Value.Date)
        {
            Status = QuestStatus.Failed;
            return false;
        }

        CompletionDate = completionDate;
        Status = QuestStatus.Completed;

        return true;
    }

    public bool Fail()
    {
        if (Status != QuestStatus.InProgress)
            return false;

        Status = QuestStatus.Failed;
        return true;
    }
}
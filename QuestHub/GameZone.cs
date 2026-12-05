
class GameZone
{
    public string Name { get; private set; }
    public string Description { get; private set; }

    public bool IsUnlocked { get; private set; }
    public bool IsVisited { get; private set; }

    public GameZone(
        string name,
        string description,
        bool isUnlocked)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Zone name cannot be empty.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Zone description cannot be empty.");

        Name = name;
        Description = description;
        IsUnlocked = isUnlocked;
        IsVisited = false;
    }

    public void Unlock()
    {
        IsUnlocked = true;
    }

    public bool Visit()
    {
        if (!IsUnlocked)
            return false;

        IsVisited = true;
        return true;
    }
}

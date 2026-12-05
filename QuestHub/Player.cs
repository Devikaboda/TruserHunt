
using System;

class Player
{
    public int MaxHealth { get; private set; } = 100;

    public string Name { get; private set; }
    public CharacterType CharacterType { get; private set; }
    public int Health { get; private set; }
    public decimal Coins { get; private set; }

    public int Level { get; private set; } = 1;
    public int Experience { get; private set; } = 0;

    public bool HasFoundFinalTreasure { get; private set; }

    public Inventory Inventory { get; private set; }
    public Equipment Equipment { get; private set; }
    public QuestJournal QuestJournal { get; private set; }
    public ZoneManager ZoneManager { get; private set; }

    public Player(
        string name,
        CharacterType characterType,
        int health,
        decimal coins)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.");

        if (!Enum.IsDefined(characterType))
            throw new ArgumentException("Invalid character type.");

        if (health < 0 || health > MaxHealth)
            throw new ArgumentOutOfRangeException(nameof(health));

        if (coins < 0)
            throw new ArgumentOutOfRangeException(nameof(coins));

        Name = name;
        CharacterType = characterType;
        Health = health;
        Coins = coins;

        Inventory = new Inventory();
        Equipment = new Equipment();
        QuestJournal = new QuestJournal();
        ZoneManager = new ZoneManager();
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            throw new ArgumentException("Damage must be positive.");

        Health = Math.Max(0, Health - damage);
    }

    public int ReceivePhysicalDamage(int incomingDamage)
    {
        if (incomingDamage < 0)
            throw new ArgumentException("Damage cannot be negative.");

        int reduction = Equipment.GetDamageReduction();

        if (CharacterType == CharacterType.Warrior)
            reduction += 5;

        int actualDamage = Math.Max(0, incomingDamage - reduction);

        if (actualDamage > 0)
            TakeDamage(actualDamage);

        return actualDamage;
    }

    public void Heal(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Healing must be positive.");

        Health = Math.Min(MaxHealth, Health + amount);
    }

    public void EarnCoins(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.");

        Coins += amount;
    }

    public bool SpendCoins(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.");

        if (Coins < amount)
            return false;

        Coins -= amount;
        return true;
    }

    public void AddExperience(int amount)
    {
        if (amount < 0)
            throw new ArgumentException("Experience cannot be negative.");

        Experience = checked(Experience + amount);

        while (Experience >= Level * 100)
        {
            Level++;
            MaxHealth += 10;
            Health = Math.Min(MaxHealth, Health + 10);

            Console.WriteLine();
            Console.WriteLine("LEVEL UP!");
            Console.WriteLine($"Current Level: {Level}");
            Console.WriteLine($"Maximum Health: {MaxHealth}");
            Console.WriteLine("You restored 10 health!");
        }
    }

    public bool EquipItem(int itemId)
    {
        Item? item = Inventory.FindById(itemId);

        if (item == null || item.Quantity != 1)
            return false;

        if (item is not EquipmentItem)
            return false;

        // Move the item without reducing its quantity.
        Item? removedItem = Inventory.RemoveItemById(itemId);

        if (removedItem is not EquipmentItem equipmentItem)
            return false;

        EquipmentItem? oldItem = Equipment.Equip(equipmentItem);

        // Return previously equipped equipment to inventory.
        if (oldItem != null)
            Inventory.AddItem(oldItem);

        return true;
    }

    public bool UnequipItem(EquipmentSlot slot)
    {
        EquipmentItem? item = Equipment.Unequip(slot);

        if (item == null)
            return false;

        Inventory.AddItem(item);
        return true;
    }

    public void ClaimFinalTreasure()
    {
        if (HasFoundFinalTreasure)
            return;

        HasFoundFinalTreasure = true;

        Console.WriteLine("\nFINAL TREASURE UNLOCKED!");
        Console.WriteLine(
            "You have completed the QuestHub adventure!");
    }
}

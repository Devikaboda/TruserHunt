
using System;

abstract class Enemy : IAttackable
{
    public string Name { get; protected set; }
    public int Health { get; protected set; }
    public int Damage { get; protected set; }

    public int RewardCoins { get; protected set; }
    public int RewardExperience { get; protected set; }

    public bool IsAlive => Health > 0;

    protected Enemy(
        string name,
        int health,
        int damage,
        int rewardCoins,
        int rewardExperience)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Enemy name is required.");

        if (health <= 0 || damage < 0)
            throw new ArgumentException("Invalid enemy statistics.");

        if (rewardCoins < 0 || rewardExperience < 0)
            throw new ArgumentException("Rewards cannot be negative.");

        Name = name;
        Health = health;
        Damage = damage;
        RewardCoins = rewardCoins;
        RewardExperience = rewardExperience;
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0)
            throw new ArgumentException("Damage cannot be negative.");

        Health = Math.Max(0, Health - amount);
    }

    public virtual void Attack(Player player)
    {
        if (player == null)
            throw new ArgumentNullException(nameof(player));

        if (!IsAlive)
            return;

        int actualDamage = player.ReceivePhysicalDamage(Damage);

        Console.WriteLine(
            $"{Name} attacks you!");

        Console.WriteLine(
            $"Damage received: {actualDamage}");

        Console.WriteLine(
            $"Your remaining health: {player.Health}");
    }
}

using System;

class SnakeEnemy : Enemy
{
    public SnakeEnemy()
        : base("Snake", 40, 10, 10, 20)
    {
    }

    public override void Attack(Player player)
    {
        base.Attack(player);

        if (!playerIsAlive(player))
            return;

        // 30% chance of poison.
        if (Random.Shared.Next(100) < 30)
        {
            Console.WriteLine("The Snake has poisoned you!");

            player.TakeDamage(5);

            Console.WriteLine(
                "You received 5 additional poison damage.");

            Console.WriteLine(
                $"Your remaining health: {player.Health}");
        }
    }

    private bool playerIsAlive(Player player)
    {
        return player.Health > 0;
    }
}
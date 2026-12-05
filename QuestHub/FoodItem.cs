using System;

class FoodItem : ConsumableItem
{
    public FoodItem(int id, int quantity)
        : base(id, "Food", quantity)
    {
    }

    public override bool Use(Player player)
    {
        if (player == null)
            throw new ArgumentNullException(nameof(player));

        if (player.Health >= player.MaxHealth)
            return false;

        player.Heal(3);

        return true;
    }
}
using System;

class HealingPotionItem : ConsumableItem
{
    public HealingPotionItem(int id, int quantity)
        : base(id, "Healing Potion", quantity)
    {
    }

    public override bool Use(Player player)
    {
        if (player == null)
            throw new ArgumentNullException(nameof(player));

        if (player.Health >= player.MaxHealth)
            return false;

        int healingAmount = 10;

        if (player.CharacterType == CharacterType.Healer)
        {
            healingAmount += 5;
        }

        player.Heal(healingAmount);

        return true;
    }
}
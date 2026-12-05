abstract class ConsumableItem : Item, IUsable
{
    protected ConsumableItem(int id, string name, int quantity)
        : base(id, name, quantity, ItemCategory.Consumable)
    {
    }

    public abstract bool Use(Player player);
}
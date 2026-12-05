abstract class EquipmentItem : Item
{
    public EquipmentSlot Slot { get; private set; }

    protected EquipmentItem(
        int id,
        string name,
        int quantity,
        ItemCategory category,
        EquipmentSlot slot)
        : base(id, name, quantity, category)
    {
        Slot = slot;
    }
}
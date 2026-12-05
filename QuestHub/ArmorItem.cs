using System;

class ArmorItem : EquipmentItem
{
    public int DamageReduction { get; private set; }

    public ArmorItem(
        int id,
        string name,
        int quantity,
        int damageReduction)
        : base(id, name, quantity, ItemCategory.Armor, EquipmentSlot.Armor)
    {
        if (damageReduction < 0)
            throw new ArgumentException("Damage reduction cannot be negative.");

        DamageReduction = damageReduction;
    }
}
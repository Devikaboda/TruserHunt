using System;

class WeaponItem : EquipmentItem
{
    public int AttackBonus { get; private set; }

    public WeaponItem(
        int id,
        string name,
        int quantity,
        int attackBonus)
        : base(id, name, quantity, ItemCategory.Weapon, EquipmentSlot.Weapon)
    {
        if (attackBonus < 0)
            throw new ArgumentException("Attack bonus cannot be negative.");

        AttackBonus = attackBonus;
    }
}
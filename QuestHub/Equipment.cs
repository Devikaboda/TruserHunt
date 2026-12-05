
class Equipment
{
    public ArmorItem? EquippedArmor { get; private set; }
    public WeaponItem? EquippedWeapon { get; private set; }

    internal EquipmentItem? Equip(EquipmentItem item)
    {
        if (item == null)
            throw new System.ArgumentNullException(nameof(item));

        if (item.Slot == EquipmentSlot.Armor && item is ArmorItem armor)
        {
            ArmorItem? oldArmor = EquippedArmor;
            EquippedArmor = armor;

            return oldArmor;
        }

        if (item.Slot == EquipmentSlot.Weapon && item is WeaponItem weapon)
        {
            WeaponItem? oldWeapon = EquippedWeapon;
            EquippedWeapon = weapon;

            return oldWeapon;
        }

        return null;
    }

    internal EquipmentItem? Unequip(EquipmentSlot slot)
    {
        if (slot == EquipmentSlot.Armor)
        {
            ArmorItem? oldArmor = EquippedArmor;
            EquippedArmor = null;

            return oldArmor;
        }

        if (slot == EquipmentSlot.Weapon)
        {
            WeaponItem? oldWeapon = EquippedWeapon;
            EquippedWeapon = null;

            return oldWeapon;
        }

        return null;
    }

    public int GetDamageReduction()
    {
        return EquippedArmor?.DamageReduction ?? 0;
    }

    public int GetAttackBonus()
    {
        return EquippedWeapon?.AttackBonus ?? 0;
    }
}

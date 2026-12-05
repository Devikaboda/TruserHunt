
using System;
using System.Collections.Generic;
using System.Linq;

class Inventory
{
    private readonly List<Item> items = new List<Item>();

    public IReadOnlyList<Item> Items => items.AsReadOnly();

    public void AddItem(Item item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        items.Add(item);
    }

    public Item? FindById(int id)
    {
        return items.FirstOrDefault(item => item.Id == id);
    }

    public Item? FindByName(string name)
    {
        return items.FirstOrDefault(
            item => item.Name.Equals(
                name, StringComparison.OrdinalIgnoreCase));
    }

    // Removes the complete item without changing its quantity.
    public Item? RemoveItemById(int id)
    {
        Item? item = FindById(id);

        if (item == null)
            return null;

        items.Remove(item);
        return item;
    }

    // Reduces quantity for consumable items.
    public bool RemoveQuantity(int id, int quantity)
    {
        if (quantity <= 0)
            return false;

        Item? item = FindById(id);

        if (item == null || item.Quantity < quantity)
            return false;

        item.ReduceQuantity(quantity);

        if (item.Quantity == 0)
            items.Remove(item);

        return true;
    }

    public int GetTotalQuantity()
    {
        return items.Sum(item => item.Quantity);
    }
}

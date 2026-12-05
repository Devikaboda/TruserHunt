using System;

abstract class Item
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public int Quantity { get; private set; }
    public ItemCategory Category { get; private set; }

    protected Item(
        int id,
        string name,
        int quantity,
        ItemCategory category)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid item ID.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Item name cannot be empty.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.");

        Id = id;
        Name = name;
        Quantity = quantity;
        Category = category;
    }

    public void ReduceQuantity(int amount)
    {
        if (amount <= 0 || amount > Quantity)
            throw new ArgumentException("Invalid quantity.");

        Quantity -= amount;
    }
}
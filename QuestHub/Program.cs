
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("================================");
        Console.WriteLine("       QUESTHUB: TREASURE HUNT");
        Console.WriteLine("================================");

        Console.Write("Enter your name: ");
        string playerName = Console.ReadLine() ?? "";

        while (string.IsNullOrWhiteSpace(playerName))
        {
            Console.Write("Name cannot be empty. Enter your name: ");
            playerName = Console.ReadLine() ?? "";
        }

        Console.WriteLine("\nChoose your character:");
        Console.WriteLine("1. Warrior");
        Console.WriteLine("2. Ranger");
        Console.WriteLine("3. Healer");

        CharacterType selectedCharacter;

        while (true)
        {
            Console.Write("Enter your choice: ");
            string characterInput = Console.ReadLine() ?? "";

            if (int.TryParse(characterInput, out int characterChoice) &&
                characterChoice >= 1 && characterChoice <= 3)
            {
                selectedCharacter = (CharacterType)(characterChoice - 1);
                break;
            }

            Console.WriteLine("Please choose 1, 2, or 3.");
        }

        Player player = new Player(
            playerName,
            selectedCharacter,
            100,
            10.00m
        );
        QuestHubQuestSetup.Initialize(player);

        int explorationTurns = 0;
        int nextInventoryId = 1;

        HashSet<string> visitedLocations = new HashSet<string>();

        string[] penaltyMessages =
        {
            "You lost your coin pouch!",
            "You had to pay a security guard!",
            "You spent coins repairing damaged tools!"
        };

        Console.WriteLine($"\nWelcome, {player.Name}!");
        Console.WriteLine($"Character: {player.CharacterType}");
        Console.WriteLine($"Level: {player.Level}");
        Console.WriteLine($"Experience: {player.Experience}");
        Console.WriteLine($"Health: {player.Health}");
        Console.WriteLine($"Coins: {player.Coins:F2}");
        Console.WriteLine($"Inventory items: {player.Inventory.GetTotalQuantity()}");
        Console.WriteLine($"Exploration turns: {explorationTurns}");

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n========== MAIN MENU ==========");
            Console.WriteLine("1. Explore Forest");
            Console.WriteLine("2. Explore Cave");
            Console.WriteLine("3. Visit Village");
            Console.WriteLine("4. View Inventory");
            Console.WriteLine("5. View Player Status");
            Console.WriteLine("6. Quest Journal");
            Console.WriteLine("7. View Game Zones");
            Console.WriteLine("8. Explore Ancient Ruins");
            Console.WriteLine("9. Open Locked Gate");
            Console.WriteLine("10. Fight Tiger in Forest");
            Console.WriteLine("11. Enter Lost Temple");
            Console.WriteLine("12. Exit Game");
            Console.Write("Choose an option: ");

            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    ExploreLocation(
                        "Forest", 1, player,
                        ref explorationTurns,
                        visitedLocations,
                        ref nextInventoryId,
                        penaltyMessages);
                    break;

                case 2:
                    ExploreLocation(
                        "Cave", 2, player,
                        ref explorationTurns,
                        visitedLocations,
                        ref nextInventoryId,
                        penaltyMessages);
                    break;

                case 3:
                    VisitVillage(player, ref nextInventoryId);
                    break;

                case 4:
                    DisplayInventory(player);
                    break;

                case 5:
                    DisplayStatus(player, visitedLocations, explorationTurns);
                    break;

                case 6:
                   QuestMenu.Run(player);
                   break;

                case 7:
                   player.ZoneManager.DisplayZones();
                   break;

                case 8:
                    AncientRuinsService.Run(player);
                    break;

                case 9:
                    LockedGateService.Run(player);
                    break;

                case 10:
                    ForestEncounterService.Run(player);
                    break;

                case 11:
                    LostTempleService.Run(player);
                    break;

                case 12:
                    Console.WriteLine("Thanks for playing QUESTHUB!");
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Please choose 1 to 12.");
                    break;
            }

            if (isRunning)
            {
                CheckGameEnd(
                    player, visitedLocations,
                    explorationTurns, ref isRunning);
            }
        }
    }

    // Ranger receives a 10% exploration reward bonus.
    static decimal GetExplorationReward(Player player, decimal baseReward)
    {
        if (player.CharacterType == CharacterType.Ranger)
            return Math.Round(baseReward * 1.10m, 2);

        return baseReward;
    }

    // Forest and Cave exploration.
    static void ExploreLocation(
        string location,
        int locationNumber,
        Player player,
        ref int explorationTurns,
        HashSet<string> visitedLocations,
        ref int nextInventoryId,
        string[] penaltyMessages)
    {
        Console.WriteLine($"\nYou are exploring the {location}!");

        int randomNumber = Random.Shared.Next(1, 101);

        Console.WriteLine($"Random number: {randomNumber}");

        explorationTurns++;
        visitedLocations.Add(location);

        // Keep Week 1 and Week 2 location tracking synchronized.
        player.ZoneManager.VisitZone(location);

        bool isMatching =
            (locationNumber == 1 && randomNumber % 2 != 0) ||
            (locationNumber == 2 && randomNumber % 2 == 0);

        if (isMatching)
        {
            decimal baseReward;

            if (locationNumber == 1)
            {
                baseReward = 5.00m;
                Console.WriteLine("The number is odd and matches the Forest!");
            }
            else
            {
                baseReward = 10.00m;
                Console.WriteLine("The number is even and matches the Cave!");
            }

            decimal reward = GetExplorationReward(player, baseReward);
            player.EarnCoins(reward);

            Console.WriteLine($"You gained {reward:F2} coins.");
        }
        else
        {
            decimal penalty = Math.Min(5m, player.Coins);

            if (penalty > 0)
                player.SpendCoins(penalty);

            Console.WriteLine($"You lost {penalty:F2} coins.");
            Console.WriteLine("The number does not match the location!");

            int messageIndex = Random.Shared.Next(penaltyMessages.Length);
            Console.WriteLine(penaltyMessages[messageIndex]);
        }

        // Bonus Pouch.
        if (randomNumber == 25 || randomNumber == 50 ||
            randomNumber == 75 || randomNumber == 100)
        {
            Console.WriteLine("\nCongratulations! You found a Bonus Pouch!");

            int guess;

            while (true)
            {
                Console.Write("Guess a number between 1 and 100: ");
                string guessInput = Console.ReadLine() ?? "";

                if (int.TryParse(guessInput, out guess) &&
                    guess >= 1 && guess <= 100)
                {
                    break;
                }

                Console.WriteLine("Please enter a number between 1 and 100.");
            }

            if (Math.Abs(guess - randomNumber) <= 10)
            {
                decimal bonusReward = GetExplorationReward(player, 20.00m);
                player.EarnCoins(bonusReward);

                Console.WriteLine($"Correct! You earned {bonusReward:F2} bonus coins.");
            }
            else
            {
                Console.WriteLine($"Sorry! The correct number was {randomNumber}.");
                Console.WriteLine("No bonus coins awarded.");
            }
        }

        // Discover the Temple Key in the Cave when Quest 2 is active.
        if (locationNumber == 2 && isMatching)
        {
            Quest? keyQuest = player.QuestJournal.FindQuest(2);

            if (keyQuest != null &&
                keyQuest.Status == QuestStatus.InProgress)
            {
                if (player.Inventory.FindByName("Temple Key") == null)
                {
                    Console.WriteLine("\nYou discovered an ancient Temple Key!");

                    Item templeKey = new TempleKeyItem(nextInventoryId++);

                    player.Inventory.AddItem(templeKey);

                    Console.WriteLine("Temple Key added to your inventory!");

                    player.QuestJournal.CompleteQuest(
                        2,
                        DateTime.Now,
                        player);
                }
                else
                {
                    Console.WriteLine("You already have the Temple Key.");
                }
            }
        }

        Console.WriteLine("\nUpdated Player Status");
        Console.WriteLine($"Health: {player.Health}");
        Console.WriteLine($"Coins: {player.Coins:F2}");
        Console.WriteLine($"Exploration turns: {explorationTurns}");
        Console.WriteLine($"Unique locations visited: {player.ZoneManager.VisitedZoneCount}");
    }

    // Village shopping.
    static void VisitVillage(Player player, ref int nextInventoryId)
    {
        Console.WriteLine("\nYou arrived at the Village!");

        decimal entryFee = 5.00m;

        if (!player.SpendCoins(entryFee))
        {
            Console.WriteLine("You don't have enough coins to enter the Village.");
            return;
        }

        Console.WriteLine("Village entry fee paid: 5.00 coins");

        Dictionary<string, decimal> shopCatalogue = new Dictionary<string, decimal>
        {
            { "Food", 2.00m },
            { "Healing Potion", 5.00m },
            { "Basic Armor", 8.00m },
            { "Advanced Armor", 15.00m },
            { "Warrior Sword", 12.00m },
            { "Ranger Bow", 12.00m }
        };

        int marketChoice = Random.Shared.Next(1, 4);
        decimal priceMultiplier;
        string marketCondition;

        switch (marketChoice)
        {
            case 1:
                priceMultiplier = 1.00m;
                marketCondition = "Normal prices";
                break;
            case 2:
                priceMultiplier = 0.90m;
                marketCondition = "Festival discount - 10% off";
                break;
            default:
                priceMultiplier = 1.10m;
                marketCondition = "High-demand season - 10% increase";
                break;
        }

        Dictionary<string, decimal> adjustedPrices = new Dictionary<string, decimal>();

        foreach (KeyValuePair<string, decimal> item in shopCatalogue)
        {
            adjustedPrices[item.Key] = Math.Round(item.Value * priceMultiplier, 2);
        }

        Console.WriteLine($"\nToday's Market Condition: {marketCondition}");

        foreach (KeyValuePair<string, decimal> item in adjustedPrices)
        {
            Console.WriteLine($"{item.Key}: {item.Value:F2} coins");
        }

        bool shopping = true;

        while (shopping)
        {
            Console.WriteLine("\n========== VILLAGE SHOP ==========");
            Console.WriteLine("1. Buy Food");
            Console.WriteLine("2. Buy Healing Potion");
            Console.WriteLine("3. Buy Basic Armor");
            Console.WriteLine("4. Buy Advanced Armor");
            Console.WriteLine("5. Buy Warrior Sword");
            Console.WriteLine("6. Buy Ranger Bow");
            Console.WriteLine("7. Leave Village");
            Console.WriteLine($"Your coins: {player.Coins:F2}");
            Console.Write("Choose an option: ");

            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out int choice) || choice < 1 || choice > 7)
            {
                Console.WriteLine("Invalid choice.");
                continue;
            }

            if (choice == 7)
            {
                shopping = false;
                Console.WriteLine("You left the Village.");
                continue;
            }

            string[] itemNames =
            {
                "Food",
                "Healing Potion",
                "Basic Armor",
                "Advanced Armor",
                "Warrior Sword",
                "Ranger Bow"
            };

            string itemName = itemNames[choice - 1];

            Console.Write("Enter quantity: ");

            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Enter a positive quantity.");
                continue;
            }

            bool isEquipment = choice >= 3;

            if (isEquipment && quantity != 1)
            {
                Console.WriteLine("Equipment can only be purchased one at a time.");
                continue;
            }

            decimal selectedPrice = adjustedPrices[itemName];
            decimal totalCost = Math.Round(selectedPrice * quantity, 2);

            if (player.Coins < totalCost)
            {
                Console.WriteLine("You don't have enough coins.");
                continue;
            }

            int newItemId = nextInventoryId++;
            Item newItem;

            switch (itemName)
            {
                case "Food":
                    newItem = new FoodItem(newItemId, quantity);
                    break;
                case "Healing Potion":
                    newItem = new HealingPotionItem(newItemId, quantity);
                    break;
                case "Basic Armor":
                    newItem = new ArmorItem(newItemId, itemName, 1, 5);
                    break;
                case "Advanced Armor":
                    newItem = new ArmorItem(newItemId, itemName, 1, 10);
                    break;
                case "Warrior Sword":
                    newItem = new WeaponItem(newItemId, itemName, 1, 10);
                    break;
                default:
                    newItem = new WeaponItem(newItemId, itemName, 1, 8);
                    break;
            }

            player.SpendCoins(totalCost);
            player.Inventory.AddItem(newItem);

            Console.WriteLine("\n========== PURCHASE RECEIPT ==========");
            Console.WriteLine($"Item ID: {newItem.Id}");
            Console.WriteLine($"Item: {newItem.Name}");
            Console.WriteLine($"Quantity: {quantity}");
            Console.WriteLine($"Total cost: {totalCost:F2}");
            Console.WriteLine($"Remaining coins: {player.Coins:F2}");
            Console.WriteLine("Purchase successful!");
        }
    }


    // Display inventory and manage equipment.
    static void DisplayInventory(Player player)
    {
        bool inventoryMenu = true;

        while (inventoryMenu)
        {
            Console.WriteLine("\n========== YOUR INVENTORY ==========");

            if (player.Inventory.Items.Count == 0)
            {
                Console.WriteLine("Your inventory is empty.");
            }
            else
            {
                foreach (Item item in player.Inventory.Items)
                {
                    Console.WriteLine(
                        $"ID: {item.Id} | Name: {item.Name} | Quantity: {item.Quantity}");
                }
            }

            Console.WriteLine("\n========== EQUIPPED ITEMS ==========");
            Console.WriteLine($"Armor: {player.Equipment.EquippedArmor?.Name ?? "None"}");
            Console.WriteLine($"Weapon: {player.Equipment.EquippedWeapon?.Name ?? "None"}");

            Console.WriteLine("\n1. Search Item");
            Console.WriteLine("2. Use Item");
            Console.WriteLine("3. Equip Item");
            Console.WriteLine("4. Unequip Armor");
            Console.WriteLine("5. Unequip Weapon");
            Console.WriteLine("6. Return to Main Menu");
            Console.Write("Choose an option: ");

            string input = Console.ReadLine() ?? "";

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    SearchInventory(player.Inventory);
                    break;
                case 2:
                    UseItem(player.Inventory, player);
                    break;
                case 3:
                    EquipInventoryItem(player);
                    break;
                case 4:
                    if (player.UnequipItem(EquipmentSlot.Armor))
                        Console.WriteLine("Armor returned to inventory.");
                    else
                        Console.WriteLine("No armor is currently equipped.");
                    break;
                case 5:
                    if (player.UnequipItem(EquipmentSlot.Weapon))
                        Console.WriteLine("Weapon returned to inventory.");
                    else
                        Console.WriteLine("No weapon is currently equipped.");
                    break;
                case 6:
                    inventoryMenu = false;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    // Equip an item after checking that it is in the player's inventory.
    static void EquipInventoryItem(Player player)
    {
        Console.Write("Enter the ID of the equipment to equip: ");

        if (!int.TryParse(Console.ReadLine(), out int itemId))
        {
            Console.WriteLine("Invalid item ID.");
            return;
        }

        Item? item = player.Inventory.FindById(itemId);

        if (item == null)
        {
            Console.WriteLine("You don't own an item with that ID.");
            return;
        }

        if (item is not EquipmentItem)
        {
            Console.WriteLine("This item is not equipment.");
            return;
        }

        if (player.EquipItem(itemId))
            Console.WriteLine($"{item.Name} equipped successfully!");
        else
            Console.WriteLine("Could not equip this item.");
    }


    // Search inventory by ID or name.
    static void SearchInventory(Inventory inventory)
    {
        Console.Write("\nEnter item ID or item name to search: ");
        string searchInput = Console.ReadLine() ?? "";

        Item? foundItem;

        if (int.TryParse(searchInput, out int searchId))
            foundItem = inventory.FindById(searchId);
        else
            foundItem = inventory.FindByName(searchInput.Trim());

        if (foundItem != null)
        {
            Console.WriteLine(
                $"Found: ID {foundItem.Id}, {foundItem.Name}, Quantity {foundItem.Quantity}");
        }
        else
        {
            Console.WriteLine("Item not found in your inventory.");
        }
    }

    // Use items through the IUsable interface.
    static void UseItem(Inventory inventory, Player player)
    {
        Console.Write("\nEnter the ID of the item you want to use: ");
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int itemId))
        {
            Console.WriteLine("Please enter a valid item ID.");
            return;
        }

        Item? selectedItem = inventory.FindById(itemId);

        if (selectedItem == null)
        {
            Console.WriteLine("You don't own an item with that ID.");
            return;
        }

        if (selectedItem is not IUsable usableItem)
        {
            Console.WriteLine("This item cannot be used.");
            return;
        }

        int previousHealth = player.Health;
        string usedItemName = selectedItem.Name;

        // The item's own class decides how it is used.
        bool usedSuccessfully = usableItem.Use(player);

        if (!usedSuccessfully)
        {
            Console.WriteLine("Your health is already full. You cannot use this item.");
            return;
        }

        // Remove one item only after successful use.
        inventory.RemoveQuantity(selectedItem.Id, 1);

        Console.WriteLine($"\nYou used one {usedItemName}.");
        Console.WriteLine($"Health restored: {player.Health - previousHealth}");
        Console.WriteLine($"Current health: {player.Health}");

        Item? remainingItem = inventory.FindById(itemId);

        if (remainingItem == null)
            Console.WriteLine("This item has been removed from your inventory.");
        else
            Console.WriteLine($"Remaining quantity: {remainingItem.Quantity}");
    }

    // Display player status.
    static void DisplayStatus(
        Player player,
        HashSet<string> visitedLocations,
        int explorationTurns)
    {
        Console.WriteLine("\n========== PLAYER STATUS ==========");
        Console.WriteLine($"Player: {player.Name}");
        Console.WriteLine($"Character: {player.CharacterType}");
        Console.WriteLine($"Level: {player.Level}");
        Console.WriteLine($"Experience: {player.Experience}");
        Console.WriteLine($"Health: {player.Health}/{player.MaxHealth}");
        Console.WriteLine($"Coins: {player.Coins:F2}");
        Console.WriteLine($"Inventory items: {player.Inventory.GetTotalQuantity()}");
        Console.WriteLine($"Unique locations visited: {player.ZoneManager.VisitedZoneCount}");
        Console.WriteLine($"Exploration turns: {explorationTurns}");
    }

    // Check victory and defeat.
    static void CheckGameEnd(
        Player player,
        HashSet<string> visitedLocations,
        int explorationTurns,
        ref bool isRunning)
    {
        if (player.Health <= 0)
        {
            Console.WriteLine("\n========== GAME OVER ==========");
            Console.WriteLine("You have been defeated!");
        }
        else if (player.HasFoundFinalTreasure)
        {
            Console.WriteLine("\n========== QUESTHUB COMPLETED ==========");
            Console.WriteLine("Congratulations! You defeated the Temple Guardian and claimed the final treasure!");
        }
        else
        {
            return;
        }

        DisplayStatus(player, visitedLocations, explorationTurns);

        Console.WriteLine("\nThank you for playing QuestHub!");
        isRunning = false;
    }
}

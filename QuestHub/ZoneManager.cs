
using System;
using System.Collections.Generic;
using System.Linq;

class ZoneManager
{
    private readonly List<GameZone> zones = new List<GameZone>();

    public IReadOnlyList<GameZone> Zones => zones.AsReadOnly();

    public int VisitedZoneCount =>
        zones.Count(zone => zone.IsVisited);

    public ZoneManager()
    {
        zones.Add(new GameZone(
            "Forest",
            "A forest filled with dangers and enemies.",
            true));

        zones.Add(new GameZone(
            "Cave",
            "A dark cave containing hidden items.",
            true));

        zones.Add(new GameZone(
            "Ancient Ruins",
            "Ancient ruins containing a mysterious clue.",
            true));

        zones.Add(new GameZone(
            "Locked Gate",
            "A gate that requires the Temple Key.",
            false));

        zones.Add(new GameZone(
            "Lost Temple",
            "A hidden temple protected by a powerful Guardian.",
            false));
    }

    public GameZone? FindZone(string name)
    {
        return zones.Find(zone =>
            zone.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public bool VisitZone(string name)
    {
        GameZone? zone = FindZone(name);

        if (zone == null)
        {
            Console.WriteLine("Zone not found.");
            return false;
        }

        if (!zone.Visit())
        {
            Console.WriteLine($"{zone.Name} is locked!");
            return false;
        }

        Console.WriteLine($"You entered {zone.Name}!");
        Console.WriteLine(zone.Description);

        return true;
    }

    public bool UnlockZone(string name)
    {
        GameZone? zone = FindZone(name);

        if (zone == null)
            return false;

        zone.Unlock();

        Console.WriteLine($"{zone.Name} has been unlocked!");
        return true;
    }

    public void DisplayZones()
    {
        Console.WriteLine("\n========== GAME ZONES ==========");

        foreach (GameZone zone in zones)
        {
            string status = zone.IsUnlocked ? "Unlocked" : "Locked";
            string visited = zone.IsVisited ? "Visited" : "Not Visited";

            Console.WriteLine(
                $"{zone.Name} | {status} | {visited}");
        }
    }
}

using System;
using System.Collections.Generic;

class Kobold
{
    // Character stats 
    public string Name;
    public int Health;
    public int Shinies;
    public int DirtBottles;
    
    // Inventory system 
    public List<string> Inventory;
    public Dictionary<string, int> ItemCounts;

    public Kobold(string name)
    {
        Name = name;
        Health = 8;
        Shinies = 0;
        DirtBottles = 0;
        
        // Inventory as a List
        Inventory = new List<string>();
        
        // Item counts as a Dictionary
        ItemCounts = new Dictionary<string, int>();
        ItemCounts["shinies"] = 0;
        ItemCounts["dirt_bottles"] = 0;
        ItemCounts["lockpicks"] = 0;
    }

    // Method to add items to inventory (USE LOOP)
    public void AddItem(string item, int count)
    {
        // Loop to add multiple items
        for (int i = 0; i < count; i++)
        {
            Inventory.Add(item);
        }

        // Update dictionary counter
        // Check to see if item already exists dictionary
        if (ItemCounts.ContainsKey(item))
        {
            // Item exists, so add to the count
            ItemCounts[item] += count;
        }
        else
        {
            // Item is new, thus create a new entry
            ItemCounts[item] = count;
        }

        Console.WriteLine("✨ Added " + count + "x " + item + " to inventory!");
    }

    // Check if player has an item
    public bool HasItem(string item)
    {
        // First check if the item exists in our dictionary
        if (ItemCounts.ContainsKey(item))
        {
            // Check if we have more than 0 of that item
            if (ItemCounts[item] > 0)
            {
                return true;
            }
        }
        // If we end up here, item doesn'tt exist or we have 0
        return false;
    }

    // Use an item from inventory
    public bool UseItem(string item)
    {
        if (HasItem(item))
        {
            ItemCounts[item]--;
            Inventory.Remove(item);
            return true;
        }
        return false;
    }

    // Throw dirt bottle
    public bool ThrowDirt(string target)
    {
        if (ItemCounts["dirt_bottles"] > 0)
        {
            Console.WriteLine("\n" + Name + " throws a bottle of rare dirt at " + target + "'s face!");
            Console.WriteLine("💥 Direct hit! " + target + " is temporarily blinded!");
            
            UseItem("dirt_bottles");
            DirtBottles--;
            
            Console.WriteLine("(Dirt bottles remaining: " + DirtBottles + ")");
            return true;
        }
        else
        {
            Console.WriteLine("\n" + Name + " reaches for a dirt bottle but...");
            Console.WriteLine("You're all out! You'll have to think of something else!");
            return false;
        }
    }

    // Steal shiny items 
    public void Steal(string item)
    {
        Console.WriteLine("\n✨ " + Name + " swiftly grabs the " + item + "!");
        Shinies++;
        ItemCounts["shinies"]++;
        Console.WriteLine("(Total shinies collected: " + Shinies + ")");
    }

    // Use lockpicks
    public bool UseLockpicks()
    {
        if (HasItem("lockpicks"))
        {
            Console.WriteLine("\n" + Name + " pulls out the lockpicks...");
            Console.WriteLine("*click* *click* *click*");
            Console.WriteLine("The lock opens smoothly! (Lockpicks are so useful!)");
            return true;
        }
        return false;
    }

    // Stare at shinies
    public void Stare()
    {
        Console.WriteLine(Name + " stares intensely at the shiny object...");
        Console.WriteLine("\"...\"");
    }

    // Display full inventory
    public void DisplayInventory()
    {
        Console.WriteLine("\n╔═══════════════════════════════════════╗");
        Console.WriteLine("║         " + Name.ToUpper() + "'S INVENTORY           ║");
        Console.WriteLine("╚═══════════════════════════════════════╝");
        
        Console.WriteLine("Items carried:");
        
        // Loop through dictionary to display items
        foreach (KeyValuePair<string, int> item in ItemCounts)
        {
            if (item.Value > 0)
            {
                Console.WriteLine("  • " + item.Key + ": " + item.Value);
            }
        }
        
        if (Inventory.Count == 0)
        {
            Console.WriteLine("  (Empty - except for dreams of shinies!)");
        }
        
        Console.WriteLine();
    }

    // Display current status 
    public void DisplayStatus()
    {
        Console.WriteLine("\n╔═══════════════════════════════════════╗");
        Console.WriteLine("║         " + Name.ToUpper() + "'S STATUS               ║");
        Console.WriteLine("╚═══════════════════════════════════════╝");
        Console.WriteLine("Health: " + Health + "/8");
        Console.WriteLine("Shinies Collected: " + Shinies);
        Console.WriteLine("Dirt Bottles: " + DirtBottles);
        
        // Show health bar with loop
        Console.Write("Health Bar: [");
        for (int i = 0; i < 8; i++)
        {
            if (i < Health)
            {
                Console.Write("█");
            }
            else
            {
                Console.Write("░");
            }
        }
        Console.WriteLine("]");
        Console.WriteLine();
    }

    // Take damage 
    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0) Health = 0;
        
        Console.WriteLine("\n💔 " + Name + " takes " + damage + " damage!");
        Console.WriteLine("Current health: " + Health + "/8");
        
        // Health-based reactions
        if (Health <= 2)
        {
            Console.WriteLine(Name + " is badly hurt and considering life choices...");
        }
        else if (Health <= 5)
        {
            Console.WriteLine(Name + " is getting worried but stays focused on the shinies!");
        }
    }

    // Heal
    public void Heal(int amount)
    {
        Health += amount;
        if (Health > 8) Health = 8;
        
        Console.WriteLine("\n💚 " + Name + " recovers " + amount + " health!");
        Console.WriteLine("Current health: " + Health + "/8");
    }
}
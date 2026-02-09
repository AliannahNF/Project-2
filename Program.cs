using System; 
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        bool playAgain = true;

        // Game loop
        while (playAgain)
        {
            // Welcome message
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("          🐉 NORI'S BIG SCORE 🐉          ");
            Console.WriteLine("╚═══════════════════════════════════════╝"); 
            Console.WriteLine("\nA Kobold's Quest for Jewels!\n");
            Console.WriteLine("Press Enter to begin...");
            Console.ReadLine();

            // Character creation
            Kobold nori = CreateCharachter();

            // Start the adventure 
            BeginAdventure(nori);

            // Ask to play again
            Console.WriteLine("\n\n═══════════════════════════════════════");
            Console.WriteLine("Would you like to play again? (yes/no): ");
            string again = Console.ReadLine().ToLower();
            playAgain = (again == "yes" || again == "y");
        }

        Console.WriteLine("\nThanks for playing Nori's Big Score!");
        Console.WriteLine("✨✨May your pockets always be full of riches!✨✨");
    }

    static Kobold CreateCharachter()
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("          CHARACTER CREATION"           );
        Console.WriteLine("═══════════════════════════════════════\n");

        Console.WriteLine("Hello traveler! You are Nori, a small Kobold with big ambitions!");
        Console.WriteLine("You have three defining charachteristics:");
        Console.WriteLine("- You are DRAWN to shinies (it's not your fault!)");
        Console.WriteLine("- You are IMPULSIVE (now why would you plan??)");
        Console.WriteLine("- You act FIRST, think NEVER (it's worked so far...)\n");

        // Create Nori
        Kobold nori = new Kobold("Nori");

        // Choose starting loadout (will affect gameplay!)
        Console.WriteLine("Before you begin your quest, it's important that you choose your loadout:\n");
        Console.WriteLine("1. AGRESSIVE - 3 Dirt Bottles (for throwing at enemies)");
        Console.WriteLine("2. SNEAKY - 1 Dirt Bottle + Lockpick (for silent entry)");
        Console.WriteLine("3. LUCKY - 1 Dirt Bottle + Lucky Coin (mysterious benefit3");
        Console.WriteLine("\nYour Choice (1-3): ");

        string loadout = Console.ReadLine();

        Console.WriteLine();

        if (loadout == "1")
        {
            nori.AddItem("dirt_bottles", 3);
            nori.DirtBottles = 3;
            Console.WriteLine("You chose AGGRESSIVE! Three dirt bottles acquired!");
            Console.WriteLine("Perfect for a direct approach!");
        }
        else if (loadout == "2")
        {
           nori.AddItem("dirt_bottles", 1);
            nori.DirtBottles = 1;
            nori.AddItem("lockpicks", 1);
            Console.WriteLine("You chose SNEAKY! Lockpicks acquired!");
            Console.WriteLine("Hooray! You can bypass locks now without triggering alarms!"); 
        }
        else
        {
           nori.AddItem("dirt_bottles", 1);
            nori.DirtBottles = 1;
            nori.AddItem("lucky_coin", 1);
            Console.WriteLine("You chose LUCKY! Lucky coin acquired!");
            Console.WriteLine("Oh my! Who knows what fortune it might bring?"); 
        }

        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();

        return nori;
    }
    static void BeginAdventure (Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("        THE ADVENTURE BEGINS"           );
        Console.WriteLine("═══════════════════════════════════════\n");

        nori.DisplayStatus();

        Console.WriteLine("You're wandering through a village when something catches your little eye:");
        Console.WriteLine("Oh! What's this? A fancy noble's carriage has stopped at the inn!\n");
        Console.WriteLine("From afar, you spot GLITTERING JEWELRY inside!");
        Console.WriteLine("✨ It's so shiny...so beautiful...and so YOURS! ✨\n");
        System.Threading.Thread.Sleep(2000);

        // First Choice
        Console.WriteLine("What do you do?");
        Console.WriteLine("1. Investigate immediately (you must have EVERYTHING!)");
        Console.WriteLine("2. Check your inventory first");
        Console.Write("\nYour choice: ");
        string choice1 = Console.ReadLine();

        if (choice1 == "2")
        {
            nori.DisplayInventory();
            Console.WriteLine("Okay, you've checked your gear. Time to move!\n");
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        PathInvestigateImmediately(nori);
    }

    static void PathInvestigateImmediately(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("You scurry towards the carriage, eyes fixed on the jewelry.");
        Console.WriteLine("The shinies are so close you can almost taste them!\n");
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("What do you do?");
        Console.WriteLine("1. Climb up the carriage right away");
        Console.WriteLine("2. Wait for the carriage door to open");
        Console.Write("\nYour choice: ");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            PathClimbCarriage(nori);
        }
        else
        {
            PathWaitForDoor(nori);
        }
    }

    static void PathClimbCarriage(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("You scramble up the side of the carriage!");
        Console.WriteLine("Your small size makes you quick and nimble.\n");
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("But wait! You hear heavy footsteps...");
        Console.WriteLine("A GUARD rounds the corner! Oh No!\n");
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("The guard spots movement on the carriage!");
        Console.WriteLine("'HEY! GET DOWN FROM THERE!'\n");

        // Check if player has dirt bottles
        if (nori.DirtBottles > 0)
        {
            Console.WriteLine("What do you do?");
            Console.WriteLine("1. Throw dirt bottle at guard");
            Console.WriteLine("2. Try to hide and slip inside quietly");
            Console.Write("\nYour choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                PathAttackGuard(nori);
            }
            else
            {
                PathSlipInside(nori);
            }
        }
        else
        {
            Console.WriteLine("Dang...you wish you had a dirt bottle to throw!");
            Console.WriteLine("You'll have to try hiding instead...\n");
            System.Threading.Thread.Sleep(1500);
            PathSlipInside(nori);
        }
    }

    static void PathAttackGuard(Kobold nori)
    {
        Console.Clear();
        
        bool success = nori.ThrowDirt("the guard");
        
        if (success)
        {
            Console.WriteLine();
            System.Threading.Thread.Sleep(1500);

            Console.WriteLine("While the guard stumbles around blindly, you jump into the carriage!");
            Console.WriteLine("SUCCESS! You snatch the glittering jewelry!");
            nori.Steal("jewelry box");
            Console.WriteLine();
            System.Threading.Thread.Sleep(1500);

            Console.WriteLine("You scramble out and RUN!");
            Console.WriteLine("The guard is still wiping dirt from his eyes as you disappear!\n");
            System.Threading.Thread.Sleep(1500);

            PathEscapeToForest(nori);
        }
        else
        {
            Console.WriteLine("Without those dirt bottles, you're caught!");
            nori.TakeDamage(3);
            EndingCaughtRedHanded(nori);
        }
    }

    static void PathEscapeToForest(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("You run and run until you reach the forest!");
        Console.WriteLine("Your little legs are tired, but you've escaped!");
        
        nori.DisplayStatus();
        
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("As you catch your breath, you notice something...");
        Console.WriteLine("There's a cave entrance partially hidden by vines!\n");
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("Do you investigate?");
        Console.WriteLine("1. Yes! That cave might have more treasures!");
        Console.WriteLine("2. Rest and recover health first");
        Console.Write("\nYour choice: ");
        string choice = Console.ReadLine();

        if (choice == "2")
        {
            Console.WriteLine("\nYou find some healing herbs and rest for a moment...");
            nori.Heal(2);
            System.Threading.Thread.Sleep(1500);
        }

        PathDiscoverCave(nori);
    }

    static void PathDiscoverCave(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("You push aside the vines and enter the cave...");
        System.Threading.Thread.Sleep(2000);

        Console.WriteLine("\nYour eyes go WIDE!");
        System.Threading.Thread.Sleep(1000);

        Console.WriteLine("\n✨✨ THE CAVE IS FILLED WITH NATURAL CRYSTALS! ✨✨");
        Console.WriteLine("They sparkle in every color of the rainbow!");
        Console.WriteLine("There are rare dirt deposits near the walls!");
        Console.WriteLine("This place is PERFECT!\n");

        // Treasure loop
        Console.WriteLine("You start collecting the crystals...");
        for (int i = 0; i < 5; i++)
        {
            nori.Steal("crystal");
            System.Threading.Thread.Sleep(300);
        }
        
        System.Threading.Thread.Sleep(1500);

        EndingShinyParadise(nori);
    }

    static void EndingShinyParadise(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("╔═══════════════════════════════════════╗");
        Console.WriteLine("               GOOD ENDING              ");
        Console.WriteLine("        🌟 NORI'S SHINY PARADISE 🌟      ");
        Console.WriteLine("╚═══════════════════════════════════════╝\n");

        nori.DisplayStatus();
        nori.DisplayInventory();

        Console.WriteLine("Nori found his perfect home - a cave filled with");
        Console.WriteLine("crystals, rare dirt samples, and stolen treasures.");
        Console.WriteLine();
        Console.WriteLine("He never has to deal with people again.");
        Console.WriteLine();
        Console.WriteLine("Sometimes adventurers try to explore his cave,");
        Console.WriteLine("but Nori throws dirt at them until they leave.");
        Console.WriteLine();
        Console.WriteLine("He lives happily ever after, hoarding shinies.");
        Console.WriteLine();
        Console.WriteLine("🐉 THE END 🐉");
    }

    static void PathSlipInside(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("You freeze perfectly still...");
        Console.WriteLine("The guard looks around suspiciously...");
        System.Threading.Thread.Sleep(2000);

        // Lucky coin gives advantage
        if (nori.HasItem("lucky_coin"))
        {
            Console.WriteLine("\nYour lucky coin seems to shimmer...");
            Console.WriteLine("The guard looks right past you!");
            System.Threading.Thread.Sleep(1500);
        }

        Console.WriteLine("\n'Hmm, must have been the wind,' he mutters.");
        Console.WriteLine("He walks away!\n");
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("SUCCESS! You're small enough to slip inside unnoticed!");
        Console.WriteLine("You find yourself in the way too fancy carriage interior.\n");
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("There! On the seat! A beautiful jewelry box!");
        Console.WriteLine("But... it's locked with MAGIC.\n");

        // Check for lockpicks
        if (nori.HasItem("lockpicks"))
        {
            Console.WriteLine("What do you do?");
            Console.WriteLine("1. Use your lockpicks to open it safely");
            Console.WriteLine("2. Force it open anyway (risky!)");
            Console.Write("\nYour choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                PathUseLockpicks(nori);
            }
            else
            {
                PathForceBox(nori);
            }
        }
        else
        {
            Console.WriteLine("You don't have lockpicks... you'll have to force it!\n");
            System.Threading.Thread.Sleep(1000);
            PathForceBox(nori);
        }
    }

    static void PathUseLockpicks(Kobold nori)
    {
        Console.Clear();
        
        bool success = nori.UseLockpicks();
        
        if (success)
        {
            Console.WriteLine("\nThe box opens silently!");
            Console.WriteLine("NO ALARMS! Perfect!\n");
            System.Threading.Thread.Sleep(1500);

            Console.WriteLine("✨ SO MANY RICHES! ✨");
            Console.WriteLine("You only take the best pieces...\n");
            
            // Loop to steal multiple items
            for (int i = 0; i < 3; i++)
            {
                nori.Steal("jewel");
                System.Threading.Thread.Sleep(500);
            }

            Console.WriteLine("\nYou escape cleanly!");
            System.Threading.Thread.Sleep(1500);
            
            PathBecameLegendary(nori);
        }
    }

    static void PathForceBox(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("You grab the jewelry box and start prying at it!");
        Console.WriteLine("The magic runes begin to glow...");
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("\n⚠️ ALARM SPELL ACTIVATED! ⚠️");
        Console.WriteLine("Loud magical bells ring out!");
        Console.WriteLine("\nYou hear guards shouting!");
        
        nori.TakeDamage(1); // Panic causes stress damage
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("\nYou grab whatever jewelry spilled out and RUN!");
        nori.Steal("some jewelry");
        System.Threading.Thread.Sleep(1000);

        PathChasedByGuards(nori);
    }

    static void PathChasedByGuards(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("You dash through the streets!");
        Console.WriteLine("The guards are right behind you!");
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("You turn a corner and...");
        Console.WriteLine("DEAD END! An alley with no exit!");
        Console.WriteLine();
        Console.WriteLine("The guards corner you, weapons drawn.\n");
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("'Hand over the stolen goods, you little theif!'");
        Console.WriteLine();

        // Check if player has dirt bottles left
        if (nori.DirtBottles > 0)
        {
            Console.WriteLine("What do you do?");
            Console.WriteLine("1. Refuse and fight! (Throw remaining dirt bottles)");
            Console.WriteLine("2. Surrender");
            Console.Write("\nYour choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                PathFightGuards(nori);
            }
            else
            {
                EndingCaughtRedHanded(nori);
            }
        }
        else
        {
            Console.WriteLine("You have no dirt bottles left to defend yourself...");
            System.Threading.Thread.Sleep(1500);
            EndingCaughtRedHanded(nori);
        }
    }

    static void PathFightGuards(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("'NEVER! THESE ARE MINE!'");
        Console.WriteLine();
        
        // Combat loop - uses remaining dirt bottles
        int guardsLeft = 3;
        
        while (nori.DirtBottles > 0 && guardsLeft > 0)
        {
            Console.WriteLine("Guards remaining: " + guardsLeft);
            nori.DisplayStatus();
            
            Console.WriteLine("\nThrow dirt bottle? (yes/no): ");
            string throw_choice = Console.ReadLine();
            
            if (throw_choice == "yes" || throw_choice == "y")
            {
                nori.ThrowDirt("guard");
                guardsLeft--;
                Console.WriteLine("Guards remaining: " + guardsLeft);
                System.Threading.Thread.Sleep(1000);
            }
            else
            {
                break;
            }
        }
        
        if (guardsLeft == 0)
        {
            Console.WriteLine("\nAll guards are blinded! You escape!");
            PathEscapeToForest(nori);
        }
        else
        {
            Console.WriteLine("\nYou're out of dirt bottles!");
            Console.WriteLine("The remaining guards capture you...");
            nori.TakeDamage(2);
            EndingCaughtRedHanded(nori);
        }
    }

    static void EndingCaughtRedHanded(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("╔═══════════════════════════════════════╗");
        Console.WriteLine("                BAD ENDING               ");
        Console.WriteLine("          ⛓️ CAUGHT RED-HANDED ⛓️         ");
        Console.WriteLine("╚═══════════════════════════════════════╝\n");

        nori.DisplayStatus();

        Console.WriteLine("Nori was arrested and thrown in the dungeon.");
        Console.WriteLine("His stolen jewelry was confiscated.");
        Console.WriteLine();
        Console.WriteLine("He spends his days plotting revenge and");
        Console.WriteLine("collecting interesting dungeon mold samples.");
        Console.WriteLine();
        Console.WriteLine("At least the prison bars are shiny...");
        Console.WriteLine();
        Console.WriteLine("💀 GAME OVER 💀");
    }

    static void PathWaitForDoor(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("You crouch in the shadows and wait...");
        Console.WriteLine("Your eyes never leave the prizes inside.");
        System.Threading.Thread.Sleep(2000);

        Console.WriteLine("\nThe carriage door opens!");
        Console.WriteLine("A noble steps out, stretching after the long ride.");
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("Your breath catches...");
        Console.WriteLine("💎 The noble is wearing a HUGE DIAMOND NECKLACE! 💎");
        Console.WriteLine("It catches the sunlight and sparkles oh so nicely!");
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("What do you do?");
        Console.WriteLine("1. Stare at it intensely");
        Console.WriteLine("2. Snatch it and run!");
        Console.Write("\nYour choice: ");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            PathStareAtNoble(nori);
        }
        else
        {
            PathSnatchNecklace(nori);
        }
    }

    static void PathStareAtNoble(Kobold nori)
    {
        Console.Clear();
        nori.Stare();
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Noble noble = new Noble("Lord Silverton", "diamond necklace");
        
        Console.WriteLine("The noble notices you staring.");
        noble.Speak("Can I help you, little one?");
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("You continue staring...");
        Console.WriteLine("'...'");
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("Finally, you speak:");
        Console.WriteLine("'...Shiny.'");
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("The noble chuckles, amused.");
        noble.Speak("You have an eye for quality little one! Here, take this copper coin.");
        Console.WriteLine();

        Console.WriteLine("What do you do?");
        Console.WriteLine("1. Take coin, then steal necklace anyway");
        Console.WriteLine("2. Just take the coin politely");
        Console.Write("\nYour choice: ");
        string choice = Console.ReadLine();

        PathBoldTheft(nori, noble);
    }

    static void PathBoldTheft(Kobold nori, Noble noble)
    {
        Console.Clear();
        Console.WriteLine("You take the copper coin...");
        Console.WriteLine("Then in a flash, you leap for the diamond necklace!");
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("\nBut the noble is surprisingly fast!");
        noble.GrabTail();
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        noble.Speak("You're a bold little thief!");
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        EndingAlmostGotAway(nori, noble);
    }

    static void EndingAlmostGotAway(Kobold nori, Noble noble)
    {
        Console.Clear();
        Console.WriteLine("╔═══════════════════════════════════════╗");
        Console.WriteLine("           BITTERSWEET ENDING            ");
        Console.WriteLine("          💔 ALMOST GOT AWAY 💔           ");
        Console.WriteLine("╚═══════════════════════════════════════╝\n");

        Console.WriteLine("The noble laughs heartily at your stupididy.");
        Console.WriteLine("He takes back the necklace but lets you keep the coin.");
        nori.AddItem("copper_coin", 1);
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        noble.OfferJob();
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("Nori didn't get the big score, but the");
        Console.WriteLine("noble was impressed by his boldness.");
        Console.WriteLine();
        Console.WriteLine("They offered Nori a job as a 'security tester'");
        Console.WriteLine("to find weaknesses in their estate.");
        Console.WriteLine();
        Console.WriteLine("Nori gets to legally 'steal' things now! Hooray!");
        Console.WriteLine("He's suspicious they're tricking him, but");
        Console.WriteLine("the pay is good, and there are lots of jewels.");
        Console.WriteLine();
        
        nori.DisplayInventory();
        
        Console.WriteLine("🐉 THE END 🐉");
    }

    static void PathSnatchNecklace(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("You don't hesitate!");
        Console.WriteLine("Your impulsive nature takes over!");
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("You LEAP through the air like a tiny dragon!");
        Console.WriteLine("Your claws snag the diamond necklace!");
        nori.Steal("DIAMOND NECKLACE");
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("The noble shouts in surprise!");
        Console.WriteLine("But you're already running!");
        Console.WriteLine();
        Console.WriteLine("Your small size makes you incredibly fast!");
        Console.WriteLine("You dart between people's legs, under carts, through crowds!");
        System.Threading.Thread.Sleep(2000);

        Console.WriteLine("\nYou escape into the shadows!");
        Console.WriteLine("SUCCESS! You got away with the BIGGEST score of your life!");
        System.Threading.Thread.Sleep(1500);

        PathBecameLegendary(nori);
    }

    static void PathBecameLegendary(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("Days turn into weeks...");
        Console.WriteLine("You sell your treasures on the dark market.");
        Console.WriteLine("The price? ASTRONOMICAL!");
        Console.WriteLine();
        
        // Add wealth loop
        Console.WriteLine("You count your gold coins...");
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Bag " + i + ": 100 gold pieces!");
            nori.AddItem("gold_bag", 1);
            System.Threading.Thread.Sleep(300);
        }
        
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        Console.WriteLine("Word spreads about a tiny kobold thief");
        Console.WriteLine("who pulled off an impossible heist...");
        Console.WriteLine();
        System.Threading.Thread.Sleep(1500);

        EndingDiamondKobold(nori);
    }

    static void EndingDiamondKobold(Kobold nori)
    {
        Console.Clear();
        Console.WriteLine("╔═══════════════════════════════════════╗");
        Console.WriteLine("              TRUE ENDING!               ");
        Console.WriteLine("        💎 THE DIAMOND KOBOLD 💎          ");
        Console.WriteLine("╚═══════════════════════════════════════╝\n");

        nori.DisplayStatus();
        nori.DisplayInventory();

        Console.WriteLine("✨ CONGRATULATIONS! ✨");
        Console.WriteLine("You achieved the TRUE ENDING!");
        Console.WriteLine();

        Console.WriteLine("Nori's heist became legendary!");
        Console.WriteLine("The 'Diamond Kobold' is now famous (or infamous).");
        Console.WriteLine();
        Console.WriteLine("Nobles hire guards specifically to watch for him.");
        Console.WriteLine("But Nori always finds a way to steal their treasures.");
        Console.WriteLine();
        Console.WriteLine("He has a massive collection and lives in luxury.");
        Console.WriteLine("He still thinks everyone is against him, though.");
        Console.WriteLine();
        Console.WriteLine("'Old habits die hard.'");
        Console.WriteLine();
        Console.WriteLine("🐉 THE END 🐉");
    }

}


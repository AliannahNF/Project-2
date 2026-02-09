Nori's Big Score - Project README

## Initial Idea

When it came to the text adventure game, I knew I wanted to base the game 
around my DnD charchter, Nori, who is a Kobold. For context, a Kobold is a 
small reptilian humanoid creature. So, I thought it would be fun to fully 
flesh him out as a character and interpret how he'd behave when he went on a 
solo adventure. 

## Original Concept
- Simple branching story with like 2-3 endings
- text choices with if/else statements
- Did not think of how to include a changing integer, like an inventory system or health

## What Changed 
- Looking back on the rubric, I realised I needed loops, lists, or dictionaries. So I 
tried to include all three.
- Added an inventory system to keep track of the items Nori would stumble across.
- Added a health/stat tracker that checked the changing integers for the rubric
- Multiple starting loadouts that affect gameplay 

I'm glad I added these changes because I feel like it made the game way more complex, but also 
a lot more fun to play. 

⎯ ⎯ ⎯ 

## Troubleshooting 

Problem 1: Health bar not showing correctly 
Issue: My health bar loop kept ending up backwards. When I would run the game, it would show 
empty blocks when I had health and had not taken any damage. 

**What I tried:**
if (i > Health)  // This was backwards!
{
    Console.Write("█");
}
This was wrong - showed the opposite

**Solution: **
Changed it to 'i < Health' instead of 'i > Health'. Really simple to fix, but also really easy
for me to miss. Now it works correctly. 

Problem 2: Game closing too fast 
Issue: When I first ran the game, it was really difficult trying to read the text. What was happening 
is that after I would make a choice, the result would flash on screen and immediately close. 

**What I tried:**
- Added 'Console.ReadLine()' at the end 
- Added 'Thread.Sleep()' so I could get dramatic pauses 
- Added "Press Enter to continue..." prompts

**Solution: **
Using 'Console.ReadLine()' after each major section forced the player to press enter, so it 
kept the console open and gave them time to read.

⎯ ⎯ ⎯

## Future development ideas

Idea 1: More story paths - have like 10+ endings

Idea 2: More story paths in the beginning - this would go hand in hand with having more endings, but I would want to add more paths the player can choose from in the beginning, instead of having to interact somehow with the carriage

Idea 3: Shop system - being able to buy items with stolen gold

Idea 4: Companion character - another kobold/creature who helps you. Could be achievable through a specific path

Idea 5: Achievement system -  player can track what endings they've found



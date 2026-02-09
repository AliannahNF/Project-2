using System;

class Noble
{
    public string Name;
    public string Treasure;

    public Noble(string name, string treasure)
    {
        Name = name;
        Treasure = treasure;
    }

    public void Speak(string dialogue)
    {
        Console.WriteLine(Name + ": \"" + dialogue + "\"");
    }

    public void GrabTail()
    {
        Console.WriteLine(Name + " is surprisingly fast and grabs your tail!");
    }

    public void OfferJob()
    {
        Console.WriteLine(Name + " chuckles and looks impressed.");
        Console.WriteLine(Name + ": \"You're a bold little thief! How about working for me instead?\"");
    }
}
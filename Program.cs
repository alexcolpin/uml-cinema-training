using System;

class Movie
{
    public string title;
    public int duration;

    public void Display()
    {
        Console.WriteLine(title + " - " + duration + " min");
    }
}
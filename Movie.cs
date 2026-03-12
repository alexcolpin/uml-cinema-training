using System;

class Movie
{
    private string title;
    private int duration;

    public void Display()
    {
        Console.WriteLine(title + " - " + duration + " min");
    }
}
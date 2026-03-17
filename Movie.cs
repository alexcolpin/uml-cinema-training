class Movie
{
    public string title;
    public int duration;

    public void Display()
    {
        Console.WriteLine("Titre: " + title);
        Console.WriteLine("Durée: " + duration + " min");
    }
}
using System;

class Program
{
    static void Main(string[] args)
    {
        Movie m = new Movie();
        m.title = "Inception";
        m.duration = 148;

        m.Display();

        Director d = new Director();

        d.firstName = "Christopher";
        d.lastName = "Nolan";

        Console.WriteLine(d.firstName + " " + d.lastName);
    }
}
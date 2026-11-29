using System;
using System.Collections.Generic;

class Player
{
    public string Id;
    public string Name;
    public int Score;

    public override bool Equals(object obj) => obj is Player p && p.Id == Id;
    public override int GetHashCode() => Id.GetHashCode();
}

class Program
{
    static void Main()
    {
        HashSet<Player> players = new HashSet<Player>();

        while (true)
        {
            Console.WriteLine("============TOURNAMENT RANKING MANAGEMENT SYSTEM============");
            Console.WriteLine("[1] REGISTER PARTICIPANT");
            Console.WriteLine("[2] SEARCH PARTICIPANT");
            Console.WriteLine("[3] DISPLAY ALL PARTICIPANT");
            Console.WriteLine("[4] DISPLAY TOP SCORER");
            Console.WriteLine("[5] EXIT");
            Console.Write("ENTER CHOICE:");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("ID: ");
                    string id = Console.ReadLine();
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Score: ");
                    int score = int.Parse(Console.ReadLine());
                    if (players.Add(new Player { Id = id, Name = name, Score = score }))
                        Console.WriteLine("Player added");
                    else
                        Console.WriteLine("I.D already exist");
                    break;

                case "2":
                    Console.Write("Enter Player ID: ");
                    string searchId = Console.ReadLine();
                    if (players.TryGetValue(new Player { Id = searchId }, out Player found))
                    {
                        Console.Write("Score: ");
                        found.Score += int.Parse(Console.ReadLine());
                        Console.WriteLine("Score updated!");
                    }
                    else
                    {
                        Console.WriteLine("Player not found.");
                    }
                    break;
                case "3":
                    Console.WriteLine("\n--- PLAYERS ---");
                    foreach (Player p in players)
                    {
                        Console.WriteLine($"ID: {p.Id} | Name: {p.Name} | Score: {p.Score}");
                    }
                    break;
                case "4":
                    if (players.Count == 0)
                    {
                        Console.WriteLine("No players added yet.");
                        break;
                    }
                    Player highest = null;
                    foreach (Player p in players)
                    {
                        if (highest == null || p.Score > highest.Score)
                        {
                            highest = p;
                        }
                    }
                    Console.WriteLine($"\nHighest Score: {highest.Name} (ID: {highest.Id}) with {highest.Score} points!");
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}

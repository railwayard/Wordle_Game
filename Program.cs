// Console.WriteLine("Hello, World!");



class Program
{
    static void Main()
    {
        while (true)
        {
            Game game = new Game();
            game.Start();

            Console.Write("\nPlay again? (y/n): ");
            string input = Console.ReadLine()?.ToLower() ?? "";
            if (input != "y")
                break;
        }
    }
}


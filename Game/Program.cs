using System;

namespace SpaceShooter
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SPACE SHOOTER ===");
            Console.WriteLine("Starting game...\n");

            using (Game game = new Game(1200, 900, "Space Shooter - OpenTK C#"))
            {
                game.Run();
            }

            Console.WriteLine("\nGame closed. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
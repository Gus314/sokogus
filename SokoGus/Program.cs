using SokoGus.Entities;
using SokoGus;
using SokoGus.Levels;

var originalForeground = Console.ForegroundColor;
var originalBackground = Console.BackgroundColor;

try
{

    // Get the board from a level builder
    var board = LevelBuilder.BuildLevel();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.BackgroundColor = ConsoleColor.Black;

    while (true)
    {
        while (Console.KeyAvailable)
            Console.ReadKey(false);

        Thread.Sleep(100);

        Console.SetCursorPosition(0, 0);
        MovementHandler.HandleMovement(board, Console.ReadKey(true).Key);
        board.Display();

        if (board.AreAllGoalsFilled())
        {
            Console.WriteLine("You win!");
            break;
        }
    }
}
finally
{
    Console.ForegroundColor = originalForeground;
    Console.BackgroundColor = originalBackground;
}


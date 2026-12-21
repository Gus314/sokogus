using SokoGus.Entities;
using SokoGus;
using SokoGus.Levels;


// Get the board from a level builder
var board = LevelBuilder.BuildLevel();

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


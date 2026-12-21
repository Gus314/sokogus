using SokoGus.Entities;
using SokoGus;
using SokoGus.Levels;

var originalForeground = Console.ForegroundColor;
var originalBackground = Console.BackgroundColor;

List<(int Frequency, int Duration)> introTune =
new()
{
   // Fast opening riff (C5 - E5 - G5 - E5)
   (523, 100),  // C5
    (659, 100),  // E5
    (784, 100),  // G5
    (659, 100),  // E5

    // Step up (F5 - A5 - G5)
    (698, 100),  // F5
    (880, 100),  // A5
    (784, 180),  // G5 (held slightly)

    // Cheesy final resolution (E5 - G5 - C6!)
    (659, 90),   // E5
    (784, 90),   // G5
    (1047, 320) // C6 (big finish)
};

try
{
    Sounds.Play(introTune);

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
            List<(int Frequency, int Duration)> victoryTune =
                new()
                {
                    // Classic opening triplet fanfare (G4 - C5 - E5)
                    (392, 110),  // G4
                    (523, 110),  // C5
                    (659, 110),  // E5

                    // Held triumph note + quick bounce (G5 - E5)
                    (784, 260),  // G5
                    (659, 120),  // E5

                    // Climbing victory finish (F5 - A5 - B5 - C6!)
                    (698, 110),  // F5
                    (880, 110),  // A5
                    (988, 110),  // B5
                    (1047, 450)  // C6 (grand finale)
                };
            Sounds.Play(victoryTune);
            Thread.Sleep(3000);
            break;
        }
    }
}
finally
{
    Console.ForegroundColor = originalForeground;
    Console.BackgroundColor = originalBackground;
}


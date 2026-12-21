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


    Console.ForegroundColor = ConsoleColor.Green;
    Console.BackgroundColor = ConsoleColor.Black;

    mainMenu();
    mainGameLoop();
}
finally
{
    Console.ForegroundColor = originalForeground;
    Console.BackgroundColor = originalBackground;
}

void mainMenu()
{
    Console.Clear();
    Console.WriteLine("Welcome to Surq!");
    Console.WriteLine("Press s at any time to skip to the next level.");
    Console.WriteLine("Press z to undo.");
    Console.WriteLine("Press r to restart the current level.");
    Console.WriteLine("Press q to quit the game.");
    Console.WriteLine("Press any key to start the game...");
    Thread.Sleep(1500);
    Console.ReadKey(true);
}

void mainGameLoop()
{
    while (LevelBuilder.CurrentLevelIndex() < LevelBuilder.LevelCount())
    {
        Console.Clear();
        Console.WriteLine($"Level {LevelBuilder.CurrentLevelIndex() + 1} of {LevelBuilder.LevelCount()}");
        List<(int Frequency, int Duration)> levelStart =
        new()
        {
        (523, 55),  // C5
        (659, 55),  // E5
        (784, 55),  // G5
        (1047, 95)  // C6
        };
        Sounds.Play(levelStart);
        Thread.Sleep(1000); // Give the player a moment to see the level info before starting

        // Get the board from a level builder
        var board = LevelBuilder.BuildLevel();
        Console.Clear();
        board.Display();

        while (true)
        {
            while (Console.KeyAvailable)
                Console.ReadKey(false);

            Thread.Sleep(100);

            Console.SetCursorPosition(0, 0);
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.S)
            {
                Console.Clear();
                break;
            }

            if (key == ConsoleKey.R)
            {
                LevelBuilder.SetCurrentLevel(LevelBuilder.CurrentLevelIndex() - 1);
                Console.Clear();
                break;
            }

            if (key == ConsoleKey.Q)
            {
                Environment.Exit(0);
            }

            MovementHandler.HandleMovement(board, key);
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
                Console.WriteLine("Well done, level completed!");
                Thread.Sleep(3000);
                break;
            }
        }
    }
    Console.WriteLine("Congratulations! You have won the game!");
    List<(int Frequency, int Duration)> gameWonTune =
    new(){
    // Grand opening fanfare (G4 - C5 - E5 - G5!)
    (392, 110),  // G4
    (523, 110),  // C5
    (659, 110),  // E5
    (784, 280),  // G5
    (659, 110),  // E5
    (784, 280),  // G5

    // Upbeat celebratory bridge (A5 - G5 - F5 - E5 - D5 - E5 - F5 - G5)
    (880, 110),  // A5
    (784, 110),  // G5
    (698, 110),  // F5
    (659, 110),  // E5
    (587, 110),  // D5
    (659, 110),  // E5
    (698, 110),  // F5
    (784, 200),  // G5

    // Big final cadence (A5 - B5 - C6!!)
    (880, 130),  // A5
    (988, 130),  // B5
    (1047, 550)  // C6 (huge triumphant hold)
    };
    Sounds.Play(gameWonTune);
    Thread.Sleep(3000);
    Environment.Exit(0);
}


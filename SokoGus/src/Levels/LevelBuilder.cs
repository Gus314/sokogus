// Class to initialise and build levels for the game

using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
namespace SokoGus.Levels;

public static class LevelBuilder
{
    private static List<string> levels = new List<string>()
    {
        Path.Combine(AppContext.BaseDirectory, "levels", "1.txt"),
        Path.Combine(AppContext.BaseDirectory, "levels", "2.txt"),
        Path.Combine(AppContext.BaseDirectory, "levels", "3.txt"),
        Path.Combine(AppContext.BaseDirectory, "levels", "4.txt")
    };

    private static LevelLoader loader = new LevelLoader();

    private static int currentLevelIndex = 0;

    public static int LevelCount()
    {
        return levels.Count;
    }

    public static void SetCurrentLevel(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < levels.Count)
            currentLevelIndex = levelIndex;
    }

    public static int CurrentLevelIndex()
    {
        return currentLevelIndex;
    }

    public static Board BuildLevel()
    {
        if (currentLevelIndex >= levels.Count)
            currentLevelIndex = 0;

        var board = loader.LoadLevel(levels[currentLevelIndex]);
        currentLevelIndex++;
        return board;
    }
}
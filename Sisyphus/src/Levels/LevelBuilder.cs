// Class to initialise and build levels for the game

using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
namespace Sisyphus.Levels;

public static class LevelBuilder
{

    private static List<string> levelPaths = GetLevelPaths();

    private static List<string> GetLevelPaths()
    {
        var result = new List<string>();

        int i = 1;
        while (true)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "levels", $"{i}.txt");
            if (!System.IO.File.Exists(path))
                break;
            result.Add(path);
            i++;
        }
        return result;
    }

    private static LevelLoader loader = new LevelLoader();

    private static int currentLevelIndex = 0;

    public static int LevelCount()
    {
        return levelPaths.Count;
    }

    public static void SetCurrentLevel(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < levelPaths.Count)
            currentLevelIndex = levelIndex;
    }

    public static int CurrentLevelIndex()
    {
        return currentLevelIndex;
    }

    public static Board BuildLevel()
    {
        if (currentLevelIndex >= levelPaths.Count)
            currentLevelIndex = 0;

        var board = loader.LoadLevel(levelPaths[currentLevelIndex]);
        currentLevelIndex++;
        return board;
    }
}
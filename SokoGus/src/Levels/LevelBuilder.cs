// Class to initialise and build levels for the game

using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
namespace SokoGus.Levels;

public static class LevelBuilder
{
    private static LevelLoader loader = new LevelLoader();
    public static Board BuildLevel()
    {

        return loader.LoadLevel("./levels/1.txt");
    }
}
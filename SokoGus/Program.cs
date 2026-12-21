using SadConsole;
using SadConsole.Configuration;
using SokoGus;

Settings.WindowTitle = "Surq";

try
{
    Builder.GetBuilder()
        .SetWindowSizeInCells(GameScreen.ScreenWidth, GameScreen.ScreenHeight)
        .SetStartingScreen<GameScreen>()
        .IsStartingScreenFocused(true)
        .ConfigureFonts(true)
        .Run();
}
finally
{
    Sounds.Shutdown();
}

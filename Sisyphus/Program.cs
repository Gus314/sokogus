using SadConsole;
using SadConsole.Configuration;
using Sisyphus;

Settings.WindowTitle = "Sisyphus";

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

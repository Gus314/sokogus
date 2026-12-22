using SadConsole;
using SadConsole.Input;
using Sisyphus.Levels;
using Sisyphus.Scenes;

namespace Sisyphus;

public sealed class GotoLevelScreen : GameScreenSurface
{
    public event Action? ContinueRequested;
    private int destinationLevel = 0;

    public void Load(int currentLevel)
    {
        destinationLevel = currentLevel;
        Draw();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Enter))
        {
            LevelBuilder.SetCurrentLevel(destinationLevel);
            SceneBuilder.SetCurrentScene(destinationLevel);
            ContinueRequested?.Invoke();
            return true;
        }
        if (keyboard.IsKeyPressed(Keys.Up))
        {
            destinationLevel++;
            if (destinationLevel >= LevelBuilder.LevelCount())
                destinationLevel = LevelBuilder.LevelCount() - 1;
            Draw();
            return true;
        }
        if (keyboard.IsKeyPressed(Keys.Down))
        {
            destinationLevel--;
            if (destinationLevel < 0)
                destinationLevel = 0;
            Draw();
            return true;
        }

        return base.ProcessKeyboard(keyboard);
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
        Draw();
    }

    private void Draw()
    {
        DrawTo(Surface, destinationLevel, LevelBuilder.LevelCount());
    }

    public static void DrawTo(ICellSurface surface, int destinationLevel, int levelCount)
    {
        ClearSurface(surface);

        Write(surface, 2, 2, $"Goto Level");
        Write(surface, 2, 4, $"Destination Level: {destinationLevel + 1} of {levelCount}");
        Write(surface, 2, 6, "Use Up/Down arrows to change level.");
        Write(surface, 2, 8, "Press Enter to continue.");
    }
}

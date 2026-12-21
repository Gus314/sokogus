using SadConsole;
using SadConsole.Input;

namespace SokoGus;

public sealed class SceneScreen : GameScreenSurface
{
    public event Action? ContinueRequested;

    public SceneScreen() => DrawTo(Surface);

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Enter) || keyboard.IsKeyPressed(Keys.C))
        {
            ContinueRequested?.Invoke();
            return true;
        }

        return base.ProcessKeyboard(keyboard);
    }

    public static void DrawTo(ICellSurface surface)
    {
        ClearSurface(surface);
        Write(surface, 2, 2, "Scene");
        Write(surface, 2, 4, "Scene placeholder: story and dialogue will appear here.");
        Write(surface, 2, 8, "Press Enter or C to continue to the next level.");
    }
}

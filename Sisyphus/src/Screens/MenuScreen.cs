using SadConsole;
using SadConsole.Input;

namespace Sisyphus;

public sealed class MenuScreen : GameScreenSurface
{
    private TimeSpan menuTime;

    public event Action? StartRequested;

    public MenuScreen() => DrawTo(Surface);

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
        menuTime += delta;
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (menuTime < TimeSpan.FromMilliseconds(1500))
            return base.ProcessKeyboard(keyboard);

        if (keyboard.HasKeysPressed)
        {
            StartRequested?.Invoke();
            return true;
        }

        return base.ProcessKeyboard(keyboard);
    }

    public static void DrawTo(ICellSurface surface)
    {
        ClearSurface(surface);
        Write(surface, 2, 2, "Welcome to Sisyphus!");
        Write(surface, 2, 9, "Press any key to start the game.");
    }
}

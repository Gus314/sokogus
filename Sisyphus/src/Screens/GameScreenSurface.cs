using SadConsole;
using SadRogue.Primitives;

namespace Sisyphus;

public abstract class GameScreenSurface : SadConsole.Console
{
    protected GameScreenSurface() : base(GameScreen.ScreenWidth, GameScreen.ScreenHeight)
    {
        UseKeyboard = false;
    }

    protected void ClearSurface() => ClearSurface(Surface);

    protected static void ClearSurface(ICellSurface surface)
    {
        surface.IsDirty = true;
        for (int y = 0; y < surface.Height; y++)
            for (int x = 0; x < surface.Width; x++)
            {
                var cell = surface[x, y];
                cell.Glyph = 0;
                cell.Foreground = Color.Lime;
                cell.Background = Color.Black;
            }
    }

    protected void Write(int x, int y, string text) => Write(Surface, x, y, text);

    protected static void Write(ICellSurface surface, int x, int y, string text)
    {
        for (int i = 0; i < text.Length; i++)
            surface[x + i, y].GlyphCharacter = text[i];
        surface.IsDirty = true;
    }
}

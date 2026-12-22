using SadConsole;
using SadRogue.Primitives;
using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;

public class ScreenTests
{
    [Fact]
    public void MenuShowsTheExistingControls()
    {
        var surface = new CellSurface(GameScreen.ScreenWidth, GameScreen.ScreenHeight);
        surface.IsDirty = false;

        MenuScreen.DrawTo(surface);

        Assert.True(surface.IsDirty);
        AssertText(surface, 2, 2, "Welcome to Sisyphus!");
        AssertText(surface, 2, 9, "Press any key to start the game.");
        Assert.Equal(Color.Lime, surface[2, 2].Foreground);
        Assert.Equal(Color.Black, surface[2, 2].Background);
    }

    [Fact]
    public void BoardShowsIntroThenBoardAndCompletion()
    {
        var surface = new CellSurface(GameScreen.ScreenWidth, GameScreen.ScreenHeight);
        var board = new Board(1, 3);
        board.PlaceEntity(new Coordinate(0, 1), board.player);

        BoardScreen.DrawTo(surface, board, 2, 4, intro: true, complete: false);

        AssertText(surface, 2, 1, "Level 2 of 4");
        Assert.Equal(0, surface[31, 5].Glyph);

        BoardScreen.DrawTo(surface, board, 2, 4, intro: false, complete: false);

        Assert.Equal('@', surface[31, 5].GlyphCharacter);
        AssertText(surface, 2, 18, "Arrow keys: move   Z: undo   R: restart");

        BoardScreen.DrawTo(surface, board, 2, 4, intro: false, complete: true);

        AssertText(surface, 2, 21, "You win! Well done, level completed!");
    }

    [Fact]
    public void ScenePlaceholder()
    {
        var surface = new CellSurface(GameScreen.ScreenWidth, GameScreen.ScreenHeight);
        MenuScreen.DrawTo(surface);
        var scene = new Scene();
        scene.Entries.Add(new SceneEntry
        {
            Portrait = "@",
            Name = "Sisyphus",
            Dialogue = "Nice to have some spacious accommodation."
        });

        SceneScreen.DrawTo(surface, scene, 0, 0);

        Assert.Equal(0, surface[2, 9].Glyph);
    }

    private static void AssertText(ICellSurface surface, int x, int y, string expected) =>
        Assert.Equal(expected, Read(surface, x, y, expected.Length));

    private static string Read(ICellSurface surface, int x, int y, int length)
    {
        var text = new char[length];
        for (int i = 0; i < length; i++)
            text[i] = surface[x + i, y].GlyphCharacter;
        return new string(text);
    }
}

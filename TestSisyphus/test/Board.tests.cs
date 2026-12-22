using SadConsole;
using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;
using Color = SadRogue.Primitives.Color;

public class BoardTests
{
    [Fact]
    public void RenderDrawsTheTopEntityAndClearsOldCells()
    {
        var board = new Board(2, 3);
        var surface = new CellSurface(4, 4);
        var position = new Coordinate(0, 1);
        board.PlaceEntity(position, new Goal());
        board.PlaceEntity(position, new Boulder());
        board.PlaceEntity(new Coordinate(1, 2), board.player);
        surface.IsDirty = false;

        BoardScreen.Render(surface, board, 1, 1);

        Assert.True(surface.IsDirty);
        Assert.Equal('o', surface[2, 1].GlyphCharacter);
        Assert.Equal(new Color(128, 128, 0), surface[2, 1].Foreground);
        Assert.Equal('@', surface[3, 2].GlyphCharacter);
        Assert.Equal(Color.Cyan, surface[3, 2].Foreground);
        Assert.Equal('.', surface[1, 1].GlyphCharacter);
        Assert.Equal(Color.Black, surface[1, 1].Background);
        Assert.Equal(0, surface[0, 0].Glyph);

        board.RemoveEntity(board.player);
        BoardScreen.Render(surface, board, 1, 1);
        Assert.Equal('.', surface[3, 2].GlyphCharacter);
    }

    [Fact]
    public void EntitiesExposeTheirRenderingColorsDirectly()
    {
        Assert.Equal(new Color(128, 128, 0), new Boulder().Color);
        Assert.Equal(new Color(128, 128, 128), new Conveyor(Direction.Up).Color);
        Assert.Equal(new Color(0, 128, 0), new Wall().Color);
        Assert.Equal(Color.Blue, new Destination().Color);
        Assert.Equal(Color.Red, new Fire().Color);
        Assert.Equal(Color.Magenta, new Portal().Color);
        Assert.Equal(Color.Lime, new Teleporter().Color);
    }
}
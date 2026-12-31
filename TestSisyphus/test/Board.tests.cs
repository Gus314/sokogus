using SadConsole;
using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;
using Color = SadRogue.Primitives.Color;

public class BoardTests
{
    [Fact]
    public void TopEntityReturnsNullForEmptyCell()
    {
        var board = new Board(1, 1);

        Assert.Null(board.TopEntity(board.GetEntitiesAt(0, 0)));
    }

    [Fact]
    public void TopEntityReturnsEntityWithHighestDepth()
    {
        var board = new Board(1, 1);
        var goal = new Goal();
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(0, 0), goal);
        board.PlaceEntity(new Coordinate(0, 0), boulder);

        Assert.Same(boulder, board.TopEntity(board.GetEntitiesAt(0, 0)));
    }

    [Fact]
    public void PlayerCannotPushAChainOfPushableEntities()
    {
        var board = new Board(3, 5);
        board.PlaceEntity(new Coordinate(1, 1), board.player);
        board.PlaceEntity(new Coordinate(1, 2), new Boulder());
        board.PlaceEntity(new Coordinate(1, 3), new Water());

        var moved = board.TryMoveEntity(board.player, new Coordinate(1, 2));

        Assert.False(moved);
        Assert.Equal(new Coordinate(1, 1), board.player.Position);
        Assert.Contains(board.GetEntitiesAt(1, 2), entity => entity is Boulder);
        Assert.Contains(board.GetEntitiesAt(1, 3), entity => entity is Water);
    }

    [Fact]
    public void BlockedMoveDoesNotAddAnUndoEntry()
    {
        var board = new Board(3, 4);
        board.PlaceEntity(new Coordinate(1, 1), board.player);
        board.PlaceEntity(new Coordinate(1, 3), new Wall());
        board.TryMoveEntity(board.player, new Coordinate(1, 2));

        Assert.False(board.TryMoveEntity(board.player, new Coordinate(1, 3)));
        board.Undo();

        Assert.Equal(new Coordinate(1, 1), board.player.Position);
    }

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
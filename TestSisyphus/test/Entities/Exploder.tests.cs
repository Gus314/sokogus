using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;

public class ExploderTests
{
    [Fact]
    public void ExploderShouldDestroyWallOnContact()
    {
        var board = new Board(24, 32);
        var wall = new Wall();
        var exploder = new Exploder();
        board.PlaceEntity(new Coordinate(12, 15), board.player);
        board.PlaceEntity(new Coordinate(12, 16), exploder);
        board.PlaceEntity(new Coordinate(12, 17), wall);
        board.TryMoveEntity(board.player, new Coordinate(12, 16));
        Assert.DoesNotContain(wall, board.GetEntitiesAt(12, 17));
        Assert.DoesNotContain(exploder, board.GetEntitiesAt(12, 17));
    }
    [Fact]
    public void Undo_ShouldRevertWallDestroyedByExploder()
    {
        var board = new Board(24, 32);
        var wall = new Wall();
        var exploder = new Exploder();
        board.PlaceEntity(new Coordinate(12, 15), board.player);
        board.PlaceEntity(new Coordinate(12, 16), exploder);
        board.PlaceEntity(new Coordinate(12, 17), wall);
        board.TryMoveEntity(board.player, new Coordinate(12, 16));
        Assert.DoesNotContain(wall, board.GetEntitiesAt(12, 17));
        Assert.DoesNotContain(exploder, board.GetEntitiesAt(12, 17));
        board.Undo();

        Assert.Contains(board.GetEntitiesAt(12, 17), e => e is Wall);
        Assert.Contains(board.GetEntitiesAt(12, 16), e => e is Exploder);
    }
}
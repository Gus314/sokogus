using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;

public class IceTests
{
    [Fact]
    public void Ice_ShouldPushBoulderOnContact()
    {
        var board = new Board(24, 32);
        var ice = new Ice();
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(12, 15), board.player);
        board.PlaceEntity(new Coordinate(12, 16), boulder);
        board.PlaceEntity(new Coordinate(12, 17), ice);
        board.TryMoveEntity(board.player, new Coordinate(12, 16));
        Assert.Contains(board.GetEntitiesAt(12, 18), e => e is Boulder);
    }

    [Fact]
    public void Ice_ShouldReplaceItselfWithWallOnPlayerContact()
    {
        var board = new Board(24, 32);
        var ice = new Ice();
        board.PlaceEntity(new Coordinate(12, 15), board.player);
        board.PlaceEntity(new Coordinate(12, 16), ice);
        board.TryMoveEntity(board.player, new Coordinate(12, 16));
        Assert.Contains(board.GetEntitiesAt(12, 16), e => e is Wall);
    }

    [Fact]
    public void Undo_ShouldRevertIceReplacedByWall()
    {
        var board = new Board(24, 32);
        var ice = new Ice();
        board.PlaceEntity(new Coordinate(12, 15), board.player);
        board.PlaceEntity(new Coordinate(12, 16), ice);
        board.TryMoveEntity(board.player, new Coordinate(12, 16));
        Assert.Contains(board.GetEntitiesAt(12, 16), e => e is Wall);
        board.Undo();
        // Check that (12,16) contains an Ice instance
        Assert.Contains(board.GetEntitiesAt(12, 16), e => e is Ice);
    }
}
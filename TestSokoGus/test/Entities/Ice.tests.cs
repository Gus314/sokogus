using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
using Xunit;

public class IceTests
{
    [Fact]
    public void Ice_ShouldReplaceItselfWithWallOnContact()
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
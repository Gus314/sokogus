
using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;

public class BoulderTests
{
    [Fact]
    public void CanMoveEntity_ShouldReturnFalseWhenBoulderBlocked()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), boulder);
        board.PlaceEntity(new Coordinate(12, 17), new Wall());
        Assert.False(board.TryMoveEntity(boulder, new Coordinate(12, 17)));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnTrueWhenBoulderCanMove()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), boulder);
        Assert.True(board.TryMoveEntity(boulder, new Coordinate(12, 17)));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnFalseWhenBoulderAtEdge()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(0, 0), boulder);
        Assert.False(board.TryMoveEntity(boulder, new Coordinate(-1, 0)));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnFalseWhenBoulderBlockedByAnotherBoulder()
    {
        var board = new Board(24, 32);
        var boulder1 = new Boulder();
        var boulder2 = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), boulder1);
        board.PlaceEntity(new Coordinate(12, 17), boulder2);
        Assert.False(board.TryMoveEntity(boulder1, new Coordinate(12, 17)));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnTrueWhenBoulderHasSpace()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), boulder);
        board.PlaceEntity(new Coordinate(12, 18), new Wall());
        Assert.True(board.TryMoveEntity(boulder, new Coordinate(12, 17)));
    }

    [Fact]
    public void PlayerCanPushBoulder()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        board.PlaceEntity(new Coordinate(12, 17), boulder);
        Assert.True(board.TryMoveEntity(board.player, new Coordinate(12, 17)));
        Assert.Equal(new Coordinate(12, 18), boulder.Position);
    }

    [Fact]
    public void Undo_ShouldRevertBoulderPush()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        board.PlaceEntity(new Coordinate(12, 17), boulder);
        board.TryMoveEntity(board.player, new Coordinate(12, 17));
        board.Undo();
        Assert.Equal(new Coordinate(12, 16), board.player.Position);
        var entitiesAt12_17 = board.GetEntitiesAt(12, 17);
        Assert.Contains(entitiesAt12_17, e => e is Boulder);
    }
}


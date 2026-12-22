using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;
public class PlayerTests
{
    [Fact]
    public void MoveEntity_ShouldNotMovePlayerIntoWall()
    {
        var board = new Board(24, 32);
        var start = new Coordinate(12, 16);

        board.PlaceEntity(start, board.player);
        board.PlaceEntity(new Coordinate(12, 17), new Wall());

        Assert.False(board.TryMoveEntity(board.player, new Coordinate(12, 17)));
        Assert.Equal(start, board.player.Position);
    }

    [Fact]
    public void MoveEntity_ShouldUpdatePlayerPosition()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        Assert.True(board.TryMoveEntity(board.player, new Coordinate(13, 16)));
        Assert.Equal(new Coordinate(13, 16), board.player.Position);
    }

    [Fact]
    public void PlaceEntity_ShouldPlacePlayerOnBoard()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        var entities = board.GetEntitiesAt(12, 16);
        Assert.Contains(board.player, entities);
        Assert.Equal(new Coordinate(12, 16), board.player.Position);
    }

    [Fact]
    public void Undo_ShouldRevertPlayerMove()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        board.TryMoveEntity(board.player, new Coordinate(13, 17));
        board.Undo();
        Assert.Equal(new Coordinate(12, 16), board.player.Position);
    }
}
using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
using Xunit;
public class PlayerTests
{
    [Fact]
    public void MoveEntity_ShouldNotMovePlayerIntoWall()
    {
        var board = new Board(24, 32);
        var start = new Coordinate(12, 16);

        board.PlaceEntity(start, Player.Instance);
        board.PlaceEntity(new Coordinate(12, 17), new Wall());

        Assert.False(board.TryMoveEntity(Player.Instance, new Coordinate(12, 17)));
        Assert.Equal(start, Player.Instance.Position);
    }

    [Fact]
    public void MoveEntity_ShouldUpdatePlayerPosition()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        board.TryMoveEntity(Player.Instance, new Coordinate(13, 17));
        Assert.Equal(new Coordinate(13, 17), Player.Instance.Position);
    }

    [Fact]
    public void PlaceEntity_ShouldPlacePlayerOnBoard()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        var entities = board.GetEntitiesAt(12, 16);
        Assert.Contains(Player.Instance, entities);
        Assert.Equal(new Coordinate(12, 16), Player.Instance.Position);
    }

    [Fact]
    public void Undo_ShouldRevertPlayerMove()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        board.TryMoveEntity(Player.Instance, new Coordinate(13, 17));
        board.Undo();
        Assert.Equal(new Coordinate(12, 16), Player.Instance.Position);
    }
}
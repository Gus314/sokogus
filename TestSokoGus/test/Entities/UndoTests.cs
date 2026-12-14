using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
using Xunit;

public class UndoTests
{
    [Fact]
    public void Undo_ShouldRevertTeleportation()
    {
        var board = new Board(24, 32);
        var player = Player.Instance;
        var destination = new Destination();
        var teleporter = new Teleporter(destination);
        board.PlaceEntity(new Coordinate(12, 16), player);
        board.PlaceEntity(new Coordinate(13, 17), teleporter);
        board.PlaceEntity(new Coordinate(20, 20), destination);
        board.TryMoveEntity(player, new Coordinate(13, 17));
        Assert.Equal(destination.Position, player.Position);
        board.Undo();
        Assert.Equal(new Coordinate(12, 16), Player.Instance.Position);
    }

    [Fact]
    public void Undo_ShouldRemoveMovedEntity()
    {
        var board = new Board(24, 32);
        var player = Player.Instance;
        board.PlaceEntity(new Coordinate(12, 16), player);
        board.TryMoveEntity(player, new Coordinate(13, 17));
        board.Undo();
        var entities = board.GetEntitiesAt(13, 17);
        Assert.DoesNotContain(player, entities);
    }


    [Fact]
    public void Undo_ShouldRevertLastMove()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        board.TryMoveEntity(Player.Instance, new Coordinate(13, 17));

        // At least two moves required to ensure most recent is the move undone.
        board.TryMoveEntity(Player.Instance, new Coordinate(14, 18));
        board.Undo();
        Assert.Equal(new Coordinate(13, 17), Player.Instance.Position);
    }

    [Fact]
    public void Undo_ShouldNotRevertWhenNoMoves()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        board.Undo();
        Assert.Equal(new Coordinate(12, 16), Player.Instance.Position);
    }
}
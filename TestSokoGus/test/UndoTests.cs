using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
using Xunit;

public class UndoTests
{
    [Fact]
    public void Undo_ShouldUndoConveyorMove()
    {
        var board = new Board(3, 3);
        var conveyor = new Conveyor(Direction.Right);
        var entity = new Boulder();
        board.PlaceEntity(new Coordinate(1, 1), conveyor);
        board.PlaceEntity(new Coordinate(1, 1), entity);

        conveyor.OnContact(entity);
        board.Undo();

        var newPosition = board.GetEntityPosition(entity);
        Assert.Equal(1, newPosition.Column);
        Assert.Equal(1, newPosition.Row);
    }

    [Fact]
    public void Undo_ShouldUnfillGoals()
    {
        var board = new Board(24, 32);
        var goal = new Goal();
        board.PlaceEntity(new Coordinate(10, 10), goal);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(9, 10), boulder);
        board.TryMoveEntity(boulder, new Coordinate(10, 10));
        Assert.True(goal.IsFilled);
        board.Undo();
        Assert.False(goal.IsFilled);
    }

    [Fact]
    public void Undo_ShouldRevertTeleportation()
    {
        var board = new Board(24, 32);
        var destination = new Destination();
        var teleporter = new Teleporter(destination);
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        board.PlaceEntity(new Coordinate(13, 17), teleporter);
        board.PlaceEntity(new Coordinate(20, 20), destination);
        board.TryMoveEntity(board.player, new Coordinate(13, 17));
        Assert.Equal(destination.Position, board.player.Position);
        board.Undo();
        Assert.Equal(new Coordinate(12, 16), board.player.Position);
    }

    [Fact]
    public void Undo_ShouldRemoveMovedEntity()
    {
        var board = new Board(24, 32);
        var player = board.player;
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
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        board.TryMoveEntity(board.player, new Coordinate(13, 17));

        // At least two moves required to ensure most recent is the move undone.
        board.TryMoveEntity(board.player, new Coordinate(14, 18));
        board.Undo();
        Assert.Equal(new Coordinate(13, 17), board.player.Position);
    }

    [Fact]
    public void Undo_ShouldNotRevertWhenNoMoves()
    {
        var board = new Board(24, 32);
        var player = board.player;
        board.PlaceEntity(new Coordinate(12, 16), player);
        board.Undo();
        Assert.Equal(new Coordinate(12, 16), player.Position);
    }
}
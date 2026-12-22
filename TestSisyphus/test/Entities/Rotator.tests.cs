using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;

public class RotatorTests
{
    [Fact]
    public void Rotator_ShouldRotateConveyors()
    {
        var board = new Board(24, 32);
        var rotator = new Rotator();
        var conveyor = new Conveyor(Direction.Up);
        board.PlaceEntity(new Coordinate(12, 15), board.player);
        board.PlaceEntity(new Coordinate(12, 16), rotator);
        board.PlaceEntity(new Coordinate(12, 17), conveyor);
        board.TryMoveEntity(board.player, new Coordinate(12, 16));
        Assert.Equal(Direction.Right, conveyor.Facing);
    }
    [Fact]
    public void Undo_ShouldRevertRotatorEffect()
    {
        var board = new Board(24, 32);
        var rotator = new Rotator();
        var conveyor = new Conveyor(Direction.Up);
        board.PlaceEntity(new Coordinate(12, 15), board.player);
        board.PlaceEntity(new Coordinate(12, 16), rotator);
        board.PlaceEntity(new Coordinate(12, 17), conveyor);
        board.TryMoveEntity(board.player, new Coordinate(12, 16));
        Assert.Equal(Direction.Right, conveyor.Facing);
        board.Undo();
        var newConveyor = board.GetEntitiesAt(new Coordinate(12, 17)).OfType<Conveyor>().FirstOrDefault();
        Assert.Equal(Direction.Up, newConveyor.Facing);
    }
}
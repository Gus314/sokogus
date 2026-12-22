using Xunit;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Sisyphus;
public class ConveyorTests
{
    [Fact]
    public void Conveyor_Should_Have_Correct_Representation()
    {
        var conveyor = new Conveyor(Direction.Up);
        Assert.Equal('^', conveyor.Representation);

        conveyor.Facing = Direction.Down;
        Assert.Equal('v', conveyor.Representation);

        conveyor.Facing = Direction.Left;
        Assert.Equal('<', conveyor.Representation);

        conveyor.Facing = Direction.Right;
        Assert.Equal('>', conveyor.Representation);
    }

    [Fact]
    public void Conveyor_Should_Have_Correct_Properties()
    {
        var conveyor = new Conveyor(Direction.Up);
        Assert.False(conveyor.IsPushable);
        Assert.True(conveyor.CanEnter);
    }

    [Fact]
    public void Conveyor_OnContact_Should_Move_Entity()
    {
        var board = new Board(3, 3);
        var conveyor = new Conveyor(Direction.Right);
        var entity = new Boulder();
        board.PlaceEntity(new Coordinate(1, 1), conveyor);
        board.PlaceEntity(new Coordinate(1, 1), entity);

        conveyor.OnContact(entity);

        var newPosition = board.GetEntityPosition(entity);
        Assert.Equal(2, newPosition.Column);
        Assert.Equal(1, newPosition.Row);
    }

    [Fact]
    public void ConveyorShouldNotMoveEntityIfBlocked()
    {
        var board = new Board(3, 3);
        var conveyor = new Conveyor(Direction.Right);
        var entity = new Boulder();
        var blockingEntity = new Boulder();
        board.PlaceEntity(new Coordinate(1, 1), conveyor);
        board.PlaceEntity(new Coordinate(1, 1), entity);
        board.PlaceEntity(new Coordinate(1, 2), blockingEntity);

        conveyor.OnContact(entity);

        var newPosition = board.GetEntityPosition(entity);
        Assert.Equal(1, newPosition.Column);
        Assert.Equal(1, newPosition.Row);
    }

    [Fact]
    public void Conveyor_Should_Move_Boulder_Through_TryMoveEntity()
    {
        var board = new Board(5, 5);
        var conveyor = new Conveyor(Direction.Right);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(2, 0), board.player);
        board.PlaceEntity(new Coordinate(2, 1), boulder);
        board.PlaceEntity(new Coordinate(2, 2), conveyor);

        board.TryMoveEntity(board.player, new Coordinate(2, 1));

        var newPosition = board.GetEntityPosition(boulder);
        Assert.Equal(3, newPosition.Column);
        Assert.Equal(2, newPosition.Row);
    }
}
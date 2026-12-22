// Unit tests for the teleporter entity
using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;

public class TeleporterTests
{
    [Fact]
    public void Teleporter_ShouldNotTeleportPlayerIfDestinationCannotBeEntered()
    {
        var board = new Board(24, 32);
        var destination = new Destination();
        var teleporter = new Teleporter();
        teleporter.RegisterDestination(destination);
        board.PlaceEntity(new Coordinate(13, 16), board.player);
        board.PlaceEntity(new Coordinate(13, 17), teleporter);
        board.PlaceEntity(new Coordinate(20, 20), destination);
        // Place a boulder on the destination to block it
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(20, 20), boulder);
        var startingPosition = board.player.Position;

        board.TryMoveEntity(board.player, new Coordinate(13, 17));
        Assert.Equal(new Coordinate(13, 17), board.player.Position);
    }

    [Fact]
    public void Teleporter_ShouldTeleportPlayer()
    {
        var board = new Board(24, 32);
        var destination = new Destination();
        var teleporter = new Teleporter();
        teleporter.RegisterDestination(destination);
        board.PlaceEntity(new Coordinate(13, 16), board.player);
        board.PlaceEntity(new Coordinate(13, 17), teleporter);
        board.PlaceEntity(new Coordinate(20, 20), destination);
        board.TryMoveEntity(board.player, new Coordinate(13, 17));
        Assert.Equal(destination.Position, board.player.Position);
    }

    [Fact]
    public void Teleporter_ShouldNotTeleportPlayerIfNotSteppedOn()
    {
        var board = new Board(24, 32);
        var destination = new Destination();
        var teleporter = new Teleporter();
        teleporter.RegisterDestination(destination);
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        var startingPosition = board.player.Position;
        board.PlaceEntity(new Coordinate(13, 17), teleporter);
        board.PlaceEntity(new Coordinate(20, 20), destination);
        Assert.Equal(startingPosition, board.player.Position);
    }

    [Fact]
    public void Teleporter_ShouldNotTeleportPlayerBackAndForth()
    {
        var board = new Board(24, 32);
        var destination = new Destination();
        var teleporter = new Teleporter();
        teleporter.RegisterDestination(destination);
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        board.PlaceEntity(new Coordinate(13, 17), teleporter);
        board.PlaceEntity(new Coordinate(20, 20), destination);
        board.TryMoveEntity(board.player, new Coordinate(13, 17));
        Assert.Equal(destination.Position, board.player.Position);
        board.TryMoveEntity(board.player, destination.Position);
        Assert.Equal(destination.Position, board.player.Position);
    }
}
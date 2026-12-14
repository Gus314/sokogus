// Unit tests for the teleporter entity
using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
using Xunit;

public class TeleporterTests
{
    [Fact]
    public void Teleporter_ShouldTeleportPlayer()
    {
        var board = new Board(24, 32);
        var player = board.player;
        var destination = new Destination();
        var teleporter = new Teleporter(destination);
        board.PlaceEntity(new Coordinate(12, 16), player);
        board.PlaceEntity(new Coordinate(13, 17), teleporter);
        board.PlaceEntity(new Coordinate(20, 20), destination);
        board.TryMoveEntity(player, new Coordinate(13, 17));
        Assert.Equal(destination.Position, player.Position);
    }

    [Fact]
    public void Teleporter_ShouldNotTeleportPlayerIfNotSteppedOn()
    {
        var board = new Board(24, 32);
        var player = board.player;
        var destination = new Destination();
        var teleporter = new Teleporter(destination);
        board.PlaceEntity(new Coordinate(12, 16), player);
        var startingPosition = player.Position;
        board.PlaceEntity(new Coordinate(13, 17), teleporter);
        board.PlaceEntity(new Coordinate(20, 20), destination);
        Assert.Equal(startingPosition, player.Position);
    }

    [Fact]
    public void Teleporter_ShouldNotTeleportPlayerBackAndForth()
    {
        var board = new Board(24, 32);
        var player = board.player;
        var destination = new Destination();
        var teleporter = new Teleporter(destination);
        board.PlaceEntity(new Coordinate(12, 16), player);
        board.PlaceEntity(new Coordinate(13, 17), teleporter);
        board.PlaceEntity(new Coordinate(20, 20), destination);
        board.TryMoveEntity(player, new Coordinate(13, 17));
        Assert.Equal(destination.Position, player.Position);
        board.TryMoveEntity(player, destination.Position);
        Assert.Equal(destination.Position, player.Position);
    }
}
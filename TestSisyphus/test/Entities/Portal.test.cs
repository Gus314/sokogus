using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;

public class PortalTests
{
    [Fact]
    public void TestPortalPairing()
    {
        var board = new Board(24, 32);
        var portal1 = new Portal();
        var portal2 = new Portal();
        portal1.RegisterPortalPair(portal2);
        board.PlaceEntity(new Coordinate(0, 0), portal1);
        board.PlaceEntity(new Coordinate(1, 0), portal2);
        Assert.Equal(portal2, portal1.PairedPortal);
        Assert.Equal(portal1, portal2.PairedPortal);
    }

    [Fact]
    public void TestPortalOnContact()
    {
        var board = new Board(24, 32);
        var portal1 = new Portal();
        var portal2 = new Portal();
        portal1.RegisterPortalPair(portal2);
        board.PlaceEntity(new Coordinate(1, 1), portal1);
        board.PlaceEntity(new Coordinate(4, 4), portal2);
        var entity = new Boulder();
        board.PlaceEntity(new Coordinate(0, 1), entity);
        board.TryMoveEntity(entity, entity.Position.Move(Direction.Down));
        Assert.Equal(portal2.Position.Move(entity.LastMove), entity.Position);
    }

    [Fact]
    public void TestBoulderBeingPushedThroughPortal()
    {
        var board = new Board(24, 32);
        var portal1 = new Portal();
        var portal2 = new Portal();
        portal1.RegisterPortalPair(portal2);
        board.PlaceEntity(new Coordinate(2, 1), portal1);
        board.PlaceEntity(new Coordinate(4, 4), portal2);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(1, 1), boulder);
        board.PlaceEntity(new Coordinate(0, 1), board.player);
        board.TryMoveEntity(board.player, board.player.Position.Move(Direction.Down));
        Assert.Equal(portal2.Position.Move(boulder.LastMove), boulder.Position);
    }

    [Fact]
    public void TestPlayerPushingBoulderAlreadyAtDestinationThroughPortal()
    {
        var board = new Board(24, 32);
        var portal1 = new Portal();
        var portal2 = new Portal();
        portal1.RegisterPortalPair(portal2);
        board.PlaceEntity(new Coordinate(2, 1), portal1);
        board.PlaceEntity(new Coordinate(4, 4), portal2);
        var boulder = new Boulder();
        var boulderStartPosition = new Coordinate(4, 3);
        board.PlaceEntity(boulderStartPosition, boulder);
        board.PlaceEntity(new Coordinate(2, 2), board.player);
        board.TryMoveEntity(board.player, board.player.Position.Move(Direction.Left));
        Assert.Equal(boulderStartPosition.Move(Direction.Left), boulder.Position);
    }
}
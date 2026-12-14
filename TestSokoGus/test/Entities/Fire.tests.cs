using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
using Xunit;

public class FireTests
{
    // Tests for fire interactions
    [Fact]
    public void Fire_ShouldDestroyBoulderOnContact()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        var fire = new Fire();
        board.PlaceEntity(new Coordinate(12, 15), Player.Instance);
        board.PlaceEntity(new Coordinate(12, 16), boulder);
        board.PlaceEntity(new Coordinate(12, 17), fire);
        board.TryMoveEntity(Player.Instance, new Coordinate(12, 16));
        Assert.DoesNotContain(boulder, board.GetEntitiesAt(12, 16));
        Assert.DoesNotContain(boulder, board.GetEntitiesAt(12, 17));
        Assert.Contains(fire, board.GetEntitiesAt(12, 17));
    }
    [Fact]
    public void Undo_ShouldRevertBoulderDestroyedByFire()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        var fire = new Fire();
        board.PlaceEntity(new Coordinate(12, 15), Player.Instance);
        board.PlaceEntity(new Coordinate(12, 16), boulder);
        board.PlaceEntity(new Coordinate(12, 17), fire);
        board.TryMoveEntity(Player.Instance, new Coordinate(12, 16));
        Assert.DoesNotContain(boulder, board.GetEntitiesAt(12, 17));
        Assert.Contains(fire, board.GetEntitiesAt(12, 17));
        board.Undo();
        // Check that (12,16) contains a Boulder instance
        Assert.Contains(board.GetEntitiesAt(12, 16), e => e is Boulder);
    }
}
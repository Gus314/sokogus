using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;
public class WaterTests
{
    [Fact]
    public void PlayerCanPushWater()
    {
        var board = new Board(24, 32);
        var water = new Water();
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        board.PlaceEntity(new Coordinate(12, 17), water);
        Assert.True(board.TryMoveEntity(board.player, new Coordinate(12, 17)));
        Assert.Equal(new Coordinate(12, 18), water.Position);
    }

    [Fact]
    public void WaterExtinguishesFire()
    {
        var board = new Board(24, 32);
        var water = new Water();
        var fire = new Fire();
        board.PlaceEntity(new Coordinate(12, 18), fire);
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        board.PlaceEntity(new Coordinate(12, 17), water);
        Assert.True(board.TryMoveEntity(board.player, new Coordinate(12, 17)));
        Assert.Equal(new Coordinate(12, 18), water.Position);
        var entitiesAt12_18 = board.GetEntitiesAt(12, 18);
        Assert.DoesNotContain(entitiesAt12_18, e => e is Fire);
    }

    [Fact]
    public void ExtinguishingFireDestroysWater()
    {
        var board = new Board(24, 32);
        var water = new Water();
        var fire = new Fire();
        board.PlaceEntity(new Coordinate(12, 18), fire);
        board.PlaceEntity(new Coordinate(12, 16), board.player);
        board.PlaceEntity(new Coordinate(12, 17), water);
        Assert.True(board.TryMoveEntity(board.player, new Coordinate(12, 17)));
        Assert.Equal(new Coordinate(12, 18), water.Position);
        var entitiesAt12_18 = board.GetEntitiesAt(12, 18);
        Assert.DoesNotContain(entitiesAt12_18, e => e is Fire);
        Assert.DoesNotContain(entitiesAt12_18, e => e is Water);
    }

}
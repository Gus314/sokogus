// Unit tests for the Board class
using SokoGus;
using SokoGus.Entities;
using Xunit;

public class BoardTests
{
    [Fact]
    public void MoveEntity_ShouldUpdatePlayerPosition()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(12, 16, Player.Instance);
        board.MoveEntity(Player.Instance, 13, 17);
        Assert.Equal((13, 17), Player.Instance.Position);
    }

    [Fact]
    public void PlaceEntity_ShouldPlacePlayerOnBoard()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(12, 16, Player.Instance);
        var entities = board.GetEntitiesAt(12, 16);
        Assert.Contains(Player.Instance, entities);
        Assert.Equal((12, 16), Player.Instance.Position);
    }
}
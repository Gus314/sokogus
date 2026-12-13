// Unit tests for the Board class
using SokoGus;
using SokoGus.Entities;
using Xunit;

public class BoardTests
{
    [Fact]
    public void PlaceEntity_ShouldPlacePlayerOnBoard()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(12, 16, Player.Instance);
        // Additional assertions can be added here to verify the board state
        var entities = board.GetEntitiesAt(12, 16);
        Assert.Contains(Player.Instance, entities);
    }
}
using SokoGus;
using SokoGus.Entities;
using Xunit;

public class BoardTests
{
    #region Boulder Tests
    [Fact]
    public void CanMoveEntity_ShouldReturnFalseWhenBoulderBlocked()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(12, 16, boulder);
        board.PlaceEntity(12, 17, new Wall());
        Assert.False(board.CanMoveEntity(boulder, 12, 17));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnTrueWhenBoulderCanMove()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(12, 16, boulder);
        Assert.True(board.CanMoveEntity(boulder, 12, 17));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnFalseWhenBoulderAtEdge()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(0, 0, boulder);
        Assert.False(board.CanMoveEntity(boulder, -1, 0));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnFalseWhenBoulderBlockedByAnotherBoulder()
    {
        var board = new Board(24, 32);
        var boulder1 = new Boulder();
        var boulder2 = new Boulder();
        board.PlaceEntity(12, 16, boulder1);
        board.PlaceEntity(12, 17, boulder2);
        Assert.False(board.CanMoveEntity(boulder1, 12, 17));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnTrueWhenBoulderHasSpace()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(12, 16, boulder);
        board.PlaceEntity(12, 18, new Wall());
        Assert.True(board.CanMoveEntity(boulder, 12, 17));
    }
    #endregion
    #region Player Tests
    [Fact]
    public void MoveEntity_ShouldPushBoulder()
    {
        var board = new Board(24, 32);
        var player = Player.Instance;
        var boulder = new Boulder();
        board.PlaceEntity(12, 16, player);
        board.PlaceEntity(12, 17, boulder);
        board.MoveEntity(player, 12, 17);
        Assert.Equal((12, 18), boulder.Position);
        Assert.Equal((12, 17), player.Position);
    }

    [Fact]
    public void MoveEntity_ShouldNotPushBoulderWhenBlocked()
    {
        var board = new Board(24, 32);
        var player = Player.Instance;
        var boulder = new Boulder();
        board.PlaceEntity(12, 16, player);
        board.PlaceEntity(12, 17, boulder);
        board.PlaceEntity(12, 18, new Wall());
        board.MoveEntity(player, 12, 17);
        Assert.Equal((12, 16), player.Position);
        Assert.Equal((12, 17), boulder.Position);
    }

    [Fact]
    public void MoveEntity_ShouldNotMovePlayerIntoWall()
    {
        var board = new Board(24, 32);
        var player = Player.Instance;
        board.PlaceEntity(12, 16, player);
        board.PlaceEntity(12, 17, new Wall());
        board.MoveEntity(player, 12, 17);
        Assert.Equal((12, 16), player.Position);
    }

    [Fact]
    public void Undo_ShouldRevertBoulderPush()
    {
        var board = new Board(24, 32);
        var player = Player.Instance;
        var boulder = new Boulder();
        board.PlaceEntity(12, 16, player);
        board.PlaceEntity(12, 17, boulder);
        board.MoveEntity(player, 12, 17);
        board.Undo();
        Assert.Equal((12, 16), player.Position);
        Assert.Equal((12, 17), boulder.Position);
    }

    [Fact]
    public void Undo_ShouldNotRevertWhenNoMoves()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(12, 16, Player.Instance);
        board.Undo();
        Assert.Equal((12, 16), Player.Instance.Position);
    }
    [Fact]
    public void Undo_ShouldRevertPlayerMove()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(12, 16, Player.Instance);
        board.MoveEntity(Player.Instance, 13, 17);
        board.Undo();
        Assert.Equal((12, 16), Player.Instance.Position);
    }
    #endregion

    #region Undo Tests
    [Fact]
    public void Undo_ShouldRevertLastMove()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(12, 16, Player.Instance);
        board.MoveEntity(Player.Instance, 13, 17);

        // At least two moves required to ensure most recent is the move undone.
        board.MoveEntity(Player.Instance, 14, 18);
        board.Undo();
        Assert.Equal((13, 17), Player.Instance.Position);
    }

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
    #endregion
}
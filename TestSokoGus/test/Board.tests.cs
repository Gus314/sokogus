using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
using Xunit;

public class BoardTests
{
    #region Fire Tests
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
    #endregion Fire Tests
    #region Boulder Tests
    [Fact]
    public void CanMoveEntity_ShouldReturnFalseWhenBoulderBlocked()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), boulder);
        board.PlaceEntity(new Coordinate(12, 17), new Wall());
        Assert.False(board.TryMoveEntity(boulder, new Coordinate(12, 17)));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnTrueWhenBoulderCanMove()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), boulder);
        Assert.True(board.TryMoveEntity(boulder, new Coordinate(12, 17)));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnFalseWhenBoulderAtEdge()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(0, 0), boulder);
        Assert.False(board.TryMoveEntity(boulder, new Coordinate(-1, 0)));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnFalseWhenBoulderBlockedByAnotherBoulder()
    {
        var board = new Board(24, 32);
        var boulder1 = new Boulder();
        var boulder2 = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), boulder1);
        board.PlaceEntity(new Coordinate(12, 17), boulder2);
        Assert.False(board.TryMoveEntity(boulder1, new Coordinate(12, 17)));
    }

    [Fact]
    public void CanMoveEntity_ShouldReturnTrueWhenBoulderHasSpace()
    {
        var board = new Board(24, 32);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), boulder);
        board.PlaceEntity(new Coordinate(12, 18), new Wall());
        Assert.True(board.TryMoveEntity(boulder, new Coordinate(12, 17)));
    }

    [Fact]
    public void Undo_ShouldRevertBoulderPush()
    {
        var board = new Board(24, 32);
        var player = Player.Instance;
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(12, 16), player);
        board.PlaceEntity(new Coordinate(12, 17), boulder);
        board.TryMoveEntity(player, new Coordinate(12, 17));
        board.Undo();
        Assert.Equal(new Coordinate(12, 16), Player.Instance.Position);
        var entitiesAt12_17 = board.GetEntitiesAt(12, 17);
        Assert.Contains(entitiesAt12_17, e => e is Boulder);
    }
    #endregion
    #region Player Tests
    [Fact]
    public void MoveEntity_ShouldNotMovePlayerIntoWall()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        board.PlaceEntity(new Coordinate(12, 17), new Wall());
        board.TryMoveEntity(Player.Instance, new Coordinate(12, 17));
        Assert.Equal(new Coordinate(12, 16), Player.Instance.Position);
    }

    [Fact]
    public void MoveEntity_ShouldUpdatePlayerPosition()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        board.TryMoveEntity(Player.Instance, new Coordinate(13, 17));
        Assert.Equal(new Coordinate(13, 17), Player.Instance.Position);
    }

    [Fact]
    public void PlaceEntity_ShouldPlacePlayerOnBoard()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        var entities = board.GetEntitiesAt(12, 16);
        Assert.Contains(Player.Instance, entities);
        Assert.Equal(new Coordinate(12, 16), Player.Instance.Position);
    }

    [Fact]
    public void Undo_ShouldRevertPlayerMove()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        board.TryMoveEntity(Player.Instance, new Coordinate(13, 17));
        board.Undo();
        Assert.Equal(new Coordinate(12, 16), Player.Instance.Position);
    }

    #region Undo Tests
    [Fact]
    public void Undo_ShouldRevertLastMove()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        board.TryMoveEntity(Player.Instance, new Coordinate(13, 17));

        // At least two moves required to ensure most recent is the move undone.
        board.TryMoveEntity(Player.Instance, new Coordinate(14, 18));
        board.Undo();
        Assert.Equal(new Coordinate(13, 17), Player.Instance.Position);
    }




    [Fact]
    public void Undo_ShouldNotRevertWhenNoMoves()
    {
        var board = new Board(24, 32);
        board.PlaceEntity(new Coordinate(12, 16), Player.Instance);
        board.Undo();
        Assert.Equal(new Coordinate(12, 16), Player.Instance.Position);
    }

    #endregion
    #endregion

    // Undo should remove the moved entity from its new position on the board.
    [Fact]
    public void Undo_ShouldRemoveMovedEntity()
    {
        var board = new Board(24, 32);
        var player = Player.Instance;
        board.PlaceEntity(new Coordinate(12, 16), player);
        board.TryMoveEntity(player, new Coordinate(13, 17));
        board.Undo();
        var entities = board.GetEntitiesAt(13, 17);
        Assert.DoesNotContain(player, entities);
    }
}
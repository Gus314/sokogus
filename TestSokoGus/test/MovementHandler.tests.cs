using System;
using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
using Xunit;

public class MovementHandlerTests
{
    #region undo tests

    [Fact]
    public void Undo_ShouldRevertLastMove()
    {
        var board = new Board(5, 5);
        var player = Player.Instance;
        board.PlaceEntity(new Coordinate(2, 2), player);
        board.TryMoveEntity(player, new Coordinate(3, 2));

        // At least two moves required to ensure most recent
        board.TryMoveEntity(player, new Coordinate(4, 2));

        MovementHandler.HandleMovement(board, ConsoleKey.Z); // Undo the last move

        Assert.Equal(3, Player.Instance.Position.Row);
        Assert.Equal(2, Player.Instance.Position.Column);
    }

    [Fact]
    public void Undo_ShouldNotRevertWhenNoMoves()
    {
        var board = new Board(5, 5);
        var player = Player.Instance;
        board.PlaceEntity(new Coordinate(2, 2), player);
        board.Undo();
        Assert.Equal(2, Player.Instance.Position.Row);
        Assert.Equal(2, Player.Instance.Position.Column);
    }
    #endregion

    #region wall movement tests
    [Fact]
    public void PlayerCannotMoveThroughWalls()
    {
        var board = new Board(5, 5);
        var player = Player.Instance;
        var wall = new Wall();

        board.PlaceEntity(new Coordinate(2, 2), player);
        board.PlaceEntity(new Coordinate(3, 2), wall);

        var positionBeforeMove = player.Position;
        MovementHandler.HandleMovement(board, ConsoleKey.DownArrow);

        Assert.Equal(positionBeforeMove.Row, player.Position.Row);
        Assert.Equal(positionBeforeMove.Column, player.Position.Column);
        Assert.Equal(2, player.Position.Row);
        Assert.Equal(2, player.Position.Column);
    }
    #endregion

    #region basic movement tests
    [Fact]
    public void PlayerCanMoveWithinBoard()
    {
        var board = new Board(5, 5);
        board.PlaceEntity(new Coordinate(2, 2), Player.Instance);

        Assert.Equal(2, Player.Instance.Position.Row);
        Assert.Equal(2, Player.Instance.Position.Column);

        MovementHandler.HandleMovement(board, ConsoleKey.DownArrow);
        Assert.Equal(3, Player.Instance.Position.Row);
        Assert.Equal(2, Player.Instance.Position.Column);

        MovementHandler.HandleMovement(board, ConsoleKey.LeftArrow);
        Assert.Equal(3, Player.Instance.Position.Row);
        Assert.Equal(1, Player.Instance.Position.Column);

        MovementHandler.HandleMovement(board, ConsoleKey.RightArrow);
        Assert.Equal(3, Player.Instance.Position.Row);
        Assert.Equal(2, Player.Instance.Position.Column);
    }

    [Fact]
    public void PlayerCannotMoveOutsideBoard()
    {
        var board = new Board(5, 5);
        var player = Player.Instance;
        board.PlaceEntity(new Coordinate(0, 0), player);
        int row = 0;
        int col = 0;

        MovementHandler.HandleMovement(board, ConsoleKey.UpArrow);
        Assert.Equal(0, Player.Instance.Position.Row);
        Assert.Equal(0, Player.Instance.Position.Column);

        MovementHandler.HandleMovement(board, ConsoleKey.LeftArrow);
        Assert.Equal(0, Player.Instance.Position.Row);
        Assert.Equal(0, Player.Instance.Position.Column);

        row = 4;
        col = 4;
        board.PlaceEntity(new Coordinate(row, col), player);

        MovementHandler.HandleMovement(board, ConsoleKey.DownArrow);
        Assert.Equal(4, Player.Instance.Position.Row);
        Assert.Equal(4, Player.Instance.Position.Column);

        MovementHandler.HandleMovement(board, ConsoleKey.RightArrow);
        Assert.Equal(4, Player.Instance.Position.Row);
        Assert.Equal(4, Player.Instance.Position.Column);
    }
    #endregion
}

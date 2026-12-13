using System;
using SokoGus;
using SokoGus.Entities;
using Xunit;

public class MovementHandlerTests
{
    #region undo tests

    [Fact]
    public void Undo_ShouldRevertLastMove()
    {
        var board = new Board(5, 5);
        var player = Player.Instance;
        board.PlaceEntity(2, 2, player);
        board.MoveEntity(player, 3, 2);

        // At least two moves required to ensure most recent
        board.MoveEntity(player, 4, 2);

        MovementHandler.HandleMovement(board, ConsoleKey.Z); // Undo the last move
        var (row, col) = Player.Instance.Position;
        Assert.Equal(3, row);
        Assert.Equal(2, col);
    }

    [Fact]
    public void Undo_ShouldNotRevertWhenNoMoves()
    {
        var board = new Board(5, 5);
        var player = Player.Instance;
        board.PlaceEntity(2, 2, player);
        board.Undo();
        var (row, col) = Player.Instance.Position;
        Assert.Equal(2, row);
        Assert.Equal(2, col);
    }
    #endregion

    #region wall movement tests
    [Fact]
    public void PlayerCannotMoveThroughWalls()
    {
        var board = new Board(5, 5);
        var player = Player.Instance;
        var wall = new Wall();
        board.PlaceEntity(2, 2, player);
        board.PlaceEntity(3, 2, wall);

        MovementHandler.HandleMovement(board, ConsoleKey.DownArrow);
        var (row, col) = Player.Instance.Position;
        Assert.Equal(2, row);
        Assert.Equal(2, col);
    }
    #endregion

    #region basic movement tests
    [Fact]
    public void PlayerCanMoveWithinBoard()
    {
        var board = new Board(5, 5);
        var player = Player.Instance;
        board.PlaceEntity(2, 2, player);

        var (row, col) = Player.Instance.Position;
        Assert.Equal(2, row);
        Assert.Equal(2, col);

        MovementHandler.HandleMovement(board, ConsoleKey.DownArrow);
        (row, col) = Player.Instance.Position;
        Assert.Equal(3, row);
        Assert.Equal(2, col);

        MovementHandler.HandleMovement(board, ConsoleKey.LeftArrow);
        (row, col) = Player.Instance.Position;
        Assert.Equal(3, row);
        Assert.Equal(1, col);

        MovementHandler.HandleMovement(board, ConsoleKey.RightArrow);
        (row, col) = Player.Instance.Position;
        Assert.Equal(3, row);
        Assert.Equal(2, col);
    }

    [Fact]
    public void PlayerCannotMoveOutsideBoard()
    {
        var board = new Board(5, 5);
        var player = Player.Instance;
        board.PlaceEntity(0, 0, player);
        int row = 0;
        int col = 0;

        MovementHandler.HandleMovement(board, ConsoleKey.UpArrow);
        (row, col) = Player.Instance.Position;
        Assert.Equal(0, row);
        Assert.Equal(0, col);

        MovementHandler.HandleMovement(board, ConsoleKey.LeftArrow);
        (row, col) = Player.Instance.Position;
        Assert.Equal(0, row);
        Assert.Equal(0, col);

        row = 4;
        col = 4;
        board.PlaceEntity(row, col, player);

        MovementHandler.HandleMovement(board, ConsoleKey.DownArrow);
        (row, col) = Player.Instance.Position;
        Assert.Equal(4, row);
        Assert.Equal(4, col);

        MovementHandler.HandleMovement(board, ConsoleKey.RightArrow);
        (row, col) = Player.Instance.Position;
        Assert.Equal(4, row);
        Assert.Equal(4, col);
    }
    #endregion
}

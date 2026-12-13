using System;
using SokoGus;
using SokoGus.Entities;
using Xunit;

public class MovementHandlerTests
{
    [Fact]
    public void PlayerCanMoveWithinBoard()
    {
        var board = new Board(5, 5);
        var player = Player.Instance;
        board.PlaceEntity(2, 2, player);
        int row = 2;
        int col = 2;

        MovementHandler.HandleMovement(board, ref row, ref col, ConsoleKey.UpArrow);
        Assert.Equal(1, row);
        Assert.Equal(2, col);

        MovementHandler.HandleMovement(board, ref row, ref col, ConsoleKey.DownArrow);
        Assert.Equal(2, row);
        Assert.Equal(2, col);

        MovementHandler.HandleMovement(board, ref row, ref col, ConsoleKey.LeftArrow);
        Assert.Equal(2, row);
        Assert.Equal(1, col);

        MovementHandler.HandleMovement(board, ref row, ref col, ConsoleKey.RightArrow);
        Assert.Equal(2, row);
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

        MovementHandler.HandleMovement(board, ref row, ref col, ConsoleKey.UpArrow);
        Assert.Equal(0, row);
        Assert.Equal(0, col);

        MovementHandler.HandleMovement(board, ref row, ref col, ConsoleKey.LeftArrow);
        Assert.Equal(0, row);
        Assert.Equal(0, col);

        row = 4;
        col = 4;
        board.PlaceEntity(row, col, player);

        MovementHandler.HandleMovement(board, ref row, ref col, ConsoleKey.DownArrow);
        Assert.Equal(4, row);
        Assert.Equal(4, col);

        MovementHandler.HandleMovement(board, ref row, ref col, ConsoleKey.RightArrow);
        Assert.Equal(4, row);
        Assert.Equal(4, col);
    }
}

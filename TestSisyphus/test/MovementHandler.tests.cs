using System;
using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Xunit;
using Keys = Microsoft.Xna.Framework.Input.Keys;

public class MovementHandlerTests
{
    #region undo tests

    [Fact]
    public void Undo_ShouldRevertLastMove()
    {
        var board = new Board(5, 5);
        var player = board.player;
        board.PlaceEntity(new Coordinate(2, 2), player);
        board.TryMoveEntity(player, new Coordinate(3, 2));

        // At least two moves required to ensure most recent
        board.TryMoveEntity(player, new Coordinate(4, 2));

        MovementHandler.HandleMovement(board, Keys.Z); // Undo the last move

        Assert.Equal(3, board.player.Position.Row);
        Assert.Equal(2, board.player.Position.Column);
    }

    [Fact]
    public void Undo_ShouldNotRevertWhenNoMoves()
    {
        var board = new Board(5, 5);
        var player = board.player;
        board.PlaceEntity(new Coordinate(2, 2), player);
        board.Undo();
        Assert.Equal(2, board.player.Position.Row);
        Assert.Equal(2, board.player.Position.Column);
    }
    #endregion

    #region wall movement tests
    [Fact]
    public void PlayerCannotMoveThroughWalls()
    {
        var board = new Board(5, 5);
        var player = board.player;
        var wall = new Wall();

        board.PlaceEntity(new Coordinate(2, 2), player);
        board.PlaceEntity(new Coordinate(3, 2), wall);

        var positionBeforeMove = player.Position;
        MovementHandler.HandleMovement(board, Keys.Down);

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
        var player = board.player;
        board.PlaceEntity(new Coordinate(2, 2), player);

        Assert.Equal(2, player.Position.Row);
        Assert.Equal(2, player.Position.Column);

        MovementHandler.HandleMovement(board, Keys.Down);
        Assert.Equal(3, player.Position.Row);
        Assert.Equal(2, player.Position.Column);

        MovementHandler.HandleMovement(board, Keys.Left);
        Assert.Equal(3, player.Position.Row);
        Assert.Equal(1, player.Position.Column);

        MovementHandler.HandleMovement(board, Keys.Right);
        Assert.Equal(3, player.Position.Row);
        Assert.Equal(2, player.Position.Column);
    }

    [Fact]
    public void PlayerCannotMoveOutsideBoard()
    {
        var board = new Board(5, 5);
        var player = board.player;
        board.PlaceEntity(new Coordinate(0, 0), player);
        int row = 0;
        int col = 0;

        MovementHandler.HandleMovement(board, Keys.Up);
        Assert.Equal(0, player.Position.Row);
        Assert.Equal(0, player.Position.Column);

        MovementHandler.HandleMovement(board, Keys.Left);
        Assert.Equal(0, player.Position.Row);
        Assert.Equal(0, player.Position.Column);

        row = 4;
        col = 4;
        board.PlaceEntity(new Coordinate(row, col), player);

        MovementHandler.HandleMovement(board, Keys.Down);
        Assert.Equal(4, player.Position.Row);
        Assert.Equal(4, player.Position.Column);

        MovementHandler.HandleMovement(board, Keys.Right);
        Assert.Equal(4, player.Position.Row);
        Assert.Equal(4, player.Position.Column);
    }

    [Theory]
    [InlineData(ConsoleKey.UpArrow, 1, 2)]
    [InlineData(ConsoleKey.DownArrow, 3, 2)]
    [InlineData(ConsoleKey.LeftArrow, 2, 1)]
    [InlineData(ConsoleKey.RightArrow, 2, 3)]
    public void ConsoleKeysMovePlayerInExpectedDirection(ConsoleKey key, int expectedRow, int expectedColumn)
    {
        var board = new Board(5, 5);
        board.PlaceEntity(new Coordinate(2, 2), board.player);

        MovementHandler.HandleMovement(board, key);

        Assert.Equal(new Coordinate(expectedRow, expectedColumn), board.player.Position);
    }

    [Fact]
    public void ConsoleUndoKeyRevertsPlayerMovement()
    {
        var board = new Board(5, 5);
        board.PlaceEntity(new Coordinate(2, 2), board.player);
        MovementHandler.HandleMovement(board, ConsoleKey.RightArrow);

        MovementHandler.HandleMovement(board, ConsoleKey.Z);

        Assert.Equal(new Coordinate(2, 2), board.player.Position);
    }

    [Fact]
    public void UnrelatedConsoleKeyDoesNotMovePlayer()
    {
        var board = new Board(5, 5);
        board.PlaceEntity(new Coordinate(2, 2), board.player);

        MovementHandler.HandleMovement(board, ConsoleKey.A);

        Assert.Equal(new Coordinate(2, 2), board.player.Position);
    }
    #endregion
}

using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;
using Microsoft.Xna.Framework.Input;

public class MovementHandler
{

    // Handles player movement on the board based on key input
    public static void HandleMovement(Board board, Keys key)
    {
        if (key == Keys.Z)
        {
            board.Undo();
            return;
        }

        var row = board.player.Position.Row;
        var col = board.player.Position.Column;

        // Use CanMove to check if the player can move to the target position
        var ROWS = board.Rows;
        var COLS = board.Cols;
        switch (key)
        {
            case Keys.Up:
                board.TryMoveEntity(board.player, new Coordinate(row - 1, col));
                break;
            case Keys.Down:
                board.TryMoveEntity(board.player, new Coordinate(row + 1, col));
                break;
            case Keys.Left:
                board.TryMoveEntity(board.player, new Coordinate(row, col - 1));
                break;
            case Keys.Right:
                board.TryMoveEntity(board.player, new Coordinate(row, col + 1));
                break;
        }
    }

    public static void HandleMovement(Board board, ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.Z: HandleMovement(board, Keys.Z); break;
            case ConsoleKey.UpArrow: HandleMovement(board, Keys.Up); break;
            case ConsoleKey.DownArrow: HandleMovement(board, Keys.Down); break;
            case ConsoleKey.LeftArrow: HandleMovement(board, Keys.Left); break;
            case ConsoleKey.RightArrow: HandleMovement(board, Keys.Right); break;
        }
    }
}
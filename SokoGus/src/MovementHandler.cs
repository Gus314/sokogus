using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;

public class MovementHandler
{

    // Handles player movement on the board based on key input
    public static void HandleMovement(Board board, ConsoleKey key)
    {
        if (key == ConsoleKey.Z)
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
            case ConsoleKey.UpArrow:
                board.TryMoveEntity(board.player, new Coordinate(row - 1, col));
                break;
            case ConsoleKey.DownArrow:
                board.TryMoveEntity(board.player, new Coordinate(row + 1, col));
                break;
            case ConsoleKey.LeftArrow:
                board.TryMoveEntity(board.player, new Coordinate(row, col - 1));
                break;
            case ConsoleKey.RightArrow:
                board.TryMoveEntity(board.player, new Coordinate(row, col + 1));
                break;
        }
    }
}
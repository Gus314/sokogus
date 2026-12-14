using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;

public class MovementHandler
{
    public static Coordinate GetPlayerPosition()
    {
        return Player.Instance.Position;
    }

    // Handles player movement on the board based on key input
    public static void HandleMovement(Board board, ConsoleKey key)
    {
        if (key == ConsoleKey.Z)
        {
            board.Undo();
            return;
        }

        var row = Player.Instance.Position.Row;
        var col = Player.Instance.Position.Column;

        // Use CanMove to check if the player can move to the target position
        var ROWS = board.Rows;
        var COLS = board.Cols;
        switch (key)
        {
            case ConsoleKey.UpArrow:
                board.TryMoveEntity(Player.Instance, new Coordinate(row - 1, col));
                break;
            case ConsoleKey.DownArrow:
                board.TryMoveEntity(Player.Instance, new Coordinate(row + 1, col));
                break;
            case ConsoleKey.LeftArrow:
                board.TryMoveEntity(Player.Instance, new Coordinate(row, col - 1));
                break;
            case ConsoleKey.RightArrow:
                board.TryMoveEntity(Player.Instance, new Coordinate(row, col + 1));
                break;
        }
    }
}
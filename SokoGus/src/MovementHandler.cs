using SokoGus;
using SokoGus.Entities;

public class MovementHandler
{
    public static void HandleMovement(Board board, ref int row, ref int col, ConsoleKey key)
    {

        var ROWS = board.Rows;
        var COLS = board.Cols;
        switch (key)
        {
            case ConsoleKey.UpArrow:
                if (row > 0)
                {
                    row--;
                    board.MoveEntity(row + 1, col, row, col, Player.Instance);
                }
                break;
            case ConsoleKey.DownArrow:
                if (row < ROWS - 1)
                {
                    row++;
                    board.MoveEntity(row - 1, col, row, col, Player.Instance);
                }
                break;
            case ConsoleKey.LeftArrow:
                if (col > 0)
                {
                    col--;
                    board.MoveEntity(row, col + 1, row, col, Player.Instance);
                }
                break;
            case ConsoleKey.RightArrow:
                if (col < COLS - 1)
                {
                    col++;
                    board.MoveEntity(row, col - 1, row, col, Player.Instance);
                }
                break;
        }
        row = Math.Max(0, Math.Min(row, ROWS - 1));
        col = Math.Max(0, Math.Min(col, COLS - 1)); 
    }
}
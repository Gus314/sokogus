using SokoGus;
using SokoGus.Entities;

public class MovementHandler
{
    public static (int, int) GetPlayerPosition(Board board)
    {
        for (int r = 0; r < board.Rows; r++)
        {
            for (int c = 0; c < board.Cols; c++)
            {
                if (board.GetEntitiesAt(r, c).Contains(Player.Instance))
                {
                    return (r, c);
                }
            }
        }
        return (0, 0);
    }

    // Handles player movement on the board based on key input
    public static void HandleMovement(Board board, ConsoleKey key)
    {
        var (row, col) = MovementHandler.GetPlayerPosition(board);

        bool IsWall(int r, int c) => board.GetEntitiesAt(r, c).Count > 0 && board.GetEntitiesAt(r, c)[^1] is Wall;
        var ROWS = board.Rows;
        var COLS = board.Cols;
        switch (key)
        {
            case ConsoleKey.UpArrow:
                if (row > 0)
                {
                    if (!IsWall(row - 1, col))
                    {
                        var prevRow = row;
                        row--;
                        board.MoveEntity(prevRow, col, row, col, Player.Instance);
                    }
                }
                break;
            case ConsoleKey.DownArrow:
                if (row < ROWS - 1)
                {
                    if (!IsWall(row + 1, col))
                    {
                        var prevRow = row;
                        row++;
                        board.MoveEntity(prevRow, col, row, col, Player.Instance);
                    }
                }
                break;
            case ConsoleKey.LeftArrow:
                if (col > 0)
                {
                    if (!IsWall(row, col - 1))
                    {
                        var prevCol = col;
                        col--;
                        board.MoveEntity(row, prevCol, row, col, Player.Instance);
                    }
                }
                break;
            case ConsoleKey.RightArrow:
                if (col < COLS - 1)
                {
                    if (!IsWall(row, col + 1))
                    {
                        var prevCol = col;
                        col++;
                        board.MoveEntity(row, prevCol   , row, col, Player.Instance);
                    }
                }
                break;
        }
        row = Math.Max(0, Math.Min(row, ROWS - 1));
        col = Math.Max(0, Math.Min(col, COLS - 1)); 
    }
}
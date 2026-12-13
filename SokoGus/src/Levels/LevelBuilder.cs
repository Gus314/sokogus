// Class to initialise and build levels for the game

using SokoGus;
using SokoGus.Entities;
namespace SokoGus.Levels;

public static class LevelBuilder
{
    public static Board BuildLevel(int rows, int cols)
    {
        const int ROWS = 24;
        const int COLS = 32;
        var board = new Board(ROWS, COLS);
        var row = 10;
        var col = 14;
        board.PlaceEntity(row, col, Player.Instance);
        // Place walls around the edges
        for (int i = 0; i < ROWS; i++)
        {
            board.PlaceEntity(i, 0, new Wall());
            board.PlaceEntity(i, COLS - 1, new Wall());
        }
        for (int j = 0; j < COLS; j++)
        {
            board.PlaceEntity(0, j, new Wall());
            board.PlaceEntity(ROWS - 1, j, new Wall());
        }
        // Place a wall in the centre
        board.PlaceEntity(ROWS / 2, COLS / 2, new Wall());  

        // Place some boulders for the player to push
        board.PlaceEntity(ROWS / 2 - 1, COLS / 2, new Boulder());
        board.PlaceEntity(ROWS / 2 + 1, COLS / 2, new Boulder());
        board.PlaceEntity(ROWS / 2, COLS / 2 - 1, new Boulder());
        board.PlaceEntity(ROWS / 2, COLS / 2 + 1, new Boulder());

        return board;
    }
}
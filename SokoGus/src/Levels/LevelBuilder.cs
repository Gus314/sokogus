// Class to initialise and build levels for the game

using SokoGus;
using SokoGus.Entities;
using SokoGus.Utilities;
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
        board.PlaceEntity(new Coordinate(row, col), board.player);
        // Place walls around the edges
        for (int i = 0; i < ROWS; i++)
        {
            board.PlaceEntity(new Coordinate(i, 0), new Wall());
            board.PlaceEntity(new Coordinate(i, COLS - 1), new Wall());
        }
        for (int j = 0; j < COLS; j++)
        {
            board.PlaceEntity(new Coordinate(0, j), new Wall());
            board.PlaceEntity(new Coordinate(ROWS - 1, j), new Wall());
        }
        // Place a wall in the centre
        board.PlaceEntity(new Coordinate(ROWS / 2, COLS / 2), new Wall());

        // Place some boulders for the player to push
        board.PlaceEntity(new Coordinate(ROWS / 2 - 1, COLS / 2), new Boulder());
        board.PlaceEntity(new Coordinate(ROWS / 2 + 1, COLS / 2), new Boulder());
        board.PlaceEntity(new Coordinate(ROWS / 2, COLS / 2 - 1), new Boulder());
        board.PlaceEntity(new Coordinate(ROWS / 2, COLS / 2 + 1), new Boulder());

        // Place some fire for the player to interact with
        board.PlaceEntity(new Coordinate(ROWS / 2 - 2, COLS / 2), new Fire());
        board.PlaceEntity(new Coordinate(ROWS / 2 + 2, COLS / 2), new Fire());

        // Place a teleporter and its destination
        var destination = new Destination();
        var teleporter = new Teleporter(destination);
        board.PlaceEntity(new Coordinate(ROWS / 2 - 3, COLS / 2), teleporter);
        board.PlaceEntity(new Coordinate(ROWS / 2 + 3, COLS / 2), destination);

        // Place two goals
        board.PlaceEntity(new Coordinate(10, 10), new Goal());
        board.PlaceEntity(new Coordinate(14, 14), new Goal());

        // Place some conveyors for the player to interact with
        board.PlaceEntity(new Coordinate(ROWS / 2 - 1, COLS / 2 - 1), new Conveyor(Direction.Up));
        board.PlaceEntity(new Coordinate(ROWS / 2 - 1, COLS / 2 + 1), new Conveyor(Direction.Down));
        board.PlaceEntity(new Coordinate(ROWS / 2 + 1, COLS / 2 - 1), new Conveyor(Direction.Left));
        board.PlaceEntity(new Coordinate(ROWS / 2 + 1, COLS / 2 + 1), new Conveyor(Direction.Right));

        // Place two paired portals
        var portal1 = new Portal();
        var portal2 = new Portal();
        portal1.RegisterPortalPair(portal2);
        board.PlaceEntity(new Coordinate(6, 6), portal1);
        board.PlaceEntity(new Coordinate(18, 18), portal2);

        return board;
    }
}
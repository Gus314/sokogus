using SokoGus.Entities;
using SokoGus;

var board = new Board(24, 32);
board.PlaceEntity(12, 16, Player.Instance);
board.Display();
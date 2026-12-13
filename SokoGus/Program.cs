using SokoGus.Entities;
using SokoGus;

const int ROWS = 24;
const int COLS = 32;
var board = new Board(ROWS, COLS);
var row = 12;
var col = 16;
board.PlaceEntity(row, col, Player.Instance);

while(true){
  Thread.Sleep(100);
  Console.Clear();
  board.Display();
  Console.SetCursorPosition(0, 0);
  
  MovementHandler.HandleMovement(board, ref row, ref col, Console.ReadKey(true).Key);
}


using System;
using System.Collections.Generic;
using SokoGus.Entities;

/*
Title:
Add Pushable Boulders

Context:
The ability to push boulders should make for a much more interesting game.

In Scope:
1. Create a boulder entity, represented by 'o'.
2. If the player attempts to move into a boulder and there is nothing
in the way, it should be moved in the same direction the player just moved.
3. If the player attempts to move into a boulder and there is something in the
way, the player should not be able to move.
4. Initialise the game with a board containing 4 boulders, none against edges.

Out of Scope:
N/A

Dependencies:
undo

Acceptance Criteria:
1. The game initialises with a board containing 4 boulders, none against
edges.
2. The boulders are represented by 'o'.
3. If the player attempts to move into a boulder and there is nothing
in the way, it should be moved in the same direction the player just moved.
4. If the player attempts to move into a boulder and there is something in the
way, the player should not be able to move.
*/

namespace SokoGus;

public class Board
{   
    private const int UNDO_BUFFER_SIZE = 256;
    private readonly List<Entity>[,] _grid;
    private readonly Dictionary<Entity, Action<(int, int)>> _entityPositionSetters;
    public int Rows { get; }
    public int Cols { get; }
    private readonly DropoutStack<List<(Entity, Entity)>> _undoStack = new DropoutStack<List<(Entity, Entity)>>(UNDO_BUFFER_SIZE);

    private void RecordMove(List<(Entity, Entity)> moveList)
    {
        if (moveList.Count > 0)
        {
            _undoStack.Push(moveList);
        }
    }

    public void Undo()
    {
        // Note: This may get messy once we include more complex interactions.
        if (_undoStack.Count == 0) return;
        var moveList = _undoStack.Pop();
        
        foreach (var (entity, previousState) in moveList)
        {
            var (row, col) = GetEntityPosition(entity);
            RemoveEntity(row, col, entity);
            PlaceEntity(previousState.Position.Item1, previousState.Position.Item2, entity);
            if (_entityPositionSetters.ContainsKey(entity))
            {
                _entityPositionSetters[entity](previousState.Position);
            }
        }
        // Do not record the move again to avoid infinite loop.
    }

    public Board(int height, int width)
    {
        Rows = height;
        Cols = width;
        _grid = new List<Entity>[height, width];
        _entityPositionSetters = new Dictionary<Entity, Action<(int, int)>>();

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                _grid[i, j] = new List<Entity>();
            }
        }
    }

    public void PlaceEntity(int row, int col, Entity entity)
    {
        _grid[row, col].Add(entity);
        if (!_entityPositionSetters.ContainsKey(entity))
        {
            _entityPositionSetters[entity] = entity.RegisterBoard(this);
        }
        _entityPositionSetters[entity]((row, col));
    }

    private void RemoveEntity(int row, int col, Entity entity)
    {
        _grid[row, col].Remove(entity);
    }

    public void MoveEntity(Entity entity, int newRow, int newCol)
    {
        if(!CanMoveEntity(entity, newRow, newCol)) return;

        var (row, col) = GetEntityPosition(entity);
        MoveEntity(row, col, newRow, newCol, entity);
    }

    public bool CanMoveEntity(Entity entity, int newRow, int newCol)
    {
        // Cannot move entity into wall
        if (newRow >= 0 && newRow < Rows && newCol >= 0 && newCol < Cols)
        {
            var targetCell = _grid[newRow, newCol];
            foreach (var entityInCell in targetCell)
            {
                if (entityInCell is Wall)
                {
                    return false;
                }
            }
        }

        if (entity is Boulder)
        {
            // Cannot move boulder if the next cell is out of bounds 
            // or a wall
            if (newRow >= 0 && newRow < Rows && newCol >= 0 && newCol < Cols)
            {
                var nextCell = _grid[newRow, newCol];
                // Check if the next cell contains a wall, or a boulder, not only looking at the last index
                foreach (var entityInCell in nextCell)
                {
                    if (entityInCell is Wall|| entityInCell is Boulder)
                    {
                        return false;
                    }
                }
                return true;
            }

            return false;
        }
        return true;
    }

    public void MoveEntity(int row, int col, int newRow, int newCol, Entity entity)
    {
        if (row == newRow && col == newCol) return;
        var moveList = new List<(Entity, Entity)>();

        // If the player is moving onto a boulder, check if it can be pushed.
        if (entity is Player && _grid[newRow, newCol].Count > 0 && _grid[newRow, newCol][^1] is Boulder boulder)
        {
            var boulderNewRow = newRow + (newRow - row);
            var boulderNewCol = newCol + (newCol - col);
            if (!CanMoveEntity(boulder, boulderNewRow, boulderNewCol))
            {
                return; // Cannot move the player if the boulder cannot be pushed.
            }

            // Move the boulder first before moving the player.
            var previousState = boulder.Clone();
            _grid[newRow, newCol].Remove(boulder);
            _grid[boulderNewRow, boulderNewCol].Add(boulder);
            if (_entityPositionSetters.ContainsKey(boulder))
            {
                _entityPositionSetters[boulder]((boulderNewRow, boulderNewCol));
            }
            moveList.Add((boulder, previousState));
        }


        if (_grid[row, col].Remove(entity))
        {
            var previousState = entity.Clone();
            _grid[newRow, newCol].Add(entity);  
            if (_entityPositionSetters.ContainsKey(entity))
            {
                _entityPositionSetters[entity]((newRow, newCol));
            }
            moveList.Add((entity, previousState));
            RecordMove(moveList); 
        }
    }

    public void Display()
    {
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Cols; j++)
            {
                var entities = _grid[i, j];
                Console.Write(entities.Count == 0 ? '.' : entities[^1].Representation);
            }
            Console.WriteLine();
        }
    }

    public IReadOnlyList<Entity> GetEntitiesAt(int row, int col)
    {
        return _grid[row, col];
    }

    public (int, int) GetEntityPosition(Entity entity)
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                if (_grid[r, c].Contains(entity))
                {
                    return (r, c);
                }
            }
        }
        return (0, 0);
    }
}

using System;
using System.Collections.Generic;
using SokoGus.Entities;
using SokoGus.Utilities;

// Replaces (row, col) with new coordinates for entities


namespace SokoGus;

public class Board
{   
    private const int UNDO_BUFFER_SIZE = 256;
    private readonly List<Entity>[,] _grid;
    private readonly Dictionary<Entity, Action<Coordinate>> _entityPositionSetters;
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
            var pos = GetEntityPosition(entity);
            RemoveEntity(pos.Row, pos.Column, entity);
            PlaceEntity(previousState.Position, entity);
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
        _entityPositionSetters = new Dictionary<Entity, Action<Coordinate>>();

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                _grid[i, j] = new List<Entity>();
            }
        }
    }

    public void PlaceEntity(Coordinate coordinate, Entity entity)
    {
        var row = coordinate.Row;
        var col = coordinate.Column;
        _grid[row, col].Add(entity);
        if (!_entityPositionSetters.ContainsKey(entity))
        {
            _entityPositionSetters[entity] = entity.RegisterBoard(this);
        }
        _entityPositionSetters[entity](new Coordinate(row, col));
    }

    private void RemoveEntity(int row, int col, Entity entity)
    {
        _grid[row, col].Remove(entity);
    }

    public bool TryMoveEntity(Entity entity, Coordinate newPosition)
    {
        if(!CanMoveEntity(entity, newPosition.Row, newPosition.Column)) return false;

        var currentPosition = GetEntityPosition(entity);
        var moveList = new List<(Entity, Entity)>();

        // If the target cell has a pushable entity, attempt to push it.
        var targetCell = _grid[newPosition.Row, newPosition.Column];
        if (targetCell.Count > 0 && targetCell[^1].IsPushable)
        {
            var pushable = targetCell[^1];
            var pushableNewRow = newPosition.Row + (newPosition.Row - currentPosition.Row);
            var pushableNewCol = newPosition.Column + (newPosition.Column - currentPosition.Column);
            // Movability checks already consider chain validity.
            var previousState = pushable.Clone();
            RemoveEntity(newPosition.Row, newPosition.Column, pushable);
            PlaceEntity(new Coordinate(pushableNewRow, pushableNewCol), pushable);
            moveList.Add((pushable, previousState));
        }

        var entityPreviousState = entity.Clone();
        RemoveEntity(currentPosition.Row, currentPosition.Column, entity);
        PlaceEntity(newPosition, entity);
        moveList.Add((entity, entityPreviousState));
        RecordMove(moveList);
        return true;
    }

    private bool CanMoveEntity(Entity entity, int newRow, int newCol)
    {
        if (newRow < 0 || newRow >= Rows || newCol < 0 || newCol >= Cols)
        {
            return false;
        }

        // If the target cannot be entered then it must be pushable.
        var targetCell = _grid[newRow, newCol];
        if(targetCell.Count == 0)
        {
            return true;
        }

        if (targetCell.Count > 0 && targetCell[^1].CanEnter)
        {
            return true;
        }
        
        if (entity.IsPushable)
        {   // If the entity itself is pushable, it cannot move into an occupied cell.
            return false;
        }

        // An entity can be moved if the target can be pushed but only 
        // if the chain of pushes can be successfully completed.
        if (targetCell.Count > 0 && targetCell[^1].IsPushable)
        {
            var pushable = targetCell[^1];
            var pushableNewRow = newRow + (newRow - entity.Position.Row);
            var pushableNewCol = newCol + (newCol - entity.Position.Column);
            if (CanMoveEntity(pushable, pushableNewRow, pushableNewCol))
            {
                return true;
            }
        }

        return false;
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

    public Coordinate GetEntityPosition(Entity entity)
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                if (_grid[r, c].Contains(entity))
                {
                    return new Coordinate(r, c);
                }
            }
        }
        return new Coordinate(0, 0);
    }
}

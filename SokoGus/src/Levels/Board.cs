using System;
using System.Collections.Generic;
using SokoGus.Entities;

namespace SokoGus;

public class Board
{
    private const int UNDO_BUFFER_SIZE = 256;
    private readonly List<Entity>[,] _grid;
    private readonly Dictionary<Entity, Action<(int, int)>> _entityPositionSetters;
    public int Rows { get; }
    public int Cols { get; }
    private readonly DropoutStack<(Entity, Entity)> _undoStack = new DropoutStack<(Entity, Entity)>(UNDO_BUFFER_SIZE);

    private void RecordMove(Entity entity, Entity previousState)
    {
        _undoStack.Push((entity, previousState));
    }

    public void Undo()
    {
        // Note: This may get messy once we include more complex interactions.
        if (_undoStack.Count == 0) return;
        var (entity, previousState) = _undoStack.Pop();
        var (row, col) = GetEntityPosition(entity);
        RemoveEntity(row, col, entity);
        PlaceEntity(previousState.Position.Item1, previousState.Position.Item2, entity);
        if (_entityPositionSetters.ContainsKey(entity))
        {
            _entityPositionSetters[entity](previousState.Position);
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
        var (row, col) = GetEntityPosition(entity);
        MoveEntity(row, col, newRow, newCol, entity);
    }

    public void MoveEntity(int row, int col, int newRow, int newCol, Entity entity)
    {
        if (row == newRow && col == newCol) return;

        if (_grid[row, col].Remove(entity))
        {
            var previousState = entity.Clone();
            _grid[newRow, newCol].Add(entity);
            if (_entityPositionSetters.ContainsKey(entity))
            {
                _entityPositionSetters[entity]((newRow, newCol));
            }
            RecordMove(entity, previousState);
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

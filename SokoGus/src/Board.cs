using System;
using System.Collections.Generic;
using SokoGus.Entities;

namespace SokoGus;

public class Board
{
    private readonly List<Entity>[,] _grid;

    public int Rows { get; }
    public int Cols { get; }

    public Board(int height, int width)
    {
        Rows = height;
        Cols = width;
        _grid = new List<Entity>[height, width];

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
    }

    public void MoveEntity(int row, int col, int newRow, int newCol, Entity entity)
    {
        if (row == newRow && col == newCol) return;

        if (_grid[row, col].Remove(entity))
        {
            _grid[newRow, newCol].Add(entity);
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
}

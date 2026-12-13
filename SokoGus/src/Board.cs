using System;
using SokoGus.Entities;
namespace SokoGus;

public class Board
{
    private readonly int _height;
    private readonly int _width;
    private readonly Entity[,][] _grid;

    public Board(int height, int width)
    {
        _height = height;
        _width = width;
        _grid = new Entity[height, width][];
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                _grid[i, j] = Array.Empty<Entity>();
            }
        }
    }

    public void PlaceEntity(int row, int col, Entity entity)
    {
        var entities = _grid[row, col];
        Array.Resize(ref entities, entities.Length + 1);
        entities[^1] = entity;
        _grid[row, col] = entities;
    }

    public void Display()
    {
        for (int i = 0; i < _height; i++)
        {
            for (int j = 0; j < _width; j++)
            {
                var entities = _grid[i, j];
                if (entities.Length == 0)
                {
                    Console.Write('.');
                }
                else
                {
                    Console.Write(entities[^1].Representation);
                }
            }
            Console.WriteLine();
        }
    }

    public IEnumerable<Entity> GetEntitiesAt(int v1, int v2)
    {
        return _grid[v1, v2];
    }
}
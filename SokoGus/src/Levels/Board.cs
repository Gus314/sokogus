using System;
using System.Collections.Generic;
using SadConsole;
using SadRogue.Primitives;
using SokoGus.Entities;
using SokoGus.Utilities;

// Replaces (row, col) with new coordinates for entities


namespace SokoGus;

public class Board
{
    private const int UNDO_BUFFER_SIZE = 256;
    private readonly List<Entity>[,] _grid;
    public int Rows { get; }
    public int Cols { get; }
    private readonly UndoStack _undoStack = new UndoStack(UNDO_BUFFER_SIZE);

    public Player player { get; private set; }
    private int actionDepth = 0; // Tracks the depth of nested actions for undo purposes.

    public void Undo()
    {
        // Note: This may get messy once we include more complex interactions.
        if (_undoStack.Count == 0) return;
        var boardDiff = _undoStack.Pop();

        List<(int Frequency, int Duration)> undoSound =
        new(){
            (580, 30), // High blip
            (390, 30)  // Quick drop down
        };
        Sounds.Play(undoSound);

        foreach (var entity in boardDiff.Item2)
        {
            RemoveEntity(entity.Position, entity);
        }

        foreach (var entity in boardDiff.Item1)
        {
            PlaceEntity(entity.Position, entity);
            if (entity is Player)
            {
                player = (Player)entity;
            }
        }
    }

    public Board(int height, int width)
    {
        player = new Player();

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

    public bool AreAllGoalsFilled()
    {
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                foreach (var entity in _grid[r, c])
                {
                    if (entity is Goal goal && !goal.IsFilled)
                    {
                        return false;
                    }
                }
            }
        }
        return true;
    }

    public void PlaceEntity(Coordinate coordinate, Entity entity)
    {
        var row = coordinate.Row;
        var col = coordinate.Column;
        _grid[row, col].Add(entity);

        // This is required for undo to work.
        entity.RegisterBoard(this);
        entity.Position = coordinate;
    }

    private void RemoveEntity(Coordinate coordinate, Entity entity)
    {
        var row = coordinate.Row;
        var col = coordinate.Column;
        if (!_grid[row, col].Remove(entity))
        {
            throw new InvalidOperationException("Entity not found at the specified position.");
        }
    }

    public void RemoveEntity(Entity entity)
    {
        _grid[entity.Position.Row, entity.Position.Column].Remove(entity);
    }

    private void UpdateContactables(Coordinate coordinate, Entity entity)
    {
        // It is possible for the contactables list to change during iteration, 
        // eg if fire destroys a boulder, so we keep trying until no changes occur.
        var contactables = _grid[coordinate.Row, coordinate.Column];
        var keepTrying = true;
        while (keepTrying)
        {
            var initialCount = contactables.Count;
            for (var i = 0; i < contactables.Count; i++)
            {
                // Skip entities that are no longer at the current coordinate or are the same as the entity being moved.
                if (!contactables.Contains(entity))
                    return;

                if (ReferenceEquals(contactables[i], entity))
                    continue;

                if (contactables.Count > i)
                {
                    contactables[i].OnContact(entity);
                }
            }
            keepTrying = contactables.Count != initialCount; // Continue if the count changed.
        }
    }

    public bool TryMoveEntity(Entity entity, Coordinate newPosition)
    {
        actionDepth++;
        var oldLastMove = entity.LastMove;
        var currentPosition = GetEntityPosition(entity);
        var oldBoard = DeepClone();
        entity.LastMove = newPosition.DirectionFrom(currentPosition);

        if (!CanMoveEntity(entity, newPosition.Row, newPosition.Column))
        {
            actionDepth--;
            entity.LastMove = oldLastMove; // Restore last move.

            List<(int Frequency, int Duration)> blockedMove =
                [
                    (165, 35), // Initial contact
                    (110, 55)  // Dull thud
                ];
            Sounds.Play(blockedMove);
            return false;
        }

        // If the target cell has a pushable entity, attempt to push it.
        var targetCell = _grid[newPosition.Row, newPosition.Column];
        if (targetCell.Count > 0 && targetCell[^1].IsPushable)
        {
            var pushable = targetCell[^1];
            var pushableNewRow = newPosition.Row + (newPosition.Row - currentPosition.Row);
            var pushableNewCol = newPosition.Column + (newPosition.Column - currentPosition.Column);
            // Movability checks already consider chain validity.
            var previousState = pushable.Clone();
            RemoveEntity(new Coordinate(newPosition.Row, newPosition.Column), pushable);
            PlaceEntity(new Coordinate(pushableNewRow, pushableNewCol), pushable);
            UpdateContactables(new Coordinate(pushableNewRow, pushableNewCol), pushable);
            Sounds.Play(GetBoulderPushNotes());
        }

        var entityPreviousState = entity.Clone();
        RemoveEntity(currentPosition, entity);
        PlaceEntity(newPosition, entity);
        UpdateContactables(new Coordinate(newPosition.Row, newPosition.Column), entity);

        actionDepth--;
        if (actionDepth == 0)
        {
            _undoStack.PushDiff(oldBoard, this.DeepClone());
        }
        return true;
    }

    static List<(int Frequency, int Duration)> GetBoulderPushNotes()
    {
        var rng = new Random();
        var notes = new List<(int Frequency, int Duration)>
    {
        (45, 15) // Initial push impact
    };

        // 5 low, gritty scrape steps
        for (int i = 0; i < 3; i++)
        {
            notes.Add((rng.Next(40, 65), rng.Next(5, 15)));
        }

        // Final heavy settle
        notes.Add((75, 15));
        return notes;
    }

    private Board DeepClone()
    {
        var clone = new Board(Rows, Cols);
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                foreach (var entity in _grid[r, c])
                {
                    clone.PlaceEntity(new Coordinate(r, c), entity.Clone());
                }
            }
        }
        return clone;
    }

    private bool CanMoveEntity(Entity entity, int newRow, int newCol)
    {
        if (newRow < 0 || newRow >= Rows || newCol < 0 || newCol >= Cols)
        {
            return false;
        }

        // If the target cannot be entered then it must be pushable.
        var targetCell = _grid[newRow, newCol];
        if (targetCell.Count == 0)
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

    public Entity? TopEntity(IReadOnlyList<Entity> entities)
    {
        // Return entity at highest depth
        if (entities.Count == 0)
        {
            return null;
        }
        Entity topEntity = entities[0];
        for (int i = 1; i < entities.Count; i++)
        {
            if (entities[i].Depth > topEntity.Depth)
            {
                topEntity = entities[i];
            }
        }
        return topEntity;
    }

    public void Render(ICellSurface surface, int offsetX = 0, int offsetY = 0)
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                var topEntity = TopEntity(_grid[row, col]);
                var cell = surface[offsetX + col, offsetY + row];
                cell.GlyphCharacter = topEntity?.Representation ?? '.';
                cell.Foreground = topEntity == null ? new Color(45, 45, 45) : GetColor(topEntity.Color);
                cell.Background = Color.Black;
            }
        }
        surface.IsDirty = true;
    }

    private static Color GetColor(ConsoleColor color) => color switch
    {
        ConsoleColor.Black => Color.Black,
        ConsoleColor.DarkBlue => new Color(0, 0, 128),
        ConsoleColor.DarkGreen => new Color(0, 128, 0),
        ConsoleColor.DarkCyan => new Color(0, 128, 128),
        ConsoleColor.DarkRed => new Color(128, 0, 0),
        ConsoleColor.DarkMagenta => new Color(128, 0, 128),
        ConsoleColor.DarkYellow => new Color(128, 128, 0),
        ConsoleColor.Gray => new Color(192, 192, 192),
        ConsoleColor.DarkGray => new Color(128, 128, 128),
        ConsoleColor.Blue => Color.Blue,
        ConsoleColor.Green => Color.Lime,
        ConsoleColor.Cyan => Color.Cyan,
        ConsoleColor.Red => Color.Red,
        ConsoleColor.Magenta => Color.Magenta,
        ConsoleColor.Yellow => Color.Yellow,
        ConsoleColor.White => Color.White,
        _ => Color.White
    };

    public IReadOnlyList<Entity> GetEntitiesAt(int row, int col)
    {
        return _grid[row, col];
    }

    public IReadOnlyList<Entity> GetEntitiesAt(Coordinate coordinate)
    {
        var row = coordinate.Row;
        var col = coordinate.Column;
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

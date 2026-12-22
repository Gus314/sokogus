using System;
using System.Collections.Generic;
using Sisyphus.Entities;
using Sisyphus.Utilities;

// Replaces (row, col) with new coordinates for entities


namespace Sisyphus;

public class Board
{
    private const int UNDO_BUFFER_SIZE = 256;
    private readonly List<Entity>[,] _grid;
    public int Rows { get; }
    public int Cols { get; }
    private readonly UndoStack _undoStack = new UndoStack(UNDO_BUFFER_SIZE);

    public Player player { get; private set; }
    private int actionDepth = 0; // Tracks the depth of nested actions for undo purposes.

    public void Undo(bool playSound = true)
    {
        // Note: This may get messy once we include more complex interactions.
        if (_undoStack.Count == 0) return;
        var boardDiff = _undoStack.Pop();

        if (playSound)
        {
            List<(int Frequency, int Duration)> undoSound =
            new(){
                (580, 30), // High blip
                (390, 30)  // Quick drop down
            };
            Sounds.Play(undoSound);
        }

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
                    entity.OnContact(contactables[i]);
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
            pushable.LastMove = newPosition.DirectionFrom(currentPosition);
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

        // If there is a boulder on the player's position, undo
        var playerPosition = player.Position;
        var cell = _grid[playerPosition.Row, playerPosition.Column];
        if (cell.Any(e => e is Boulder))
        {
            // Undo the last move
            Undo(false);
            return false;
        }


        return true;
    }

    public List<Conveyor> GetConveyors()
    {
        var conveyors = new List<Conveyor>();
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                foreach (var entity in _grid[r, c])
                {
                    if (entity is Conveyor conveyor)
                    {
                        conveyors.Add(conveyor);
                    }
                }
            }
        }
        return conveyors;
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
            // An exploder can always be pushed.
            if (targetCell[^1] is Exploder || CanMoveEntity(pushable, pushableNewRow, pushableNewCol))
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

using System;
using Sisyphus;
using Sisyphus.Entities;

public class UndoStack
{
    private readonly int _capacity;
    private readonly Stack<(List<Entity>, List<Entity>)> _stack;

    public UndoStack(int capacity)
    {
        _capacity = capacity;
        _stack = new Stack<(List<Entity>, List<Entity>)>(capacity);
    }

    public int Count => _stack.Count;

    public void PushDiff(Board oldBoard, Board newBoard)
    {


        var diff = (new List<Entity>(), new List<Entity>());
        // Compare oldBoard and newBoard to generate the diff.
        for (int r = 0; r < oldBoard.Rows; r++)
        {
            for (int c = 0; c < oldBoard.Cols; c++)
            {
                var oldEntities = oldBoard.GetEntitiesAt(r, c);
                var newEntities = newBoard.GetEntitiesAt(r, c);
                // Note entities may not be ordered so we must use containment instead
                foreach (var oldEntity in oldEntities)
                {
                    if (!newEntities.Contains(oldEntity))
                    {
                        diff.Item1.Add(oldEntity);
                    }

                    // Conveyor rotation changes should be tracked as well.
                    if (oldEntity is Conveyor oldConveyor)
                    {
                        var newConveyor = newEntities.OfType<Conveyor>().FirstOrDefault();
                        if (newConveyor != null && newConveyor.Facing != oldConveyor.Facing)
                        {
                            diff.Item1.Add(oldConveyor);
                            diff.Item2.Add(newConveyor);
                        }
                    }
                }
                foreach (var newEntity in newEntities)
                {
                    if (!oldEntities.Contains(newEntity))
                    {
                        diff.Item2.Add(newEntity);
                    }
                }
                continue;
            }
        }
        _stack.Push(diff);
    }

    public (List<Entity>, List<Entity>) Pop()
    {
        return _stack.Pop();
    }
}
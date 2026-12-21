using SokoGus.Entities;
using SokoGus.Utilities;
using Color = SadRogue.Primitives.Color;

public class Conveyor : Entity
{
    public override Color Color => Color.Gray;
    public override uint Depth => 0;

    public Conveyor(Direction facing)
    {
        Facing = facing;
    }

    public Direction Facing { get; set; }

    public override char Representation => Facing switch
    {
        Direction.Up => '^',
        Direction.Down => 'v',
        Direction.Left => '<',
        Direction.Right => '>',
        _ => throw new NotImplementedException()
    };

    public override void OnContact(Entity entity)
    {
        var currentPosition = board.GetEntityPosition(entity);
        var nextPosition = currentPosition.Move(Facing);
        board.TryMoveEntity(entity, nextPosition);
    }

    public override bool IsPushable => false;

    public override bool CanEnter => true;
}
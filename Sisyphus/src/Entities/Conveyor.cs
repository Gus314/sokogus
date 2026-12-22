using Sisyphus.Entities;
using Sisyphus.Utilities;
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
        if (entity is Boulder && board.player.Position == nextPosition)
        {
            // Prevent pushing the boulder into the player's position.
            return;
        }

        if (board.TryMoveEntity(entity, nextPosition))
        {
            var conveyorSound = new List<(int freq, int durationMs)>
                {
                    (85, 12),   // Low motor engage
                    (110, 12),  // Belt tension
                    (140, 12),  // Roller spin-up
                    (175, 12),
                    (210, 12),  // Peak whir
                    (0, 12),    // Crisp mechanical gap
                    (125, 12),  // Gear catch
                    (90, 16)    // Settling thud
                };
            Sounds.Play(conveyorSound);
        }
    }

    public override bool IsPushable => false;

    public override bool CanEnter => true;
}
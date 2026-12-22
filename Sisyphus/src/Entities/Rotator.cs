using SadRogue.Primitives;
using Sisyphus.Entities;
using Sisyphus.Utilities;

public class Rotator : Entity
{
    public override char Representation => 'R';

    public override bool IsPushable => false;
    public override bool CanEnter => true;
    public override Color Color => Color.Gray;

    public override uint Depth => 0;

    public override void OnContact(Entity other)
    {
        var conveyors = board.GetConveyors();
        foreach (var c in conveyors)
        {
            c.Facing = c.Facing.RotateClockwise();
        }

        var switchClickSound = new List<(int frequency, int duration_in_ms)>
            {
                // Initial crisp "tick"
                (3200, 10), (1400, 10),
                
                // Tiny mechanical travel gap (37 Hz is safe for Console.Beep)
                (37, 15),
                
                // Secondary "tock" as the switch settles
                (2100, 10), (950, 10)
            };
        Sounds.Play(switchClickSound);
    }
}

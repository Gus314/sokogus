using SadRogue.Primitives;
using Sisyphus.Entities;

public class Ice : Entity
{
    public override char Representation => 'I';

    public override bool IsPushable => false;
    public override bool CanEnter => true;
    public override Color Color => Color.Cyan;

    public override uint Depth => 0;

    public override void OnContact(Entity other)
    {
        if (other is not Player)
        {
            if (board.TryMoveEntity(other, other.Position.Move(other.LastMove)))
            {
                var iceSlide = new List<(int freq, int duration_ms)>
                {
                    (1100, 15),
                    (1350, 15),
                    (1200, 15),
                    (1650, 20),
                    (2100, 20),
                    (2600, 30),
                    (3200, 30)
                };
                Sounds.Play(iceSlide);
            }

            return;
        }

        // other is Player, ice breaks
        board.RemoveEntity(this);
        board.PlaceEntity(this.Position, new Wall());

        var iceBreakSound = new List<(int frequency, int duration_in_ms)>
        {
            // Initial sharp crack
            (4800, 10), (7200, 10), (3100, 10),
            
            // Tiny pause (37 Hz is the lowest safe Console.Beep frequency)
            (37, 15),
            
            // Secondary fracture & scattering shards
            (6100, 10), (3900, 10), (5400, 10), (2800, 10),
            (4600, 10), (2400, 10), (3800, 15), (2100, 15),
            (3200, 15)
        };
        Sounds.Play(iceBreakSound);
    }
}

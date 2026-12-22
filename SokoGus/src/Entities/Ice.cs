using SadRogue.Primitives;
using SokoGus.Entities;

public class Ice : Entity
{
    public override char Representation => 'I';

    public override bool IsPushable => false;
    public override bool CanEnter => true;
    public override Color Color => Color.Cyan;

    public override uint Depth => 0;

    public override void OnContact(Entity other)
    {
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

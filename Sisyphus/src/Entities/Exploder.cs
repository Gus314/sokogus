using SadRogue.Primitives;
using Sisyphus.Entities;

public class Exploder : Entity
{
    public override char Representation => 'E';

    public override bool IsPushable => true;
    public override bool CanEnter => false;
    public override Color Color => Color.Orange;

    public override uint Depth => 1;

    public override void OnContact(Entity other)
    {
        board.RemoveEntity(other);
        board.RemoveEntity(this);
        var explosion = new List<(int freq, int duration_ms)>
            {
                (110, 10),   // transient punch
                (65,  15),   // chest thump
                (190, 10),   // crackle spike
                (52,  20),   // sub drop
                (140, 10),   // debris scatter
                (44,  25),   // low rumble
                (95,  12),   // mid wash
                (38,  25),   // tail
                (60,  15),   // final decay
                (37,  8),    // cutoff (total: 150ms)
            };
        Sounds.Play(explosion);
    }
}

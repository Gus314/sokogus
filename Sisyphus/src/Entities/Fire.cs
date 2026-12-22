using SadRogue.Primitives;
using Sisyphus.Entities;

public class Fire : Entity
{
    public override char Representation => 'F';

    public override bool IsPushable => false;
    public override bool CanEnter => true;
    public override Color Color => Color.Red;

    public override uint Depth => 0;

    public override void OnContact(Entity other)
    {
        if (other is Boulder)
        {
            board.RemoveEntity(other);
            var rng = new Random();
            Sounds.Play(Enumerable.Range(0, 20)
                .Select(_ => (frequency: rng.Next(120, 480), duration: 25))
                .ToList());
        }
    }

}

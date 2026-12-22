using SadRogue.Primitives;
using Sisyphus.Entities;

public class Goal : Entity
{
    public bool IsFilled => board.GetEntitiesAt(Position).Any(e => e is Boulder);

    public override char Representation => IsFilled ? 'G' : 'g';

    public override bool IsPushable => false;

    public override bool CanEnter => true;

    public override Color Color => IsFilled ? Color.Lime : Color.Yellow;
    public override uint Depth => 0;
}
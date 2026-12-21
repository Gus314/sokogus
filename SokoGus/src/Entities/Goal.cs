using SokoGus.Entities;

public class Goal : Entity
{
    public bool IsFilled => board.GetEntitiesAt(Position).Any(e => e is Boulder);

    public override char Representation => IsFilled ? 'G' : 'g';

    public override bool IsPushable => false;

    public override bool CanEnter => true;

    public override ConsoleColor Color => IsFilled ? ConsoleColor.Green : ConsoleColor.Yellow;
    public override uint Depth => 0;
}
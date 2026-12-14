using SokoGus.Entities;

public class Fire : Entity
{
    public override char Representation => 'F';

    public override bool IsPushable => false;
    public override bool CanEnter => true;

    public override void OnContact(Entity other)
    {
        if (other is Boulder)
        {
            board.RemoveEntity(other);
        }
    }

}

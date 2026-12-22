using SadRogue.Primitives;
using Sisyphus.Entities;
using Sisyphus.Utilities;

public class Portal : Entity
{
    public override bool IsPushable => false;

    public override uint Depth => 0;
    public override bool CanEnter => true;
    public override char Representation => 'P';

    public override Color Color => Color.Magenta;

    public void RegisterPortalPair(Portal other)
    {
        PairedPortal = other;
        other.PairedPortal = this;
    }
    public Portal PairedPortal { get; private set; }

    public override void OnContact(Entity entity)
    {
        if (PairedPortal != null)
        {
            var newPosition = PairedPortal.Position.Move(entity.LastMove);
            // If the destination has a pushable entity, attempt to push it.
            var targetCell = board.GetEntitiesAt(PairedPortal.Position.Move(entity.LastMove));
            if (targetCell.Count > 0 && targetCell[^1].IsPushable)
            {
                var pushable = targetCell[^1];
                var pushableNewPosition = pushable.Position.Move(entity.LastMove);
                board.TryMoveEntity(pushable, pushableNewPosition);
            }

            if (board.TryMoveEntity(entity, newPosition))
            {
                Sounds.Play(new List<(int frequency, int duration)>
                {
                    (392, 250), // G4
                    (370, 250), // F#4
                    (349, 250), // F4
                    (330, 600)  // E4
                });
            }
            else
            {   // If the entity cannot enter the portal, move it back.
                var originalPosition = entity.Position.Move(entity.LastMove.RotateHalfCircle());
                board.TryMoveEntity(entity, originalPosition);
            }
        }
    }
}
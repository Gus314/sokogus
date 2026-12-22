using SadRogue.Primitives;
using Sisyphus.Entities;
using Sisyphus.Utilities;

/*
Title:
Add two-way portals

Context:
Portal act as two-way teleporters.

In Scope:
1. Add two-way portal entries.
2. Ensure that undo works correctly after an entity interacts with a portal.
3. To prevent infinite loops, the entity must move in the 
direction it was previously moving.

Out of Scope:
Any other changes not related to two-way portals.

Dependencies:
N/A

Acceptance Criteria:
1. Two-way portals can be placed on the board.
2. Entities are teleported to the paired portal when stepping onto a portal.
3. Undo works correctly after an entity interacts with a two-way portal.
4. Entities must move in the direction they were previously moving when exiting a portal to prevent infinite loops.
*/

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
        }
    }
}
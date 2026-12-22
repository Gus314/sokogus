using System;
using SadRogue.Primitives;
using Sisyphus.Entities;

namespace Sisyphus.Entities
{
    public class Teleporter : Entity
    {
        public Destination Destination { get; set; }

        public void RegisterDestination(Destination destination)
        {
            Destination = destination;
        }
        public override Color Color => Color.Lime;
        public override uint Depth => 0;
        public override char Representation => 'T';

        public override bool IsPushable => false;

        public override bool CanEnter => true;

        public override void OnContact(Entity other)
        {
            base.OnContact(other);
            if (Destination != null)
            {
                var entitiesAtDestination = board.GetEntitiesAt(Destination.Position);
                for (int i = 0; i < entitiesAtDestination.Count; i++)
                {
                    if (!entitiesAtDestination[i].CanEnter)
                    {
                        return;
                    }
                }

                Sounds.Play(new List<(int frequency, int duration)>
                {
                    (392, 250), // G4
                    (370, 250), // F#4
                    (349, 250), // F4
                    (330, 600)  // E4
                });

                board.RemoveEntity(other);
                board.PlaceEntity(Destination.Position, other);
            }
        }
    }
}
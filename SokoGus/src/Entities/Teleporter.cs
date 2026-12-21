using System;
using SokoGus.Entities;

namespace SokoGus.Entities
{
    public class Teleporter : Entity
    {
        public Destination Destination { get; set; }

        public void RegisterDestination(Destination destination)
        {
            Destination = destination;
        }
        public override ConsoleColor Color => ConsoleColor.Green;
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

                board.RemoveEntity(other);
                board.PlaceEntity(Destination.Position, other);
            }
        }
    }
}
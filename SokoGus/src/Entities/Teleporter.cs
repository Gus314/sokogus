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

        public override char Representation => 'T';

        public override bool IsPushable => false;

        public override bool CanEnter => true;

        public override void OnContact(Entity other)
        {
            base.OnContact(other);
            if (Destination != null)
            {
                board.RemoveEntity(other);
                board.PlaceEntity(Destination.Position, other);
            }
        }
    }
}
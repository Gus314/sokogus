


using System;
using SadRogue.Primitives;
using Sisyphus.Entities;
namespace Sisyphus.Entities
{

    public class Destination : Entity
    {
        public override Color Color => Color.Blue;
        public override char Representation => 'D';

        public override bool IsPushable => false;

        public override bool CanEnter => true;
        public override uint Depth => 0;
        public override void OnContact(Entity other)
        {
            base.OnContact(other);
        }
    }
}
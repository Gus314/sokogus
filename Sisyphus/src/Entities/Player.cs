using System;
using SadRogue.Primitives;
using Sisyphus.Entities;

namespace Sisyphus.Entities
{
    public class Player : Entity
    {
        public override Color Color => Color.Cyan;

        public override char Representation => '@';

        public override bool IsPushable => false;

        public override bool CanEnter => false;

        public override uint Depth => 1;
    }
}
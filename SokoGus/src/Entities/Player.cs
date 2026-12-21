using System;
using SokoGus.Entities;

namespace SokoGus.Entities
{
    public class Player : Entity
    {
        public override ConsoleColor Color => ConsoleColor.Cyan;

        public override char Representation => '@';

        public override bool IsPushable => false;

        public override bool CanEnter => false;

        public override uint Depth => 1;
    }
}
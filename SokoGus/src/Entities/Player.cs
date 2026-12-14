using System;
using SokoGus.Entities;

namespace SokoGus.Entities
{
    public class Player : Entity
    {
        private static Player _instance;
        private Player() { }

        public static Player Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Player();
                }
                return _instance;
            }
        }

        public override char Representation => '@';

        public override bool IsPushable => false;

        public override bool CanEnter => false;
    }
}   
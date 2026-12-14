using System;
using SokoGus.Entities;

namespace SokoGus.Entities
{
    public class Player : Entity
    {
        private static Player _instance;
        private Player() { }

        // The setter is required for undos.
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
            set
            {
                _instance = value;
            }
        }

        public override char Representation => '@';

        public override bool IsPushable => false;

        public override bool CanEnter => false;


    }
}
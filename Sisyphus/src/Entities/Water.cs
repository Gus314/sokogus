using SadConsole.Entities;
using SadRogue.Primitives;

namespace Sisyphus.Entities
{

    public class Water : Entity
    {
        // Water is pushable and destroys fire on contact
        public override bool IsPushable => true;

        public override char Representation => '~';

        public override bool CanEnter => false;

        public override Color Color => Color.Blue;

        public override uint Depth => 1;

        public override void OnContact(Entity other)
        {
            if (other is Fire)
            {
                var extinguishSound = new List<(int frequency, int duration_in_ms)>
                    {
                        (4200, 5), (5800, 5), (3100, 5), (4900, 5), (5500, 5),
                        (3800, 5), (5900, 5), (4100, 5), (5200, 5), (3400, 5),
                        (4700, 5), (5600, 5), (3900, 5), (4800, 5), (3200, 5),
                        (5100, 5), (4400, 5), (3600, 5), (4900, 5), (3100, 5),
                        (4300, 5), (3500, 5), (4100, 5), (2900, 5), (3700, 5),
                        (3100, 5), (2700, 5), (3300, 5), (2600, 5), (2500, 5)
                    };

                Sounds.Play(extinguishSound);
                board.RemoveEntity(other);
                board.RemoveEntity(this);
            }
        }

    }
}
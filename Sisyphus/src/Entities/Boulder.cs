using SadRogue.Primitives;
using Sisyphus;
using Sisyphus.Entities;

namespace Sisyphus.Entities;

public class Boulder : Entity
{
    public override bool IsPushable => true;
    public override bool CanEnter => false;

    public override uint Depth => 1;

    public override char Representation => 'o';
    public override Color Color => Color.Olive;
}
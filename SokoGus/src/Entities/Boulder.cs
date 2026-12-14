using SokoGus;
using SokoGus.Entities;

namespace SokoGus.Entities;

public class Boulder : Entity
{
    public override bool IsPushable => true;
    public override bool CanEnter => false;

    public override char Representation => 'o';
}
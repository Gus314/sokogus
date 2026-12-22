using System;
using SadRogue.Primitives;
namespace Sisyphus.Entities;

public class Wall : Entity
{
    public override Color Color => Color.Green;
    public override bool IsPushable => false;
    public override bool CanEnter => false;
    public override char Representation => '#';
    public override uint Depth => 1;
}
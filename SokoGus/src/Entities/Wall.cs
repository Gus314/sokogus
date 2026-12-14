using System;
namespace SokoGus.Entities;

public class Wall : Entity
{
    public override bool IsPushable => false;
    public override bool CanEnter => false;
    public override char Representation => '-';
}   
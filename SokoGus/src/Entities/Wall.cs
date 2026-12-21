using System;
namespace SokoGus.Entities;

public class Wall : Entity
{
    public override ConsoleColor Color => ConsoleColor.Gray;
    public override bool IsPushable => false;
    public override bool CanEnter => false;
    public override char Representation => '#';
    public override uint Depth => 1;
}
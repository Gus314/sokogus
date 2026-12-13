

namespace SokoGus.Entities
{
    public abstract class Entity
    {
        public abstract char Representation { get; }
        public (int, int) Position { get; private set;}

        public Action<(int, int)> RegisterBoard(Board board)
        {
            return pos => Position = pos;
        }

        internal Entity Clone()
        {
            var clone = (Entity)MemberwiseClone();
            clone.Position = Position;
            return clone;
        }
    }
}   
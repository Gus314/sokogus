

using SokoGus.Utilities;

namespace SokoGus.Entities
{
    public abstract class Entity
    {
        public abstract char Representation { get; }
        public Coordinate Position { get; private set;}

        public abstract bool IsPushable { get; }

        public abstract bool CanEnter { get; }

        public Action<Coordinate> RegisterBoard(Board board)
        {
            return pos => Position = pos;
        }

        internal Entity Clone()
        {
            var clone = (Entity)MemberwiseClone();
            clone.Position = Position;
            return clone;
        }

        public bool Offset(Direction direction)
        {
            var (rowOffset, columnOffset) = direction.ToOffset();
            Position = new Coordinate(Position.Row + rowOffset, Position.Column + columnOffset);
            if (Position.Row < 0 || Position.Column < 0)
                return false;
            return true;
        }
    }
}   


using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using Sisyphus.Utilities;
using Color = SadRogue.Primitives.Color;

namespace Sisyphus.Entities
{
    public abstract class Entity
    {
        public Direction LastMove { get; set; }
        private Guid id = Guid.NewGuid();

        public Entity()
        {
            Position = new Coordinate(0, 0);
            LastMove = Direction.Up;
        }

        public virtual void OnContact(Entity other)
        { // Does nothing by default.
        }

        protected Board board;

        public Collection<Entity> Connections { get; } = new Collection<Entity>();

        public abstract char Representation { get; }
        public Coordinate Position { get; internal set; }

        public abstract bool IsPushable { get; }

        public abstract bool CanEnter { get; }

        public abstract Color Color { get; }

        public abstract uint Depth { get; }

        public void RegisterBoard(Board board)
        {
            this.board = board;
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

        public override bool Equals(object obj)
        {
            if (obj is Entity other)
            {
                return id.Equals(other.id);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return id.GetHashCode();
        }
    }
}
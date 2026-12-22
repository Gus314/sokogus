namespace Sisyphus.Utilities;

public class Coordinate
{
    public int Row { get; }
    public int Column { get; }

    public Coordinate(int row, int column)
    {
        Row = row;
        Column = column;
    }

    // Move in a direction
    public Coordinate Move(Direction direction)
    {
        var (rowOffset, columnOffset) = direction.ToOffset();
        return new Coordinate(Row + rowOffset, Column + columnOffset);

    }

    public override bool Equals(object? obj)
    {
        if (obj is Coordinate other)
        {
            return Row == other.Row && Column == other.Column;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Row, Column);
    }

    internal Direction DirectionFrom(Coordinate currentPosition)
    {
        var rowOffset = Row - currentPosition.Row;
        var colOffset = Column - currentPosition.Column;
        return Direction.Up.FromOffset(rowOffset, colOffset);
    }

}
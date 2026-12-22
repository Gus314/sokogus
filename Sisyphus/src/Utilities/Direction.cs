namespace Sisyphus.Utilities;

public enum Direction { Up, Down, Left, Right }

public static class DirectionExtensions
{
    public static (int, int) ToOffset(this Direction direction)
    {
        return direction switch
        {
            Direction.Up => (-1, 0),
            Direction.Down => (1, 0),
            Direction.Left => (0, -1),
            Direction.Right => (0, 1),
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };
    }

    public static Direction RotateHalfCircle(this Direction direction)
    {
        return direction switch
        {
            Direction.Up => Direction.Down,
            Direction.Down => Direction.Up,
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };
    }

    public static Direction RotateClockwise(this Direction direction)
    {
        return direction switch
        {
            Direction.Up => Direction.Right,
            Direction.Right => Direction.Down,
            Direction.Down => Direction.Left,
            Direction.Left => Direction.Up,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };
    }

    public static Direction FromOffset(this Direction _, int rowOffset, int colOffset)
    {
        return rowOffset > 0 ? Direction.Down :
               rowOffset < 0 ? Direction.Up :
               colOffset > 0 ? Direction.Right :
               colOffset < 0 ? Direction.Left :
                Direction.Up; // Default direction if no offset is provided. This may happen, eg on teleport.
    }
}
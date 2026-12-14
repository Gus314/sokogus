namespace SokoGus.Utilities;

public enum Direction{Up, Down, Left, Right}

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
}   
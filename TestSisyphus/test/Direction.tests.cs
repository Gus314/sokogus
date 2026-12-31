using Sisyphus.Utilities;

public class DirectionTests
{
    [Theory]
    [InlineData(Direction.Up, -1, 0)]
    [InlineData(Direction.Down, 1, 0)]
    [InlineData(Direction.Left, 0, -1)]
    [InlineData(Direction.Right, 0, 1)]
    public void ToOffsetReturnsExpectedDelta(Direction direction, int expectedRow, int expectedColumn)
    {
        Assert.Equal((expectedRow, expectedColumn), direction.ToOffset());
    }

    [Theory]
    [InlineData(Direction.Up, Direction.Right)]
    [InlineData(Direction.Right, Direction.Down)]
    [InlineData(Direction.Down, Direction.Left)]
    [InlineData(Direction.Left, Direction.Up)]
    public void RotateClockwiseReturnsNextCardinalDirection(Direction direction, Direction expected)
    {
        Assert.Equal(expected, direction.RotateClockwise());
    }

    [Theory]
    [InlineData(Direction.Up, Direction.Down)]
    [InlineData(Direction.Down, Direction.Up)]
    [InlineData(Direction.Left, Direction.Right)]
    [InlineData(Direction.Right, Direction.Left)]
    public void RotateHalfCircleReturnsOppositeDirection(Direction direction, Direction expected)
    {
        Assert.Equal(expected, direction.RotateHalfCircle());
    }

    [Fact]
    public void CoordinateMoveUsesDirectionOffsets()
    {
        var coordinate = new Coordinate(4, 7);

        Assert.Equal(new Coordinate(3, 7), coordinate.Move(Direction.Up));
        Assert.Equal(new Coordinate(5, 7), coordinate.Move(Direction.Down));
        Assert.Equal(new Coordinate(4, 6), coordinate.Move(Direction.Left));
        Assert.Equal(new Coordinate(4, 8), coordinate.Move(Direction.Right));
    }

    [Fact]
    public void InvalidDirectionIsRejected()
    {
        var invalid = (Direction)int.MaxValue;

        Assert.Throws<ArgumentOutOfRangeException>(() => invalid.ToOffset());
        Assert.Throws<ArgumentOutOfRangeException>(() => invalid.RotateClockwise());
        Assert.Throws<ArgumentOutOfRangeException>(() => invalid.RotateHalfCircle());
    }
}

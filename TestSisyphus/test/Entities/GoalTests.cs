using Sisyphus;
using Sisyphus.Entities;
using Sisyphus.Utilities;

public class GoalTests
{
    // Tests for the Goal entity
    [Fact]
    public void Goal_ShouldBeFilledWhenBoulderIsOnIt()
    {
        var board = new Board(24, 32);
        var goal = new Goal();
        board.PlaceEntity(new Coordinate(10, 10), goal);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(9, 10), boulder);
        board.TryMoveEntity(boulder, new Coordinate(10, 10));
        Assert.True(goal.IsFilled);
    }

    [Fact]
    public void Goal_ShouldBeUnfilledWhenBoulderIsRemoved()
    {
        var board = new Board(24, 32);
        var goal = new Goal();
        board.PlaceEntity(new Coordinate(10, 10), goal);
        var boulder = new Boulder();
        board.PlaceEntity(new Coordinate(9, 10), boulder);
        board.TryMoveEntity(boulder, new Coordinate(10, 10));
        Assert.True(goal.IsFilled);
        board.TryMoveEntity(boulder, new Coordinate(9, 10));
        Assert.False(goal.IsFilled);
    }

    // All goals should be filled when boulders are on them
    [Fact]
    public void AllGoals_ShouldBeFilledWhenBouldersAreOnThem()
    {
        var board = new Board(24, 32);
        var goal1 = new Goal();
        var goal2 = new Goal();
        board.PlaceEntity(new Coordinate(10, 10), goal1);
        board.PlaceEntity(new Coordinate(14, 14), goal2);
        var boulder1 = new Boulder();
        var boulder2 = new Boulder();
        board.PlaceEntity(new Coordinate(9, 10), boulder1);
        board.PlaceEntity(new Coordinate(13, 14), boulder2);
        board.TryMoveEntity(boulder1, new Coordinate(10, 10));
        board.TryMoveEntity(boulder2, new Coordinate(14, 14));
        Assert.True(goal1.IsFilled);
        Assert.True(goal2.IsFilled);
        Assert.True(board.AreAllGoalsFilled());
    }
}
using Xunit;

public class DropoutStackTests
{
    [Fact]
    public void Push_Pop_Works()
    {
        var stack = new DropoutStack<int>(3);
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        Assert.Equal(3, stack.Pop());
        Assert.Equal(2, stack.Pop());
        Assert.Equal(1, stack.Pop());
    }

    [Fact]
    public void Push_DropsOldest_WhenCapacityExceeded()
    {
        var stack = new DropoutStack<int>(3);
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        stack.Push(4);
        Assert.Equal(4, stack.Pop());
        Assert.Equal(3, stack.Pop());
        Assert.Equal(2, stack.Pop());
    }
}
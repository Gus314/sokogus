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

    [Fact]
    public void PeekReturnsNewestItemWithoutRemovingIt()
    {
        var stack = new DropoutStack<int>(3);
        stack.Push(1);
        stack.Push(2);

        Assert.Equal(2, stack.Peek());
        Assert.Equal(2, stack.Count);
        Assert.Equal(2, stack.Pop());
        Assert.Equal(1, stack.Pop());
    }

    [Fact]
    public void CapacityIsNeverExceeded()
    {
        var stack = new DropoutStack<int>(2);

        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        stack.Push(4);

        Assert.Equal(stack.Capacity, stack.Count);
        Assert.Equal(4, stack.Pop());
        Assert.Equal(3, stack.Pop());
        Assert.Equal(0, stack.Count);
    }

    [Fact]
    public void PopAndPeekThrowWhenEmpty()
    {
        var stack = new DropoutStack<int>(1);

        Assert.Throws<InvalidOperationException>(() => stack.Pop());
        Assert.Throws<InvalidOperationException>(() => stack.Peek());
    }
}
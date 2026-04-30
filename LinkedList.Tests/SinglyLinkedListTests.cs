using LinkedList.SinglyLinked;

namespace LinkedList.Tests;

public class SinglyLinkedListTests
{
    [Fact]
    public void NewList_IsEmpty()
    {
        var list = new SinglyLinkedList<int>();
        Assert.Equal(0, list.Count);
        Assert.True(list.IsEmpty);
        Assert.Null(list.Head);
        Assert.Null(list.Tail);
    }

    [Fact]
    public void AddFirst_PrependsValues()
    {
        var list = new SinglyLinkedList<int>();
        list.AddFirst(1);
        list.AddFirst(2);
        list.AddFirst(3);
        Assert.Equal(new[] { 3, 2, 1 }, list.ToArray());
        Assert.Equal(3, list.Count);
    }

    [Fact]
    public void AddLast_AppendsValues_AndMaintainsTail()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        Assert.Equal(new[] { 1, 2, 3 }, list.ToArray());
        Assert.Equal(3, list.Tail!.Value);
    }

    [Fact]
    public void RemoveFirst_OnEmpty_Throws()
    {
        var list = new SinglyLinkedList<int>();
        Assert.Throws<InvalidOperationException>(() => list.RemoveFirst());
    }

    [Fact]
    public void RemoveLast_OnEmpty_Throws()
    {
        var list = new SinglyLinkedList<int>();
        Assert.Throws<InvalidOperationException>(() => list.RemoveLast());
    }

    [Fact]
    public void RemoveFirst_RemovesHead()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        Assert.Equal(1, list.RemoveFirst());
        Assert.Equal(new[] { 2 }, list.ToArray());
    }

    [Fact]
    public void RemoveLast_RemovesTail_AndUpdatesTail()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        Assert.Equal(3, list.RemoveLast());
        Assert.Equal(2, list.Tail!.Value);
        Assert.Equal(new[] { 1, 2 }, list.ToArray());
    }

    [Fact]
    public void RemoveLast_OnSingleNode_ClearsBoth()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(42);
        Assert.Equal(42, list.RemoveLast());
        Assert.True(list.IsEmpty);
        Assert.Null(list.Head);
        Assert.Null(list.Tail);
    }

    [Fact]
    public void Remove_ReturnsTrue_WhenPresent()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        Assert.True(list.Remove(2));
        Assert.Equal(new[] { 1, 3 }, list.ToArray());
    }

    [Fact]
    public void Remove_ReturnsFalse_WhenAbsent()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        Assert.False(list.Remove(99));
    }

    [Fact]
    public void Remove_TailUpdatesTail()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        Assert.True(list.Remove(3));
        Assert.Equal(2, list.Tail!.Value);
    }

    [Fact]
    public void Contains_Works()
    {
        var list = new SinglyLinkedList<string>();
        list.AddLast("a");
        list.AddLast("b");
        Assert.True(list.Contains("b"));
        Assert.False(list.Contains("c"));
    }

    [Fact]
    public void GetAt_Throws_WhenOutOfRange()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        Assert.Throws<ArgumentOutOfRangeException>(() => list.GetAt(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => list.GetAt(1));
    }

    [Fact]
    public void Reverse_Iterative_Works()
    {
        var list = new SinglyLinkedList<int>();
        foreach (var v in new[] { 1, 2, 3, 4, 5 })
        {
            list.AddLast(v);
        }

        list.Reverse();
        Assert.Equal(new[] { 5, 4, 3, 2, 1 }, list.ToArray());
        Assert.Equal(5, list.Head!.Value);
        Assert.Equal(1, list.Tail!.Value);
    }

    [Fact]
    public void ReverseRecursive_Works()
    {
        var list = new SinglyLinkedList<int>();
        foreach (var v in new[] { 1, 2, 3 })
        {
            list.AddLast(v);
        }

        list.ReverseRecursive();
        Assert.Equal(new[] { 3, 2, 1 }, list.ToArray());
        Assert.Equal(3, list.Head!.Value);
        Assert.Equal(1, list.Tail!.Value);
    }

    [Fact]
    public void Reverse_OnEmpty_DoesNothing()
    {
        var list = new SinglyLinkedList<int>();
        list.Reverse();
        Assert.True(list.IsEmpty);
    }

    [Fact]
    public void Clear_EmptiesList()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.Clear();
        Assert.True(list.IsEmpty);
        Assert.Empty(list.ToArray());
    }

    [Fact]
    public void Enumerator_ProducesValuesInOrder()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        Assert.Equal(new[] { 1, 2, 3 }, list.ToList());
    }

    [Fact]
    public void ToString_FormatsAsArrowChain()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        Assert.Equal("1 -> 2 -> null", list.ToString());
    }
}

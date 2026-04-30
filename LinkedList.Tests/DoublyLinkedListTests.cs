using LinkedList.DoublyLinked;

namespace LinkedList.Tests;

public class DoublyLinkedListTests
{
    [Fact]
    public void NewList_IsEmpty()
    {
        var list = new DoublyLinkedList<int>();
        Assert.Equal(0, list.Count);
        Assert.True(list.IsEmpty);
    }

    [Fact]
    public void AddFirst_AddLast_BuildExpectedSequence()
    {
        var list = new DoublyLinkedList<int>();
        list.AddLast(2);
        list.AddLast(3);
        list.AddFirst(1);
        Assert.Equal(new[] { 1, 2, 3 }, list.ForwardTraverse());
        Assert.Equal(new[] { 3, 2, 1 }, list.BackwardTraverse());
    }

    [Fact]
    public void RemoveLast_IsConstantTime_AndCorrect()
    {
        var list = new DoublyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        Assert.Equal(3, list.RemoveLast());
        Assert.Equal(new[] { 1, 2 }, list.ForwardTraverse());
        Assert.Equal(2, list.Tail!.Value);
    }

    [Fact]
    public void RemoveFirst_OnEmpty_Throws()
    {
        var list = new DoublyLinkedList<int>();
        Assert.Throws<InvalidOperationException>(() => list.RemoveFirst());
    }

    [Fact]
    public void RemoveLast_OnEmpty_Throws()
    {
        var list = new DoublyLinkedList<int>();
        Assert.Throws<InvalidOperationException>(() => list.RemoveLast());
    }

    [Fact]
    public void AddBefore_InsertsBeforeNode()
    {
        var list = new DoublyLinkedList<int>();
        list.AddLast(1);
        var n2 = list.AddLastNode(2);
        list.AddLast(3);
        list.AddBefore(n2, 99);
        Assert.Equal(new[] { 1, 99, 2, 3 }, list.ForwardTraverse());
    }

    [Fact]
    public void AddAfter_InsertsAfterNode()
    {
        var list = new DoublyLinkedList<int>();
        list.AddLast(1);
        var n2 = list.AddLastNode(2);
        list.AddLast(3);
        list.AddAfter(n2, 99);
        Assert.Equal(new[] { 1, 2, 99, 3 }, list.ForwardTraverse());
    }

    [Fact]
    public void AddBefore_AtHead_BecomesNewHead()
    {
        var list = new DoublyLinkedList<int>();
        var n1 = list.AddLastNode(1);
        list.AddLast(2);
        list.AddBefore(n1, 0);
        Assert.Equal(0, list.Head!.Value);
        Assert.Null(list.Head.Prev);
    }

    [Fact]
    public void AddAfter_AtTail_BecomesNewTail()
    {
        var list = new DoublyLinkedList<int>();
        list.AddLast(1);
        var n2 = list.AddLastNode(2);
        list.AddAfter(n2, 99);
        Assert.Equal(99, list.Tail!.Value);
        Assert.Null(list.Tail.Next);
    }

    [Fact]
    public void AddBefore_OnForeignNode_Throws()
    {
        var list1 = new DoublyLinkedList<int>();
        var list2 = new DoublyLinkedList<int>();
        var node = list2.AddLastNode(1);
        Assert.Throws<InvalidOperationException>(() => list1.AddBefore(node, 99));
    }

    [Fact]
    public void RemoveNode_UpdatesNeighbors()
    {
        var list = new DoublyLinkedList<int>();
        list.AddLast(1);
        var mid = list.AddLastNode(2);
        list.AddLast(3);
        list.RemoveNode(mid);
        Assert.Equal(new[] { 1, 3 }, list.ForwardTraverse());
        Assert.Null(mid.Prev);
        Assert.Null(mid.Next);
    }

    [Fact]
    public void Remove_ByValue_Works()
    {
        var list = new DoublyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        Assert.True(list.Remove(2));
        Assert.False(list.Remove(99));
        Assert.Equal(new[] { 1, 3 }, list.ForwardTraverse());
    }

    [Fact]
    public void Contains_Works()
    {
        var list = new DoublyLinkedList<int>();
        list.AddLast(1);
        Assert.True(list.Contains(1));
        Assert.False(list.Contains(2));
    }

    [Fact]
    public void Clear_ResetsList()
    {
        var list = new DoublyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.Clear();
        Assert.True(list.IsEmpty);
        Assert.Null(list.Head);
        Assert.Null(list.Tail);
    }
}

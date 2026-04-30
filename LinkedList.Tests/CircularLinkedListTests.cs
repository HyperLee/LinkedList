using LinkedList.Circular;

namespace LinkedList.Tests;

public class CircularLinkedListTests
{
    [Fact]
    public void NewList_IsEmpty()
    {
        var list = new CircularLinkedList<int>();
        Assert.True(list.IsEmpty);
        Assert.Equal(0, list.Count);
    }

    [Fact]
    public void AddLast_TailLoopsBackToHead()
    {
        var list = new CircularLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        Assert.Equal(new[] { 1, 2, 3 }, list.Traverse());
        // 環的特徵：從 head 走 Count 步應回到 head
        var node = list.Head;
        for (int i = 0; i < list.Count; i++)
        {
            node = node!.Next;
        }

        Assert.Same(list.Head, node);
    }

    [Fact]
    public void AddFirst_UpdatesHead_AndPreservesCircularity()
    {
        var list = new CircularLinkedList<int>();
        list.AddLast(2);
        list.AddLast(3);
        list.AddFirst(1);
        Assert.Equal(new[] { 1, 2, 3 }, list.Traverse());
    }

    [Fact]
    public void Traverse_OnEmpty_ReturnsEmpty()
    {
        var list = new CircularLinkedList<int>();
        Assert.Empty(list.Traverse());
    }

    [Fact]
    public void RemoveFirst_OnEmpty_Throws()
    {
        var list = new CircularLinkedList<int>();
        Assert.Throws<InvalidOperationException>(() => list.RemoveFirst());
    }

    [Fact]
    public void RemoveLast_OnEmpty_Throws()
    {
        var list = new CircularLinkedList<int>();
        Assert.Throws<InvalidOperationException>(() => list.RemoveLast());
    }

    [Fact]
    public void RemoveFirst_KeepsCircularStructure()
    {
        var list = new CircularLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        Assert.Equal(1, list.RemoveFirst());
        Assert.Equal(new[] { 2, 3 }, list.Traverse());
    }

    [Fact]
    public void RemoveLast_KeepsCircularStructure()
    {
        var list = new CircularLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.AddLast(3);
        Assert.Equal(3, list.RemoveLast());
        Assert.Equal(new[] { 1, 2 }, list.Traverse());
    }

    [Fact]
    public void RemoveSingleNode_EmptiesList()
    {
        var list = new CircularLinkedList<int>();
        list.AddLast(42);
        Assert.True(list.Remove(42));
        Assert.True(list.IsEmpty);
        Assert.Null(list.Head);
    }

    [Fact]
    public void Remove_ReturnsFalseWhenAbsent()
    {
        var list = new CircularLinkedList<int>();
        list.AddLast(1);
        Assert.False(list.Remove(99));
    }

    [Fact]
    public void Contains_Works()
    {
        var list = new CircularLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        Assert.True(list.Contains(2));
        Assert.False(list.Contains(3));
    }

    [Fact]
    public void Josephus_ClassicSurvivor()
    {
        // 7 個人，每次數到第 3 人移除：標準答案存活者為 4。
        var list = new CircularLinkedList<int>();
        for (int i = 1; i <= 7; i++)
        {
            list.AddLast(i);
        }

        var order = list.Josephus(3);
        Assert.Equal(7, order.Count);
        Assert.Equal(4, order[^1]);
        Assert.True(list.IsEmpty);
    }

    [Fact]
    public void Josephus_K1_RemovesInOrder()
    {
        var list = new CircularLinkedList<int>();
        for (int i = 1; i <= 5; i++)
        {
            list.AddLast(i);
        }

        var order = list.Josephus(1);
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, order);
    }

    [Fact]
    public void Josephus_OnEmpty_Throws()
    {
        var list = new CircularLinkedList<int>();
        Assert.Throws<InvalidOperationException>(() => list.Josephus(2));
    }

    [Fact]
    public void Josephus_InvalidK_Throws()
    {
        var list = new CircularLinkedList<int>();
        list.AddLast(1);
        Assert.Throws<ArgumentOutOfRangeException>(() => list.Josephus(0));
    }

    [Fact]
    public void Clear_ResetsList()
    {
        var list = new CircularLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);
        list.Clear();
        Assert.True(list.IsEmpty);
    }
}

using LinkedList.LeetCode;

namespace LinkedList.Tests.LeetCode;

public class LeetCodeTests
{
    private static int[] ToArr(ListNode? head) => ListNode.ToArray(head);

    // ---------- 206 ----------
    [Fact]
    public void P206_Iterative()
    {
        var head = ListNode.FromArray(1, 2, 3, 4, 5);
        Assert.Equal(new[] { 5, 4, 3, 2, 1 }, ToArr(P206_ReverseLinkedList.ReverseIterative(head)));
    }

    [Fact]
    public void P206_Recursive()
    {
        var head = ListNode.FromArray(1, 2, 3, 4, 5);
        Assert.Equal(new[] { 5, 4, 3, 2, 1 }, ToArr(P206_ReverseLinkedList.ReverseRecursive(head)));
    }

    [Fact]
    public void P206_Empty_And_Single()
    {
        Assert.Null(P206_ReverseLinkedList.ReverseIterative(null));
        Assert.Equal(new[] { 7 }, ToArr(P206_ReverseLinkedList.ReverseIterative(ListNode.FromArray(7))));
    }

    // ---------- 21 ----------
    [Fact]
    public void P21_Merge()
    {
        var a = ListNode.FromArray(1, 2, 4);
        var b = ListNode.FromArray(1, 3, 4);
        Assert.Equal(new[] { 1, 1, 2, 3, 4, 4 }, ToArr(P21_MergeTwoSortedLists.MergeTwoLists(a, b)));
    }

    [Fact]
    public void P21_OneEmpty()
    {
        Assert.Equal(new[] { 1, 2 }, ToArr(P21_MergeTwoSortedLists.MergeTwoLists(null, ListNode.FromArray(1, 2))));
        Assert.Null(P21_MergeTwoSortedLists.MergeTwoLists(null, null));
    }

    // ---------- 141 ----------
    [Fact]
    public void P141_Cycle_True()
    {
        var head = ListNode.FromArray(1, 2, 3, 4)!;
        var tail = head;
        while (tail.next is not null)
        {
            tail = tail.next;
        }

        tail.next = head.next;
        Assert.True(P141_LinkedListCycle.HasCycle(head));
    }

    [Fact]
    public void P141_Cycle_False()
    {
        Assert.False(P141_LinkedListCycle.HasCycle(ListNode.FromArray(1, 2, 3)));
        Assert.False(P141_LinkedListCycle.HasCycle(null));
    }

    // ---------- 142 ----------
    [Fact]
    public void P142_FindsEntry()
    {
        var head = ListNode.FromArray(3, 2, 0, -4)!;
        var tail = head;
        while (tail.next is not null)
        {
            tail = tail.next;
        }

        var entry = head.next!;
        tail.next = entry;
        Assert.Same(entry, P142_LinkedListCycleII.DetectCycle(head));
    }

    [Fact]
    public void P142_NoCycle_ReturnsNull()
    {
        Assert.Null(P142_LinkedListCycleII.DetectCycle(ListNode.FromArray(1, 2)));
    }

    // ---------- 160 ----------
    [Fact]
    public void P160_Intersection()
    {
        var common = ListNode.FromArray(8, 4, 5);
        var a = ListNode.FromArray(4, 1)!;
        var b = ListNode.FromArray(5, 6, 1)!;
        ListNode TailOf(ListNode h)
        {
            while (h.next is not null)
            {
                h = h.next;
            }

            return h;
        }

        TailOf(a).next = common;
        TailOf(b).next = common;
        Assert.Same(common, P160_IntersectionOfTwoLists.GetIntersectionNode(a, b));
    }

    [Fact]
    public void P160_NoIntersection()
    {
        var a = ListNode.FromArray(1, 2);
        var b = ListNode.FromArray(3, 4);
        Assert.Null(P160_IntersectionOfTwoLists.GetIntersectionNode(a, b));
    }

    // ---------- 19 ----------
    [Fact]
    public void P19_RemoveSecondFromEnd()
    {
        var head = ListNode.FromArray(1, 2, 3, 4, 5);
        Assert.Equal(new[] { 1, 2, 3, 5 }, ToArr(P19_RemoveNthFromEnd.RemoveNthFromEnd(head, 2)));
    }

    [Fact]
    public void P19_RemoveOnly()
    {
        Assert.Null(P19_RemoveNthFromEnd.RemoveNthFromEnd(ListNode.FromArray(1), 1));
    }

    [Fact]
    public void P19_RemoveHead()
    {
        Assert.Equal(new[] { 2, 3 }, ToArr(P19_RemoveNthFromEnd.RemoveNthFromEnd(ListNode.FromArray(1, 2, 3), 3)));
    }

    [Fact]
    public void P19_InvalidN_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => P19_RemoveNthFromEnd.RemoveNthFromEnd(ListNode.FromArray(1), 0));
    }

    // ---------- 234 ----------
    [Fact]
    public void P234_Palindrome_True()
    {
        Assert.True(P234_PalindromeLinkedList.IsPalindrome(ListNode.FromArray(1, 2, 2, 1)));
        Assert.True(P234_PalindromeLinkedList.IsPalindrome(ListNode.FromArray(1, 2, 3, 2, 1)));
    }

    [Fact]
    public void P234_Palindrome_False()
    {
        Assert.False(P234_PalindromeLinkedList.IsPalindrome(ListNode.FromArray(1, 2, 3)));
    }

    [Fact]
    public void P234_EmptyAndSingle_AreTrue()
    {
        Assert.True(P234_PalindromeLinkedList.IsPalindrome(null));
        Assert.True(P234_PalindromeLinkedList.IsPalindrome(ListNode.FromArray(1)));
    }

    // ---------- 2 ----------
    [Fact]
    public void P2_AddTwo()
    {
        var l1 = ListNode.FromArray(2, 4, 3);
        var l2 = ListNode.FromArray(5, 6, 4);
        Assert.Equal(new[] { 7, 0, 8 }, ToArr(P2_AddTwoNumbers.AddTwoNumbers(l1, l2)));
    }

    [Fact]
    public void P2_CarryOverflow()
    {
        var l1 = ListNode.FromArray(9, 9, 9);
        var l2 = ListNode.FromArray(1);
        Assert.Equal(new[] { 0, 0, 0, 1 }, ToArr(P2_AddTwoNumbers.AddTwoNumbers(l1, l2)));
    }

    [Fact]
    public void P2_DifferentLengths()
    {
        var l1 = ListNode.FromArray(1);
        var l2 = ListNode.FromArray(9, 9);
        Assert.Equal(new[] { 0, 0, 1 }, ToArr(P2_AddTwoNumbers.AddTwoNumbers(l1, l2)));
    }

    // ---------- 138 ----------
    [Fact]
    public void P138_DeepCopy()
    {
        var n1 = new P138_CopyRandomList.Node(1);
        var n2 = new P138_CopyRandomList.Node(2);
        n1.next = n2;
        n1.random = n2;
        n2.random = n2;

        var clone = P138_CopyRandomList.CopyRandomList(n1)!;
        Assert.NotSame(n1, clone);
        Assert.NotSame(n2, clone.next);
        Assert.Equal(1, clone.val);
        Assert.Equal(2, clone.next!.val);
        Assert.Same(clone.next, clone.random);
        Assert.Same(clone.next, clone.next.random);
    }

    [Fact]
    public void P138_NullInput()
    {
        Assert.Null(P138_CopyRandomList.CopyRandomList(null));
    }

    // ---------- 25 ----------
    [Fact]
    public void P25_K2()
    {
        Assert.Equal(new[] { 2, 1, 4, 3, 5 }, ToArr(P25_ReverseKGroup.ReverseKGroup(ListNode.FromArray(1, 2, 3, 4, 5), 2)));
    }

    [Fact]
    public void P25_K3()
    {
        Assert.Equal(new[] { 3, 2, 1, 4, 5 }, ToArr(P25_ReverseKGroup.ReverseKGroup(ListNode.FromArray(1, 2, 3, 4, 5), 3)));
    }

    [Fact]
    public void P25_K1_NoChange()
    {
        Assert.Equal(new[] { 1, 2, 3 }, ToArr(P25_ReverseKGroup.ReverseKGroup(ListNode.FromArray(1, 2, 3), 1)));
    }

    [Fact]
    public void P25_KExceedsLength()
    {
        Assert.Equal(new[] { 1, 2, 3 }, ToArr(P25_ReverseKGroup.ReverseKGroup(ListNode.FromArray(1, 2, 3), 5)));
    }

    [Fact]
    public void P25_InvalidK_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => P25_ReverseKGroup.ReverseKGroup(ListNode.FromArray(1), 0));
    }

    // ---------- 23 ----------
    [Fact]
    public void P23_MergeKLists()
    {
        var lists = new ListNode?[]
        {
            ListNode.FromArray(1, 4, 5),
            ListNode.FromArray(1, 3, 4),
            ListNode.FromArray(2, 6),
        };
        Assert.Equal(new[] { 1, 1, 2, 3, 4, 4, 5, 6 }, ToArr(P23_MergeKSortedLists.MergeKLists(lists)));
    }

    [Fact]
    public void P23_EmptyArray()
    {
        Assert.Null(P23_MergeKSortedLists.MergeKLists(Array.Empty<ListNode?>()));
        Assert.Null(P23_MergeKSortedLists.MergeKLists(null));
    }

    [Fact]
    public void P23_AllNullEntries()
    {
        Assert.Null(P23_MergeKSortedLists.MergeKLists(new ListNode?[] { null, null }));
    }

    // ---------- 146 ----------
    [Fact]
    public void P146_LRU_Sequence()
    {
        var cache = new P146_LRUCache(2);
        cache.Put(1, 1);
        cache.Put(2, 2);
        Assert.Equal(1, cache.Get(1));
        cache.Put(3, 3); // 淘汰 2
        Assert.Equal(-1, cache.Get(2));
        cache.Put(4, 4); // 淘汰 1
        Assert.Equal(-1, cache.Get(1));
        Assert.Equal(3, cache.Get(3));
        Assert.Equal(4, cache.Get(4));
    }

    [Fact]
    public void P146_UpdateExisting()
    {
        var cache = new P146_LRUCache(2);
        cache.Put(1, 1);
        cache.Put(1, 100);
        Assert.Equal(100, cache.Get(1));
    }

    [Fact]
    public void P146_InvalidCapacity_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new P146_LRUCache(0));
    }
}

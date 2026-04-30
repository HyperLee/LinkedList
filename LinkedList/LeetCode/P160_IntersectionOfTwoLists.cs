namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 160. Intersection of Two Linked Lists（找出兩串列的交會節點）。難度：Easy。
/// <para>連結：https://leetcode.com/problems/intersection-of-two-linked-lists/</para>
/// <para>雙指標換軌：兩個指標各自走完自己的串列後接到對方串列頭，最終會在交會點同步。</para>
/// </summary>
public static class P160_IntersectionOfTwoLists
{
    /// <summary>無交會則回傳 <c>null</c>。時間 O(n+m)，空間 O(1)。</summary>
    public static ListNode? GetIntersectionNode(ListNode? headA, ListNode? headB)
    {
        if (headA is null || headB is null)
        {
            return null;
        }

        var a = headA;
        var b = headB;
        while (!ReferenceEquals(a, b))
        {
            a = a is null ? headB : a.next;
            b = b is null ? headA : b.next;
        }

        return a;
    }
}

namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 21. Merge Two Sorted Lists（合併兩個排序鏈結串列）。難度：Easy。
/// <para>連結：https://leetcode.com/problems/merge-two-sorted-lists/</para>
/// <para>解法重點：使用 dummy node 與雙指標逐一比較。</para>
/// </summary>
public static class P21_MergeTwoSortedLists
{
    /// <summary>合併兩個遞增排序的鏈結串列。時間 O(n+m)，空間 O(1)。</summary>
    public static ListNode? MergeTwoLists(ListNode? l1, ListNode? l2)
    {
        var dummy = new ListNode();
        var tail = dummy;

        while (l1 is not null && l2 is not null)
        {
            if (l1.val <= l2.val)
            {
                tail.next = l1;
                l1 = l1.next;
            }
            else
            {
                tail.next = l2;
                l2 = l2.next;
            }

            tail = tail.next!;
        }

        // 接上剩下的那一條（最多其中一條還有節點）。
        tail.next = l1 ?? l2;
        return dummy.next;
    }
}

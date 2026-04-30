namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 23. Merge k Sorted Lists（合併 K 個排序串列）。難度：Hard。
/// <para>連結：https://leetcode.com/problems/merge-k-sorted-lists/</para>
/// <para>解法：分治法兩兩合併。時間 O(N log k)，N 為節點總數、k 為串列數。</para>
/// </summary>
public static class P23_MergeKSortedLists
{
    /// <summary>合併 k 個遞增排序的鏈結串列。</summary>
    public static ListNode? MergeKLists(ListNode?[]? lists)
    {
        if (lists is null || lists.Length == 0)
        {
            return null;
        }

        return MergeRange(lists, 0, lists.Length - 1);
    }

    private static ListNode? MergeRange(ListNode?[] lists, int left, int right)
    {
        if (left == right)
        {
            return lists[left];
        }

        int mid = left + (right - left) / 2;
        var l = MergeRange(lists, left, mid);
        var r = MergeRange(lists, mid + 1, right);
        return P21_MergeTwoSortedLists.MergeTwoLists(l, r);
    }
}

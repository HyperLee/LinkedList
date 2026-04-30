namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 19. Remove Nth Node From End of List（移除倒數第 n 個節點）。難度：Medium。
/// <para>連結：https://leetcode.com/problems/remove-nth-node-from-end-of-list/</para>
/// <para>雙指標 + dummy node 一次走訪解決。</para>
/// </summary>
public static class P19_RemoveNthFromEnd
{
    /// <summary>時間 O(n)，空間 O(1)。</summary>
    /// <exception cref="ArgumentOutOfRangeException">n 小於 1。</exception>
    public static ListNode? RemoveNthFromEnd(ListNode? head, int n)
    {
        if (n < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "n 必須大於等於 1。");
        }

        // dummy 簡化「移除頭節點」的特殊情況。
        var dummy = new ListNode(0, head);
        ListNode? fast = dummy;
        ListNode? slow = dummy;

        // fast 先走 n+1 步，使 slow 與 fast 之間相隔 n 個節點。
        for (int i = 0; i <= n; i++)
        {
            if (fast is null)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "n 大於串列長度。");
            }

            fast = fast.next;
        }

        while (fast is not null)
        {
            slow = slow!.next;
            fast = fast.next;
        }

        slow!.next = slow.next!.next;
        return dummy.next;
    }
}

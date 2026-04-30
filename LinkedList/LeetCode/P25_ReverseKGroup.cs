namespace LinkedList.LeetCode;

/// <summary>
/// LeetCode 25. Reverse Nodes in k-Group（K 個一組翻轉）。難度：Hard。
/// <para>連結：https://leetcode.com/problems/reverse-nodes-in-k-group/</para>
/// <para>每 k 個節點為一組進行翻轉，剩餘不足 k 個則保持原順序。</para>
/// </summary>
public static class P25_ReverseKGroup
{
    /// <summary>時間 O(n)，空間 O(1)。</summary>
    /// <exception cref="ArgumentOutOfRangeException">k 小於 1。</exception>
    public static ListNode? ReverseKGroup(ListNode? head, int k)
    {
        if (k < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(k), "k 必須大於等於 1。");
        }

        if (k == 1)
        {
            return head;
        }

        var dummy = new ListNode(0, head);
        var groupPrev = dummy;

        while (true)
        {
            // 從 groupPrev 往後找第 k 個節點作為本組尾。
            var kth = GetKthNode(groupPrev, k);
            if (kth is null)
            {
                break;
            }

            var groupNext = kth.next;

            // 翻轉 [groupPrev.next .. kth]。
            var prev = groupNext;
            var curr = groupPrev.next;
            while (!ReferenceEquals(curr, groupNext))
            {
                var next = curr!.next;
                curr.next = prev;
                prev = curr;
                curr = next;
            }

            // 翻轉後 groupPrev.next 變成本組尾，需重接。
            var tmp = groupPrev.next;
            groupPrev.next = kth;
            groupPrev = tmp!;
        }

        return dummy.next;
    }

    private static ListNode? GetKthNode(ListNode start, int k)
    {
        ListNode? node = start;
        while (node is not null && k > 0)
        {
            node = node.next;
            k--;
        }

        return node;
    }
}
